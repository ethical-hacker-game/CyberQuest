{
  "command": "redaction-preview",
  "isTool": false,
  "output": "Usage:\n  redaction-preview appendix internal\n  redaction-preview appendix public",
  "errorSub": "Unknown exhibit.\nUsage:\n  redaction-preview appendix internal\n  redaction-preview appendix public",
  "subcommands": [
    {
      "subcommand": "appendix internal",
      "output": "REDACTION PREVIEW | Appendix | Internal\nRetain source references, profile links and the raw mail header in the restricted source file.\nThe release decision names the audience for the supporting material."
    },
    {
      "subcommand": "appendix public",
      "output": "REDACTION PREVIEW | Appendix | Public\nKeep methods, dates, redacted findings and the corrections channel.\nRemove profile links, raw mail headers and private identifiers."
    }
  ]
}
