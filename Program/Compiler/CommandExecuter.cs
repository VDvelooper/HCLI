using ModuleContracts.Abstractions;
using ModuleContracts.Abstractions.Operations;
using ModuleContracts.Feedback;
using ModuleContracts.Feedback.Error;
using ModuleContracts.Operations;
using ModuleContracts.ServiceContracts;

namespace HCLI.Program.Compiler
{
    public class CommandExecuter : ICommandExecuterContract
    {
        public void ExecuteCommandChain(OperationChain? operationChain)
        {
            if (operationChain == null) return;

            IOperation? operation = null;
            ArgumentExpression? command = null;

            IFeedback? feedback = null;
            OperationData? logicOpResoult = null;

            int operationCount = 0;

            if (operationChain.UnaryOperations != null)
                operationCount += operationChain.UnaryOperations.Count;
            if (operationChain.BinaryOperations != null)
                operationCount += operationChain.BinaryOperations.Count;
            if (operationChain.ArgumentOperations != null)
                operationCount += operationChain.ArgumentOperations.Count;


            for (int i = 0; i < operationCount; i++)
            {

                if (operationChain.UnaryOperations!.ContainsKey(i))
                {
                    operation = operationChain.UnaryOperations[i].Operation;

                    logicOpResoult = operation.Execute(new List<OperationData>() { operationChain.UnaryOperations[i].Data });
                }
                else if (operationChain.BinaryOperations!.ContainsKey(i))
                {
                    operation = operationChain.BinaryOperations[i].Operation;

                    logicOpResoult = operation.Execute(operationChain.BinaryOperations[i].Data);
                }
                else if (operationChain.ArgumentOperations!.ContainsKey(i))
                {
                    command = operationChain.ArgumentOperations[i].Command;

                    feedback = command.Execute(operationChain.ArgumentOperations[i]);
                }
            }


            if (feedback == null && logicOpResoult != null)
            {
                if (logicOpResoult.DoubleValue != null)
                    Runtime.ConsoleView.Message(logicOpResoult.DoubleValue.ToString());
                else if (logicOpResoult.StringValue != null)
                    Runtime.ConsoleView.Message(logicOpResoult.StringValue);
                else if (logicOpResoult.BoolValue != null)
                    Runtime.ConsoleView.Message(logicOpResoult.BoolValue.ToString());
            }
            else if (feedback != null && logicOpResoult == null)
            {
                Runtime.ConsoleView.PresentFeedback(feedback);
            }
            else
            {
                Runtime.ConsoleView.PresentFeedback(new InternalNullExeption("CommandChainExecuter is not able to run any operation because all of them are null."));
            }

            Runtime.ConsoleView.Message();
            

            /*if (operationChain.TryGetFlag(FlagID.Debug, out _))
            {
                if (logicOpResoult.TryQuerryData(out bool? boolValue, out double? doubleValue, out string? stringValue))
                {
                    if (boolValue != null)
                    {
                        Runtime.ContractsForModules.ConsoleViewContract.Debug(
                            $"Debug details:\n" +
                            $"Full command: {command.Raw}\n" +
                            $"Lexed command: {operationChain.Command}\n" +
                            $"Required args count: {operationChain.RequiredArgs.Count}\n" +
                            $"Optional args count: {operationChain.OptionalArgs.Count}"
                        );

                        Runtime.ContractsForModules.ConsoleViewContract.Debug("Found flags:");
                        operationChain.DetectedFlags.ForEach(flag => Runtime.ContractsForModules.ConsoleViewContract.Debug($"  {flag.FlagDefinition.Name}"));

                        Runtime.ConsoleView.Message();
                    }
                }
            }*/
        }
    }
}

