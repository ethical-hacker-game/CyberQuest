{
  "command": "ai-recon",
  "isTool": true,
  "output": "AI-RECON | Service review\nUsage: ai-recon -t www.novasolutions.com [--scan-profile smart]\nReview the service response, then enter 'evidence'.",
  "errorSub": "Unsupported target or arguments. Use ai-recon --help.",
  "action": null,
  "actionInfo": null,
  "handler": null,
  "dataFile": null,
  "requiredSkillID": null,
  "subcommands": [
    {
      "subcommand": "-t www.novasolutions.com",
      "output": "[+] Reviewing service response...\nTARGET  www.novasolutions.com (198.51.100.24)\nPROFILE smart | 2026-11-01\nSERVICE OpenAI-compatible API\nSIGNAL  Model-list response observed\nNEXT    evidence",
      "action": null,
      "actionInfo": null
    },
    {
      "subcommand": "-t www.novasolutions.com --scan-profile smart",
      "output": "[+] Reviewing service response...\nTARGET  www.novasolutions.com (198.51.100.24)\nPROFILE smart | 2026-11-01\nSERVICE OpenAI-compatible API\nSIGNAL  Model-list response observed\nNEXT    evidence",
      "action": null,
      "actionInfo": null
    },
    {
      "subcommand": "pending",
      "output": "TARGET  www.novasolutions.com (198.51.100.24)\nPROFILE smart | 2026-11-01\nSERVICE OpenAI-compatible API\nSIGNAL  Model-list response observed\nNEXT    evidence",
      "action": null,
      "actionInfo": null
    },
    {
      "subcommand": "reviewed",
      "output": "TARGET  www.novasolutions.com (198.51.100.24)\nPROFILE smart | 2026-11-01\nSERVICE OpenAI-compatible API\nSIGNAL  Model-list response observed\nENGINE  Unknown\nCommands: evidence, engine, summary, reset, exit",
      "action": null,
      "actionInfo": null
    },
    {
      "subcommand": "evidence",
      "output": "GET /v1/models\nHTTP 200 OK | application/json\n{\"object\": \"list\", \"data\": [{\"id\": \"nova-assist\", \"object\": \"model\"}]}\nThe response uses the OpenAI model-list format.\nCapture ID: NOVA-SVC-20261101\nCommands: evidence, engine, summary, reset, exit",
      "action": null,
      "actionInfo": null
    },
    {
      "subcommand": "engine",
      "output": "Engine: Unknown\nThe model ID and response format are shared by compatible implementations. The recorded response contains no engine-specific evidence.",
      "action": null,
      "actionInfo": null
    }
  ]
}
