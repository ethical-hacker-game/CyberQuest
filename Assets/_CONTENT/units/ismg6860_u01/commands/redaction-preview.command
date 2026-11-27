{
  "command": "redaction-preview",
  "isTool": false,
  "requiredSkillID": "redactionpreview",
  "output": "Usage:\n  redaction-preview sidebar internal\n  redaction-preview sidebar public\n  redaction-preview appendix internal\n  redaction-preview appendix public",
  "errorSub": "Unknown exhibit.\nUsage:\n  redaction-preview sidebar internal\n  redaction-preview sidebar public\n  redaction-preview appendix internal\n  redaction-preview appendix public",
  "subcommands": [
    {
      "subcommand": "sidebar internal",
      "output": "REDACTION PREVIEW | Sidebar | Internal\nTechNova: Company announcement supports the public role.\nProfile comparison: Family and contact details are restricted.\nNorthTec: The reference shows account identifiers and roles. Retain the source reference internally.\nNova Solutions: Subject of the correction."
    },
    {
      "subcommand": "sidebar public",
      "output": "REDACTION PREVIEW | Sidebar | Public\nTechNova: Cite the company announcement for the role.\nNorthTec: Describe account identifiers and roles as exposed categories.\nNova Solutions: Label it separately as the subject of the correction.\nFamily details, personal contact details and account rows omitted."
    },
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
