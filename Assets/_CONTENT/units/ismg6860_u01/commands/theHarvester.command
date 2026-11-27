{
  "command": "theHarvester",
  "isTool": false,
  "output": "theHarvester 4.2.0 - supported local subset\nUsage: theHarvester -d DOMAIN -b SOURCE[,SOURCE...]\n  -h, --help       Show help\n  -d, --domain     Target domain (case-insensitive)\n  -b, --source     crtsh, certspotter, bing\nCertificate sources discover hostnames; Bing indexes published contacts.\nThis historical Bing profile uses local observations, not a current integration.\nLocal run records show provider, collection date and source URL.\nExamples:\n  theHarvester -d novasolutions.com -b crtsh,certspotter\n  theHarvester -b bing -d novasolutions.com\n  theHarvester -d lab.meridianworks.example -b crtsh,certspotter\n  theHarvester -d meridianworks.example -b crtsh\nTargets: novasolutions.com, meridianworks.example, lab.meridianworks.example\nNo exports or live collection are supported.",
  "errorSub": "Unsupported arguments. Use theHarvester -h.",
  "handler": "theHarvester",
  "dataFile": "commands/data/footprinting.json",
  "subcommands": []
}
