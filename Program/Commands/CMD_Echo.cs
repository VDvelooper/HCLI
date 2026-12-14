using ModuleContracts.Abstractions;
using ModuleContracts.Feedback;
using ModuleContracts.Operations;

namespace HCLI.Program.Commands
{
    internal class CMD_Echo : ArgumentExpression
    {
        public string Syntax { get; }
        public int RequiredArgCount { get; }
        public int OptionalArgCount { get; }
        public string Description { get; }
        public ModuleBase? ParentModule { get; }

        public CMD_Echo(string syntax, int requiredArgCount, int optionalArgCount, string description, ModuleBase? parentModule = null)
        {
            Syntax = syntax;
            RequiredArgCount = requiredArgCount;
            OptionalArgCount = optionalArgCount;
            Description = description;
            ParentModule = parentModule;
        }

        public IFeedback? Run(ArgumentOperation userInput)
        {
            Runtime.ConsoleView.Message(userInput.RequiredArgs[0]);
            return null;
        }
    }
}
