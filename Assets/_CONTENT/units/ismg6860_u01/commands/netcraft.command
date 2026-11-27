{
  "command": "netcraft",
  "output": "Netcraft research tools\nOpening Site Report. Use Search DNS to search the hostname index.",
  "errorSub": "Usage: netcraft [report|search]. Enter the target in the browser.",
  "action": "openBrowser",
  "actionInfo": "https://sitereport.netcraft.com/index.html",
  "subcommands": [
    {"subcommand": "--help", "output": "Netcraft launcher options\n  search  Open Search DNS to look up indexed hostnames.\n  report  Open Site Report to review dated hosting observations."},
    { "subcommand": "report", "output": "Opening Netcraft Site Report...", "action": "openBrowser", "actionInfo": "https://sitereport.netcraft.com/index.html" },
    { "subcommand": "search", "output": "Opening Netcraft Search DNS...", "action": "openBrowser", "actionInfo": "https://searchdns.netcraft.com/index.html" }
  ]
}
