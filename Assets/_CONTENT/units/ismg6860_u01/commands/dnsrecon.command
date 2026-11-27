{
  "command": "dnsrecon",
  "isTool": false,
  "output": "DNSRecon 1.1.5 - supported local subset\nUsage: dnsrecon -d DOMAIN [-t std|brt|axfr] [-n RESOLVER]\n  -h, --help          Show help\n  -d, --domain        Target domain (case-insensitive)\n  -t, --type          Enumeration type (default: std)\n  -n, --name_server   One local resolver address\n  -D, --dictionary    Bundled wordlist: wordlists/u01-hosts.txt (brt only)\n  --iw                Continue after wildcard detection (brt only)\n  -f                  Filter wildcard answers (brt only; always applied locally)\nResolvers: 192.0.2.53, 198.51.100.30, 203.0.113.53, 203.0.113.54\nTimeout profile: 192.0.2.54\nExamples:\n  dnsrecon -d novasolutions.com -t std\n  dnsrecon -D wordlists/u01-hosts.txt -t brt -d novasolutions.com\n  dnsrecon -d meridianworks.example -D wordlists/u01-hosts.txt -t brt --iw\n  dnsrecon -d novasolutions.com -t axfr\n  dnsrecon -d lab.meridianworks.example -t axfr\nTargets: novasolutions.com, meridianworks.example, lab.meridianworks.example\nDNS enumeration represents active interaction, simulated entirely locally.\nUnknown targets have no local data; no real DNS query is sent.",
  "errorSub": "Unsupported arguments. Use dnsrecon -h.",
  "handler": "dnsrecon",
  "dataFile": "commands/data/footprinting.json",
  "subcommands": []
}
