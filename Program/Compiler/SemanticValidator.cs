using HCLI.Program.Core.ConsoleComm;
using ModuleContracts.Feedback.Error;
using ModuleContracts.Feedback.Warning;
using ModuleContracts.Operations;

namespace HCLI.Program.Compiler
{
    internal class SemanticValidator
    {
        private ConsoleView _consoleView;

        internal SemanticValidator() 
        {
            _consoleView = Runtime.ConsoleView;
        }


        /// <returns>Wheter the validation was successful or not.</returns>
        internal bool Validate(OperationChain operationChain)
        {
            Dictionary<int, >

            for (var op in operationChain.)

            if (operationChain.Command == null)
            {
                Runtime.ContractsForModules.ConsoleViewContract.PresentFeedback(new UnknownCommand($"The command {operationChain.Raw} is uknown."));
                return false;
            }

            if (operationChain.RequiredArgs.Count != operationChain.RequiredArgsCount)
            {
                _consoleView.PresentFeedback(new MissingRequiredArgument());
                return false;
            }

            /*if (userInput.OptionalArgs.Count > userInput.OptionalArgsCount)  ---- ez lehet nem kell egyáltalán.
            {
                Runtime.ConsoleView.PresentFeedback(new UnusedOptionalArgument());
            }*/ 

            return true;

        }

    }
}
