using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AppImageLink : MonoBehaviour
{
    [SerializeField] private ButtonExtended button;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TextMeshProUGUI backgroundText;

    private RectTransform rectTransform;
    private AppImage appImage;
    private AppScenario.Link link;

    private bool requiresInput = false;

    public void SetupLink(AppImage appImage, AppScenario.Link link)
    {
        rectTransform = GetComponent<RectTransform>();

        this.appImage = appImage;
        this.link = link;

        requiresInput = link.textToInput.IsNullOrEmpty() == false;
        inputField.gameObject.SetActiveOptimized(requiresInput);
        rectTransform.anchoredPosition = link.linkPoistion * new Vector2(1, -1);
        rectTransform.sizeDelta = link.linkSize;

        if (requiresInput)
        {
            inputField.lineType = link.multilineInput
                ? TMP_InputField.LineType.MultiLineNewline
                : TMP_InputField.LineType.SingleLine;
            inputField.placeholder.GetComponent<TextMeshProUGUI>().text = link.textToInput;
            backgroundText.SetText(link.textToInput);
            inputField.SetTextWithoutNotify("");
        }
    }

    public void DisableInteractivity()
    {
        button.interactable = false;
        inputField.interactable = false;
    }

    public void Click()
    {
        if (requiresInput)
            return;

        appImage.StartStage(link.nextStageID);
    }

    public void InputText(string value)
    {
        string expected = link.textToInput;
        if (link.multilineInput)
        {
            value = value.Replace("\r\n", "\n").TrimEnd('\n');
            expected = expected.Replace("\r\n", "\n").TrimEnd('\n');
        }
        if(value != expected)
            return;

        appImage.StartStage(link.nextStageID);
    }
}
