using ModuleContracts.Abstractions;
using ModuleContracts.Feedback;
using ModuleContracts.Operations;
using ModuleContracts.ServiceContracts;

namespace HCLI.Program.Compiler
{
    public class CommandExecuter : ICommandExecuterContract
    {
        public void ExecuteCommand(OperationChain? operationChain)
        {
            if (operationChain == null) return;

            IFeedback feedback;

            feedback = operationChain.Command.Execute(operationChain);

            Runtime.ConsoleView.PresentFeedback(feedback);


            Runtime.ConsoleView.Message();
            

            if (operationChain.TryGetFlag(FlagID.Debug, out _))
            {
                Runtime.ContractsForModules.ConsoleViewContract.Debug(
                    $"Debug details:\n" +
                    $"Full command: {operationChain.Raw}\n" +
                    $"Lexed command: {operationChain.Command}\n" +
                    $"Required args count: {operationChain.RequiredArgs.Count}\n" +
                    $"Optional args count: {operationChain.OptionalArgs.Count}"
                );
                Runtime.ContractsForModules.ConsoleViewContract.Debug("Found flags:");
                operationChain.DetectedFlags.ForEach(flag => Runtime.ContractsForModules.ConsoleViewContract.Debug($"  {flag.FlagDefinition.Name}"));

                Runtime.ConsoleView.Message();
            }            
        }
    }
}

