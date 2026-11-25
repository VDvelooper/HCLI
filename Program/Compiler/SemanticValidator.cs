using HCLI.Program.Core.ConsoleComm;
using ModuleContracts.Feedback.Error;
using ModuleContracts.Feedback.Warning;
using ModuleContracts.Operations;
using System.Numerics;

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
            bool fatalValidationError = false;

            if (operationChain == null)
            {
                Runtime.ConsoleView.PresentFeedback(new InternalNullExeption($"The operation chain could not be assembled."));
                return false;
            }
            
            if (operationChain.ArgumentOperations == null)
            {
                Runtime.ConsoleView.PresentFeedback(new InternalNullExeption($"Operation chain: Argument operation set was null."));
                fatalValidationError = true;
            }

            if (operationChain.UnaryOperations == null)
            {
                Runtime.ConsoleView.PresentFeedback(new InternalNullExeption($"Operation chain: Unary operation set was null."));
                fatalValidationError = true;
            }

            if (operationChain.BinaryOperations == null)
            {
                Runtime.ConsoleView.PresentFeedback(new InternalNullExeption($"Operation chain: Binary operation set was null."));
                fatalValidationError = true;
            }

            if (operationChain.Flags == null)
            {
                Runtime.ConsoleView.PresentFeedback(new InternalNullExeption($"Operation chain: Flag set was null."));
                fatalValidationError = true;
            }

            if (fatalValidationError)
                return false;



            foreach (var pair in operationChain.ArgumentOperations!)
            {
                ArgumentOperation argOp = pair.Value;


                if (!HandleNullExeptions(argOp))
                    return false;


                if (argOp.OptionalArgs.Count > argOp.OptionalArgsCount) // ----ez lehet nem kell egyáltalán.
                {
                    Runtime.ConsoleView.PresentFeedback(new UnusedOptionalArgument());
                }



            }

            foreach (var pair in operationChain.UnaryOperations!)
            {
                UnaryOperation unaryOp = pair.Value;


                if (!HandleNullExeptions(unaryOp))
                    return false;


                if (!unaryOp.IsAnyDataTypeCorrect())
                {
                    _consoleView.PresentFeedback(new TypeNotMatchingExeption());
                    return false;
                }

            }

            foreach (var pair in operationChain.BinaryOperations!)
            {
                BinaryOperation binaryOp = pair.Value;


                if (!HandleNullExeptions(binaryOp))
                    return false;


                if (!binaryOp.IsAnyDataTypeCorrect())
                {
                    _consoleView.PresentFeedback(new TypeNotMatchingExeption());
                    return false;
                }
            }

            return true;

        }

        internal bool HandleNullExeptions(ArgumentOperation argOp)
        {
            if (argOp.Command == null)
            {
                Runtime.ContractsForModules.ConsoleViewContract.PresentFeedback(new UnknownCommand($"The command {argOp.Raw} is uknown."));
                return false;
            }

            if (argOp.RequiredArgs.Count != argOp.RequiredArgsCount)
            {
                _consoleView.PresentFeedback(new MissingRequiredArgument());
                return false;
            }

            return true;
        }

        internal bool HandleNullExeptions(UnaryOperation unaryOp)
        {
            if (unaryOp.IsDataEmpty())
            {
                _consoleView.PresentFeedback(new MissingValueExeption());
                return false;
            }

            return true;
        }

        internal bool HandleNullExeptions(BinaryOperation binaryOp)
        {
            if (binaryOp.IsDataEmpty())
            {
                _consoleView.PresentFeedback(new MissingValueExeption());
                return false;
            }

            return true;
        }
    }
}
