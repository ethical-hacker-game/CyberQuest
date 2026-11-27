using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Exercises shipped definitions through the terminal dispatcher and real Unity JSON loading.</summary>
public static class FootprintingCommandTests
{
    private static int assertions;

    [MenuItem("Tools/CyberQuest/Verify Footprinting Commands")]
    public static void RunAll()
    {
        string previousUnit = ContentPaths.EditorActiveUnitID;
        var previousCommands = new System.Collections.Generic.Dictionary<string, Command>(CommandLineManager.Commands);
        try
        {
            if (GameController.SelectedUnit != null || EditorApplication.isPlaying)
                throw new InvalidOperationException("Run outside gameplay with no selected unit.");
            assertions = 0;
            ContentPaths.EditorActiveUnitID = "ismg6860_u01";
            CommandLineManager.Commands.Clear();
            foreach (var command in ContentLoader.ReturnListOfType<Command>(ContentPaths.ActiveUnitFolder("commands"), "command"))
                CommandLineManager.Commands.Add(command.command, command);

            Check("theHarvester", "Usage:");
            Check("theHarvester --help", "crtsh");
            Check("theHarvester -d novasolutions.com -b crtsh", "Hosts found: 3", "Emails found: 0");
            string combined = Check("theHarvester -d NOVASOLUTIONS.COM -b crtsh,certspotter", "Hosts found: 4", "Run status: completed", "2026-11-01");
            Require(combined == Run("theHarvester -b crtsh,certspotter -d novasolutions.com"), "Equivalent option orders");
            Check("theHarvester --domain novasolutions.com --source bing", "Emails found: 2", "https://novasolutions.com/contact");
            Check("theHarvester -d lab.meridianworks.example -b crtsh,certspotter", "Hosts found: 1", "timed out", "Run status: partial");
            Check("theHarvester -d meridianworks.example -b crtsh", "Hosts found: 0", "Run status: completed");
            Check("theHarvester -d meridianworks.example -b certspotter", "Run status: failed");
            Check("theHarvester -d novasolutions.com -b crtsh,crtsh", "Hosts found: 3");
            Check("theHarvester -b crtsh", "Missing required domain");
            Check("theHarvester -d https://novasolutions.com -b crtsh", "Invalid domain");
            Check("theHarvester -d missing.example -b crtsh", "No local dataset", "not a DNS negative");
            Check("theHarvester -d novasolutions.com -b fake", "Unknown source");
            Check("theHarvester -d novasolutions.com -b crtsh -f report", "Unsupported argument");
            Check("theHarvester -d", "Missing value");
            Check("theHarvester -d '' -b crtsh", "Empty value");
            Check("theHarvester -d ' -b crtsh", "Unclosed quoted value");
            Check("theHarvester -d novasolutions.com -d missing.example -b crtsh", "Repeated option");
            Check("theHarvester -d novasolutions.com -b CRTSH", "Unknown source");

            Check("dnsrecon", "Usage:");
            Check("dnsrecon -d novasolutions.com", "SOA novasolutions.com", "NS novasolutions.com ns1.novasolutions.com", "A novasolutions.com 198.51.100.24", "MX novasolutions.com 10 mail.novasolutions.com", "AAAA novasolutions.com 2001:db8:10::24", "Records found: 7");
            Require(Run("dnsrecon -d novasolutions.com -t std") == Run("dnsrecon -t std -d NOVASOLUTIONS.COM"), "DNS option orders");
            Check("dnsrecon -d novasolutions.com -t brt -D wordlists/u01-hosts.txt", "CNAME support.novasolutions.com helpdesk.servicecloud.example", "intranet.novasolutions.com: NXDOMAIN", "Unique hosts found: 5");
            Check("dnsrecon -d meridianworks.example -t brt -D wordlists/u01-hosts.txt", "Wildcard resolution", "bruteforcing aborted");
            Check("dnsrecon -d meridianworks.example -t brt -D wordlists/u01-hosts.txt --iw -f", "wildcard answer excluded", "Unique hosts found: 3");
            Check("dnsrecon -d novasolutions.com -t axfr", "REFUSED");
            string transfer = Check("dnsrecon -d lab.meridianworks.example -t axfr", "Zone Transfer successful", "MX lab.meridianworks.example 10 mail.lab.meridianworks.example", "Records found: 7");
            Require(!transfer.Contains("198.51.100.24"), "Transfer stays inside the alternate zone");
            Check("dnsrecon -d novasolutions.com -n 192.0.2.54", "timed out", "No DNS answer");
            Check("dnsrecon -d novasolutions.com -n 192.0.2.53", "Records found: 7");
            Check("dnsrecon -d novasolutions.com -n 1.1.1.1", "No local resolver data");
            Check("dnsrecon -d unknown.example", "No local dataset");
            Check("dnsrecon -d bad_domain.example", "Invalid domain");
            Check("dnsrecon -d novasolutions.com -t rvl", "Unsupported enumeration type");
            Check("dnsrecon -d novasolutions.com -t brt", "Missing dictionary");
            Check("dnsrecon -d novasolutions.com -t brt -D ../../secret", "Dictionary file not found");
            Check("dnsrecon -d novasolutions.com -D wordlists/u01-hosts.txt", "require -t brt");
            Check("dnsrecon -d novasolutions.com -t brt -D \"wordlists/u01-hosts.txt\"", "Unique hosts found: 5");
            Check("dig novasolutions.com A", "198.51.100.24");
            Check("dig novasolutions.com NS", "ns1.novasolutions.com");
            Check("no-such-command", "unknown command");

            Directory.CreateDirectory("output/footprinting");
            string result = "PASS: " + assertions + " footprinting command assertions.";
            File.WriteAllText("output/footprinting/verification.txt", result);
            Debug.Log(result);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            if (Application.isBatchMode) EditorApplication.Exit(1);
            throw;
        }
        finally
        {
            ContentPaths.EditorActiveUnitID = previousUnit;
            CommandLineManager.Commands.Clear();
            foreach (var pair in previousCommands) CommandLineManager.Commands.Add(pair.Key, pair.Value);
        }
    }

    private static string Run(string command)
    {
        var result = CommandLineManager.GetCommandResult(command, null);
        Require(result.Item2 == null, "One-shot terminal command: " + command);
        return result.Item1;
    }

    private static string Check(string command, params string[] expected)
    {
        string output = Run(command);
        foreach (string text in expected) Require(output.Contains(text), command + " expected " + text + "\n" + output);
        return output;
    }

    private static void Require(bool condition, string description)
    {
        assertions++;
        if (!condition) throw new InvalidOperationException(description);
    }
}
