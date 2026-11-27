using System;

public static class AiReconTerminal
{
    public const string CommandName = "ai-recon";

    public static (string, Command) Start(string[] tokens, Command definition)
    {
        if (tokens.Length == 1 || (tokens.Length == 2 && (tokens[1] == "-h" || tokens[1] == "--help")))
            return (definition.output, null);

        string arguments = string.Join(" ", tokens, 1, tokens.Length - 1);
        string result = arguments.StartsWith("-t ", StringComparison.Ordinal)
            ? FindOutput(definition, arguments) : null;
        return result == null ? (definition.errorSub, null) : (result, new Session(definition));
    }

    private static string FindOutput(Command definition, string input)
    {
        return definition.subcommands.Find(entry =>
            string.Equals(entry.subcommand, input, StringComparison.OrdinalIgnoreCase))?.output;
    }

    public sealed class Session : Command
    {
        private readonly Command definition;
        private bool reviewedEvidence;

        internal Session(Command definition)
        {
            this.definition = definition;
            command = definition.command;
            requiredSkillID = definition.requiredSkillID;
            isTool = true;
        }

        public (string, Command) Execute(string input)
        {
            switch (input.ToLowerInvariant())
            {
                case "evidence":
                    string evidence = FindOutput(definition, "evidence");
                    reviewedEvidence = evidence != null;
                    return (evidence ?? definition.errorSub, this);
                case "engine":
                    if (!reviewedEvidence)
                        return ("Review the response first with 'evidence'.", this);
                    break;
                case "summary":
                case "help":
                    input = reviewedEvidence ? "reviewed" : "pending";
                    break;
                case "reset":
                    return ("Replay cleared. Run ai-recon again to start a new session.", null);
                default:
                    return ("Use 'help' to see the available replay commands.", this);
            }

            return (FindOutput(definition, input) ?? definition.errorSub, this);
        }
    }
}
