using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>Exercises shipped frame graphs through the real AppImage and hotspot prefab in Play Mode.</summary>
public static class MaltegoScenarioVerification
{
    private const string SessionKey = "CyberQuest.MaltegoVerification";
    private const string Root = "Assets/_CONTENT/units/ismg6860_u01/apps/maltego";
    private const string Output = "Temp/MaltegoVerification";
    private static readonly BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
    private static IEnumerator runtimeChecks;

    [MenuItem("Tools/CyberQuest/Verify Maltego Scenarios")]
    public static void RunPlayMode()
    {
        if (EditorApplication.isPlaying || EditorSceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Run verification from a saved scene outside Play Mode.");

        Directory.CreateDirectory(Output);
        SessionState.SetBool(SessionKey, true);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void Subscribe()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(SessionKey, false))
            return;

        SessionState.SetBool(SessionKey, false);
        runtimeChecks = VerifyRuntime();
        EditorApplication.update += AdvanceRuntimeChecks;
    }

    private static void AdvanceRuntimeChecks()
    {
        try
        {
            if (runtimeChecks.MoveNext())
                return;

            EditorApplication.update -= AdvanceRuntimeChecks;
            File.WriteAllText(Path.Combine(Output, "result.txt"), "PASS: registration, frame loading, all stage links, exact seed input, reset and both runtime previews.");
            Debug.Log("[MaltegoVerification] PASS");
            if (Application.isBatchMode)
                EditorApplication.Exit(0);
            else
                EditorApplication.ExitPlaymode();
        }
        catch (Exception error)
        {
            EditorApplication.update -= AdvanceRuntimeChecks;
            File.WriteAllText(Path.Combine(Output, "result.txt"), error.ToString());
            Debug.LogException(error);
            if (Application.isBatchMode)
                EditorApplication.Exit(1);
            else
                EditorApplication.ExitPlaymode();
        }
    }

    private static IEnumerator VerifyRuntime()
    {
        ContentPaths.EditorActiveUnitID = "ismg6860_u01";
        AppCore core = JsonUtility.FromJson<AppCore>(File.ReadAllText(Root + "/maltego.app"));
        var managerObject = new GameObject("Maltego verification manager");
        AppsManager manager = managerObject.AddComponent<AppsManager>();
        manager.enabled = false;
        Require(manager.GetAppByID(core.appID) != null, "Maltego registration was not loaded.");
        foreach (string scenarioFile in Directory.GetFiles(Root, "*.app_s", SearchOption.AllDirectories))
        {
            AppScenario scenario = manager.GetAppScenarioByID(Path.GetFileNameWithoutExtension(scenarioFile));
            Require(scenario != null && scenario.standalone, "Standalone scenario was not loaded.");
            Require(scenario.ValidateContent(out string issue), issue);
            manager.AddAvailableScenario(core.appID, scenario.scenarioID);
            var registered = (Dictionary<string, string>)typeof(AppsManager)
                .GetField("availableAppsScenarios", PrivateInstance).GetValue(manager);
            Require(registered[core.appID] == scenario.scenarioID, "Registration mutated a dictionary copy.");
            registered.Clear();

            var frameObject = new GameObject("Maltego frame", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            frameObject.SetActive(false);
            AppImage player = frameObject.AddComponent<AppImage>();
            typeof(AppImage).GetField("linkObjectPrefab", PrivateInstance).SetValue(player,
                AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_GAME/Prefabs/UI/Apps/AppImageLink.prefab"));
            frameObject.SetActive(true);
            player.SetupAppImage(scenario);
            Require(player.ActiveStage.stageID == "start", "Scenario did not open at start.");

            foreach (AppScenario.Stage stage in scenario.stages)
            {
                player.ForceStop();
                player.StartStage(stage.stageID);
                Require(stage.frames.All(frame => frame.Image != null), "Missing runtime frame: " + stage.stageID);
                player.ShowLastFrame();
                foreach (AppScenario.Link link in stage.links)
                {
                    Require(link.linkPoistion.x + link.linkSize.x <= scenario.size.x &&
                            link.linkPoistion.y + link.linkSize.y <= scenario.size.y, "Hotspot outside frame.");
                    player.ForceStop();
                    player.StartStage(stage.stageID);
                    player.ShowLastFrame();
                    AppImageLink hotspot = frameObject.GetComponentsInChildren<AppImageLink>().First(component =>
                        ReferenceEquals(typeof(AppImageLink).GetField("link", PrivateInstance).GetValue(component), link));
                    if (!string.IsNullOrEmpty(link.textToInput))
                    {
                        TMP_InputField input = hotspot.GetComponentInChildren<TMP_InputField>();
                        input.text = "unsupported.example";
                        input.onEndEdit.Invoke(input.text);
                        Require(player.ActiveStage.stageID == stage.stageID, "Unsupported input changed the graph.");
                        input.text = link.textToInput;
                        input.onEndEdit.Invoke(input.text);
                    }
                    else
                        hotspot.GetComponentInChildren<ButtonExtended>().onClick.Invoke();

                    Require(link.nextStageID == "exit" ? player.ActiveStage == null :
                        player.ActiveStage?.stageID == link.nextStageID, "Hotspot failed: " + stage.stageID);
                    // Let Unity release textures and links destroyed by the previous transition.
                    yield return null;
                }
            }

            string preview = scenario.scenarioID == "maltego_identity" ? "candidate_b" : "addresses_found";
            player.ForceStop();
            player.StartStage(preview);
            player.ShowLastFrame();
            Capture(frameObject, scenario.scenarioID);
            player.ForceStop();
            player.StartStage("start");
            Require(player.ActiveStage.stageID == "start", "Reset failed.");
            // Re-selecting an Apps entry can interrupt a running animation.
            player.SetupAppImage(scenario);
            Require(player.ActiveStage.stageID == "start" && player.ActiveStage.frames[0].Image != null,
                "Reopening the same scenario failed.");
            AppScenario alternate = manager.Scenarios.First(item => item.appID == "maltego" && item != scenario);
            player.SetupAppImage(alternate);
            Require(player.ActiveStage.stageID == "start" && player.ActiveStage.frames[0].Image != null,
                "Switching scenarios during playback failed.");
            UnityEngine.Object.DestroyImmediate(frameObject);
        }
        UnityEngine.Object.DestroyImmediate(managerObject);
    }

    private static void Capture(GameObject frame, string name)
    {
        var cameraObject = new GameObject("Verification camera", typeof(Camera));
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        var target = new RenderTexture(1000, 640, 24);
        camera.targetTexture = target;
        var canvasObject = new GameObject("Verification canvas", typeof(RectTransform), typeof(Canvas));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = camera;
        canvas.planeDistance = 1;
        frame.transform.SetParent(canvasObject.transform, false);
        frame.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        Canvas.ForceUpdateCanvases();
        camera.Render();
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        var texture = new Texture2D(1000, 640, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, 1000, 640), 0, 0);
        texture.Apply();
        File.WriteAllBytes(Path.Combine(Output, name + ".png"), texture.EncodeToPNG());
        RenderTexture.active = previous;
        frame.transform.SetParent(null, false);
        camera.targetTexture = null;
        UnityEngine.Object.DestroyImmediate(texture);
        UnityEngine.Object.DestroyImmediate(target);
        UnityEngine.Object.DestroyImmediate(canvasObject);
        UnityEngine.Object.DestroyImmediate(cameraObject);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
