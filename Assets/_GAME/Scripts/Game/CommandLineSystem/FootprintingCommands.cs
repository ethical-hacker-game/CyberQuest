using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>Bounded CLI implementations; definitions opt in, leaving legacy commands unchanged.</summary>
public static class FootprintingCommands
{
    private static readonly Regex DomainPattern = new Regex(
        @"^(?=.{1,253}$)(?:[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\.)+[a-z]{2,63}$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static string Execute(string input, Command definition)
    {
        bool harvester = definition.handler == "theHarvester";
        if (!harvester && definition.handler != "dnsrecon")
            return "Command handler is unavailable.";

        // Tokenize quoted wordlist paths without interpreting shell escapes or shell operators.
        string[] tokens = Regex.Matches(input, "\"[^\"]*\"|'[^']*'|[^\\s]+")
            .Cast<Match>().Select(m => m.Value).Skip(1).ToArray();
        if (tokens.Length == 0 || (tokens.Length == 1 && (tokens[0] == "-h" || tokens[0] == "--help")))
            return definition.output;

        if (!TryParse(tokens, harvester, out Dictionary<string, string> options, out string error))
            return error + "\nUse " + definition.command + " -h for the supported options.";
        if (!options.TryGetValue("-d", out string domain))
            return "[-] Missing required domain (-d).";
        if (!DomainPattern.IsMatch(domain))
            return "[-] Invalid domain. Supply a domain name without a scheme, path or port.";
        domain = domain.ToLowerInvariant();

        try
        {
            string root = ContentLoader.GetContentPath(ContentPaths.ActiveUnitRoot());
            string dataPath = ResolveLocalPath(root, definition.dataFile);
            FootprintingData data = JsonUtility.FromJson<FootprintingData>(File.ReadAllText(dataPath));
            if (data == null)
                throw new InvalidDataException("Empty footprinting dataset.");
            return harvester ? Harvest(domain, options, data) : Enumerate(domain, options, data, root);
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException
            || exception is ArgumentException)
        {
            Debug.LogWarning("Footprinting content unavailable: " + exception.Message);
            return "[-] Local tool data is unavailable. No lookup was performed.";
        }
    }

    private static bool TryParse(string[] tokens, bool harvester,
        out Dictionary<string, string> options, out string error)
    {
        options = new Dictionary<string, string>();
        error = null;
        var aliases = new Dictionary<string, string>
        {
            { "--domain", "-d" }, { "--source", "-b" }, { "--type", "-t" },
            { "--dictionary", "-D" }, { "--name_server", "-n" }
        };
        for (int i = 0; i < tokens.Length; i++)
        {
            string key = aliases.TryGetValue(tokens[i], out string alias) ? alias : tokens[i];
            bool flag = !harvester && (key == "--iw" || key == "-f");
            bool valid = key == "-d" || (harvester ? key == "-b" :
                key == "-t" || key == "-D" || key == "-n" || flag);
            if (!valid) { error = "[-] Unsupported argument: " + tokens[i]; return false; }
            if (options.ContainsKey(key)) { error = "[-] Repeated option: " + key; return false; }
            if (flag) { options.Add(key, "true"); continue; }
            if (i + 1 >= tokens.Length || tokens[i + 1].StartsWith("-", StringComparison.Ordinal))
            { error = "[-] Missing value for " + key; return false; }
            string value = tokens[++i];
            if (value.StartsWith("\"", StringComparison.Ordinal) || value.StartsWith("'", StringComparison.Ordinal))
            {
                if (value.Length < 2 || value[value.Length - 1] != value[0])
                { error = "[-] Unclosed quoted value for " + key; return false; }
                value = value.Substring(1, value.Length - 2);
            }
            if (string.IsNullOrWhiteSpace(value)) { error = "[-] Empty value for " + key; return false; }
            options.Add(key, value);
        }
        return true;
    }

    private static string Harvest(string domain, Dictionary<string, string> options, FootprintingData data)
    {
        if (!options.TryGetValue("-b", out string sourceList))
            return "[-] Missing required source (-b). Supported: crtsh, certspotter, bing.";
        string[] sources = sourceList.Split(',').Distinct(StringComparer.Ordinal).ToArray();
        if (sources.Any(s => s != "crtsh" && s != "certspotter" && s != "bing"))
            return "[-] Unknown source. Supported: crtsh, certspotter, bing.";
        var zone = data.zones.Find(z => z.domain == domain);
        if (zone == null) return UnknownTarget(domain);

        var output = new StringBuilder("theHarvester 4.2.0\n[*] Target: " + domain + "\n");
        var findings = new List<FootprintingData.Finding>();
        var provenance = new List<string>();
        int failures = 0;
        foreach (string name in sources)
        {
            output.AppendLine("[*] Searching " + name + ".");
            var source = zone.sources.Find(s => s.name == name);
            if (source == null || source.status != "completed")
            {
                failures++;
                output.AppendLine("[-] " + name + ": " + (source?.error ?? "Local source data unavailable."));
                continue;
            }
            foreach (var finding in source.findings)
            {
                findings.Add(finding);
                provenance.Add(name + " | " + finding.type + " | " + finding.value + " | "
                    + finding.collected + " | " + finding.url);
            }
        }
        AppendFindings(output, findings, "email", "Emails");
        AppendFindings(output, findings, "host", "Hosts");
        AppendFindings(output, findings, "ip", "IPs");
        // This is a local inspectable record, not a claimed native report export.
        output.AppendLine("\nLocal run record (source | type | finding | collection date | source URL):");
        foreach (string observation in provenance) output.AppendLine(observation);
        output.AppendLine(failures == 0 ? "Run status: completed." :
            failures == sources.Length ? "Run status: failed; no source completed." : "Run status: partial; completed-source findings retained.");
        return output.ToString().TrimEnd();
    }

    private static void AppendFindings(StringBuilder output, List<FootprintingData.Finding> findings,
        string type, string label)
    {
        string[] values = findings.Where(f => f.type == type).Select(f => f.value)
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(v => v, StringComparer.Ordinal).ToArray();
        output.AppendLine("\n[*] " + label + " found: " + values.Length);
        foreach (string value in values) output.AppendLine(value);
    }

    private static string Enumerate(string domain, Dictionary<string, string> options,
        FootprintingData data, string root)
    {
        string mode = options.TryGetValue("-t", out string scanType) ? scanType : "std";
        if (mode != "std" && mode != "brt" && mode != "axfr")
            return "[-] Unsupported enumeration type: " + mode + ". Supported: std, brt, axfr.";
        if (mode != "brt" && (options.ContainsKey("-D") || options.ContainsKey("--iw") || options.ContainsKey("-f")))
            return "[-] -D, --iw and -f require -t brt.";
        string[] words = null;
        if (mode == "brt")
        {
            if (!options.TryGetValue("-D", out string dictionary))
                return "[-] Missing dictionary (-D). Use wordlists/u01-hosts.txt.";
            if (dictionary != data.wordlist)
                return "[-] Dictionary file not found. Available: " + data.wordlist;
            words = File.ReadAllLines(ResolveLocalPath(root, dictionary)).Select(w => w.Trim())
                .Where(w => w.Length > 0 && !w.StartsWith("#", StringComparison.Ordinal)).Distinct().ToArray();
        }
        if (options.TryGetValue("-n", out string address))
        {
            var resolver = data.resolvers.Find(r => r.address == address);
            if (resolver == null) return "[-] No local resolver data for " + address + ". No lookup was performed.";
            if (!resolver.available) return "[-] DNS query timed out at resolver " + address + ". No DNS answer received.";
        }
        var zone = data.zones.Find(z => z.domain == domain);
        if (zone == null) return UnknownTarget(domain);
        var output = new StringBuilder("DNSRecon 1.1.5\n[*] Performing " + mode + " enumeration for " + domain + "\n");
        if (mode == "brt")
        {
            if (!string.IsNullOrEmpty(zone.wildcardAddress))
            {
                output.AppendLine("[*] Wildcard resolution is enabled on this domain");
                output.AppendLine("[*] Wildcard A " + zone.wildcardAddress);
                if (!options.ContainsKey("--iw"))
                    return output + "[-] Domain bruteforcing aborted. Use --iw to continue; wildcard answers are excluded from unique assets.";
            }
            var discovered = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string word in words)
            {
                string host = word + "." + domain;
                var records = zone.records.Where(r => r.owner == host &&
                    (r.type == "A" || r.type == "AAAA" || r.type == "CNAME")).ToList();
                if (records.Count > 0)
                {
                    foreach (var record in records) output.AppendLine(FormatRecord(record));
                    discovered.Add(host);
                }
                else output.AppendLine(string.IsNullOrEmpty(zone.wildcardAddress) ?
                    "[-] " + host + ": NXDOMAIN" : "[*] " + host + ": wildcard answer excluded");
            }
            output.AppendLine("[*] Unique hosts found: " + discovered.Count);
        }
        else if (mode == "axfr")
        {
            foreach (var ns in zone.records.Where(r => r.type == "NS" && r.owner == domain))
            {
                output.AppendLine("[*] Trying NS server " + ns.value);
                if (!zone.allowAxfr) { output.AppendLine("[-] Zone Transfer Failed: REFUSED"); continue; }
                output.AppendLine("[*] Zone Transfer successful");
                var records = zone.records.Where(r => r.owner == domain ||
                    r.owner.EndsWith("." + domain, StringComparison.Ordinal)).ToList();
                foreach (var record in records) output.AppendLine(FormatRecord(record));
                output.AppendLine("[*] Records found: " + records.Count);
            }
        }
        else
        {
            var records = zone.records.Where(r => r.owner == domain &&
                (r.type == "SOA" || r.type == "NS" || r.type == "A" || r.type == "AAAA" || r.type == "MX")).ToList();
            var referenced = records.Where(r => r.type == "NS" || r.type == "MX").Select(r => r.value).ToHashSet();
            records.AddRange(zone.records.Where(r => referenced.Contains(r.owner) && (r.type == "A" || r.type == "AAAA")));
            foreach (var record in records) output.AppendLine(FormatRecord(record));
            output.AppendLine("[*] Records found: " + records.Count);
        }
        return output.ToString().TrimEnd();
    }

    private static string FormatRecord(FootprintingData.Record record)
    {
        return "[*] " + record.type + " " + record.owner + " "
            + (record.type == "MX" ? record.preference + " " : "") + record.value + " TTL " + record.ttl;
    }

    private static string UnknownTarget(string domain) =>
        "[-] No local dataset for " + domain + ". This is not a DNS negative answer or a completed empty search.";

    private static string ResolveLocalPath(string root, string relative)
    {
        string prefix = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        string path = Path.GetFullPath(Path.Combine(prefix, relative ?? ""));
        if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Tool data must stay inside the active unit.");
        return path;
    }
}
