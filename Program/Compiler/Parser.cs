using ModuleContracts.Abstractions;
using ModuleContracts.Abstractions.Operations;
using ModuleContracts.Feedback.Error;
using ModuleContracts.Operations;
using ModuleContracts.Operations.Expressions;
using ModuleContracts.ServiceContracts;

namespace HCLI.Program.Compiler
{
    public class Parser : ICommandParserContract
    {
        private static readonly Lexer _lexer = new Lexer();
        private static readonly FlagRegistry _flagRegistry = new FlagRegistry();
        

        internal OperationChain? Parse(string? raw)
        {
            if (string.IsNullOrEmpty(raw))
                return null;

            List<string> tokens = _lexer.Tokenize(raw);

            if (tokens.Count == 0) {
                return null;
            }


            List<Operation> operations = new List<Operation>();

            /*Dictionary<int, Operation> argOps = new Dictionary<int, ArgumentOperation>();
            Dictionary<int, UnaryOperation> unaryOps = new Dictionary<int, UnaryOperation>();
            Dictionary<int, BinaryOperation> binaryOps = new Dictionary<int, BinaryOperation>();*/
            List<ParsedFlag> parsedFlag = new List<ParsedFlag>();

            int lastPlace = 0;


            for (int i = 0; i < tokens.Count; i++)
            {

                string token = tokens[i];


                // ------------ argument operation check ------------

                if (TryParseArgumentOperation(i, token, tokens, out ArgumentOperation? argumentOperation) && argumentOperation != null/* &&  <- ide mit gondoltam mi kellene még?*/)
                {

                    argOps.Add(i, argumentOperation);
                    lastPlace = i;
                    lastPlace++;

                    continue;
                }


                // ------------ logical operation check ------------

                if (Runtime.OperationsRegistry.TryGetExpression(token, out IExpression? foundExpression) && foundExpression != null)
                {

                    int oprCount = foundExpression.OperandCount;

                    switch (foundExpression.OperandCount)
                    {
                        // every case is ending with a continue

                        case 1:

                            // unary op.

                            // we need this, because the found operation is IOperation type only. Basically => we need to parse again to specify the found operation
                            if (!TryParseUnaryOperation(i, foundExpression, tokens, out UnaryOperation? unaryOperation) || unaryOperation == null)
                                continue;

                            unaryOps.Add(lastPlace, unaryOperation);
                            lastPlace++;

                            continue;

                        case 2:

                            // binary op

                            if (!TryParseBinaryOperation(i, foundExpression, tokens, out BinaryOperation? binaryOperation) || binaryOperation == null)
                                continue;

                            binaryOps.Add(lastPlace, binaryOperation);
                            lastPlace++;

                            continue;

                        case 3:

                            // trinary op.

                            continue;

                        default:
                            Runtime.ConsoleView.PresentFeedback(new NotFound("The found operation's OperandCount is not acceptable."));
                            break;
                    }

                }


                // ------------ flag check ------------

                if (TryParseFlag(i, token, tokens, out ParsedFlag? flag) && flag != null)
                {
                    parsedFlag.Add(flag);
                }
            }


            Operation? currentOpration = null;

            int currPriority = 0;

            // első megadása fix
            if (unaryOps.ContainsKey(currPriority))
            {
                currentUnaryOp = unaryOps[currPriority];
            }
            else if (binaryOps.ContainsKey(currPriority))
            {
                currentBinaryOp = binaryOps[currPriority];
            }
            else if (argOps.ContainsKey(currPriority))
            {
                currentOpration = argOps[currPriority];
            }

            for (int pri = 0; pri < unaryOps.Count + binaryOps.Count + argOps.Count; pri++)
            {

                // zzz...

            }


            for (int i = 0; i < tokens.Count; currPriority++)
            {

                if (currentUnaryOp != null)
                {

                    i += currentUnaryOp.Operation.OperandCount + 1;

                }
                else if (currentBinaryOp != null)
                {

                    i += currentBinaryOp.Operation.OperandCount + 2;

                }
                else if (currentOpration != null)
                {

                    i += 1 + currentOpration.RequiredArgs.Count + currentOpration.OptionalArgs.Count;

                }





                currentUnaryOp = null;
                currentBinaryOp = null;
                currentOpration = null;

                if (unaryOps.ContainsKey(currPriority))
                {
                    currentUnaryOp = unaryOps[currPriority];
                }
                else if (binaryOps.ContainsKey(currPriority))
                {
                    currentBinaryOp = binaryOps[currPriority];
                }
                else if (argOps.ContainsKey(currPriority))
                {
                    currentOpration = argOps[currPriority];
                }

            }


            OperationChain? operationChain = new OperationChain(argOps, unaryOps, binaryOps, parsedFlag);

            if (operationChain == null)
            {
                Runtime.ContractsForModules.ConsoleViewContract.PresentFeedback(new InternalNullExeption("Generated OperationChain was null."));
                return null;
            }

            if (!Runtime.SemanticValidator.Validate(operationChain))
            {
                Runtime.ContractsForModules.ConsoleViewContract.PresentFeedback(new UnknownCommand("The given command couldn't be validated semanticly."));
                return null;
            }
            else
                return operationChain;
        }

        public ArgumentOperation? Parse(string? raw, ModuleBase sender)
        {
            /*if (string.IsNullOrEmpty(raw))
                return null;

            List<string> tokens = _lexer.Tokenize(raw);

            if (tokens.Count == 0)
            {
                return null;
            }


            string rawCommand = tokens[0];


            ICommand command = null!;
            List<string> reqArgs = new List<string>();
            List<string> optArgs = new List<string>();
            List<ParsedFlag> flags = new List<ParsedFlag>();



            int _reqArgsRemain = 0;
            int _optArgsRemain = 0;

            

            // Nem kellene a BaseCommandokat prioretizálni?
            if (Runtime.ModuleRegistry.TryGetModuleSubCommand(rawCommand, out ICommand? foundModuleCommand) && foundModuleCommand != null)
            {
                _reqArgsRemain = foundModuleCommand.RequiredArgCount;
                _optArgsRemain = foundModuleCommand.OptionalArgCount;
                command = foundModuleCommand;
            }
            else if (Runtime.ModuleRegistry.TryGetBaseCommand(rawCommand, out ICommand? found) && found != null)
            {
                _reqArgsRemain = found.RequiredArgCount;
                _optArgsRemain = found.OptionalArgCount;
                command = found;
            }
            else
            {
                Runtime.ConsoleView.PresentFeedback(new UnknownCommand($"The command {rawCommand} is uknown."));
                return null;
            }



            int returnReqArgs = _reqArgsRemain;
            int returnOptArgs = _optArgsRemain;
            bool flaggedWarning = false;



            for (int i = 1; i < tokens.Count; i++)
            {
                string token = tokens[i];

                if (IsTokenFlag(token))
                {
                    if (!_flagRegistry.TryGet(token, out FlagDefinition? foundFlag) || foundFlag == null)
                    {
                        Runtime.ConsoleView.PresentFeedback(new NotFound($"Flag was not found with the token \"{token}\"."));
                        return null;
                    }

                    ParsedFlag parsedFlag = new ParsedFlag(foundFlag);

                    List<string>? values = parsedFlag.FlagDefinition!.RequiresValue
                        ? GetFlagValues(tokens, ref i, foundFlag)
                        : null;

                    if (values != null)
                    {
                        parsedFlag.Values.AddRange(values);
                    }

                    flags.Add(parsedFlag);
                }
                else
                {
                    // parsing the arguments
                    string arg = tokens[i];

                    if (_reqArgsRemain > 0)
                    {
                        reqArgs.Add(arg);
                        _reqArgsRemain--;
                        continue;
                    }
                    else if (_optArgsRemain > 0)
                    {
                        optArgs.Add(arg);
                        _optArgsRemain--;
                        continue;
                    }
                    else if (!flaggedWarning)
                    {
                        Runtime.ContractsForModules.ConsoleViewContract.PresentFeedback(new UnusedOptionalArgument("CommandParser.cs"));
                    }
                }
            }

            ArgumentOperation? userInput = new ArgumentOperation(command, reqArgs, returnReqArgs, optArgs, returnOptArgs, flags, raw);

            if (userInput == null)
            {
                Runtime.ContractsForModules.ConsoleViewContract.PresentFeedback(new InternalNullExeption("Generated UserInput was null."));
                return null;
            }

            if (!Runtime.SemanticValidator.Validate(userInput))
            {
                Runtime.ContractsForModules.ConsoleViewContract.PresentFeedback(new UnknownCommand("The given command couldn't be validated semanticly."));
                return null;
            }
            else
                return userInput;*/
            return null;
        }


        // -- private -- //


        private bool TryParseArgumentInput(string token, out ArgumentExpression? argumentExpression, out ArgumentOperation? argumentOperation)
        {
            argumentExpression = null;
            argumentOperation = null;

            if (Runtime.CommandRegistry.TryGetHCLICommand(token, out argumentExpression!) && argumentExpression != null)
            {
                argumentOperation = new ArgumentOperation(argumentExpression, token);
                return true;
            }
            else if (Runtime.ModuleRegistry.TryGetModuleSubCommand(token, out argumentExpression!) && argumentExpression != null)
            {
                argumentOperation = new ArgumentOperation(argumentExpression, token);
                return true;
            }
            else if (Runtime.ModuleRegistry.TryGetBaseCommand(token, out argumentExpression!) && argumentExpression != null)
            {
                argumentOperation = new ArgumentOperation(argumentExpression, token);
                return true;
            }
            else
                return false;            
        }

        /// <summary>
        /// Finds the parameters for the given expression. Automaticly overrides the referenced ArgumentOperation object's RequiredArgs and OptionalArgs.
        /// </summary>
        /// <param name="expresion"></param>
        /// <param name="argumentOperation">The output.</param>
        /// <param name="prasingIteratorIndex"></param>
        /// <param name="tokens"></param>
        /// <returns>Wheter the required arguments were found.</returns>
        private bool TryGetParameters(ArgumentExpression expresion, ref ArgumentOperation argumentOperation, int prasingIteratorIndex, List<string> tokens)
        {
            List<string> requiredArguments = new List<string>();
            List<string> optionalArguments = new List<string>();

            int _reqArgsRemain = expresion.RequiredArgCount;
            int _optArgsRemain = expresion.OptionalArgCount;


            for (int i = prasingIteratorIndex; i < tokens.Count; i++)
            {
                string token = tokens[i];

                if (_reqArgsRemain > 0)
                {
                    requiredArguments.Add(token);
                    _reqArgsRemain--;
                    continue;
                }
                else if (_optArgsRemain > 0)
                {
                    optionalArguments.Add(token);
                    _optArgsRemain--;
                    continue;
                }
                else
                {
                    break;
                }
            }

            if (_reqArgsRemain > 0)
            {
                argumentOperation.RequiredArgs = requiredArguments;
                argumentOperation.OptionalArgs = optionalArguments;
                return true;
            }
            else { return false; }
        }

        private bool TryParseUnaryOperation(int prasingIteratorIndex, IOperation? foundOp, List<string> tokens, out UnaryOperation? unaryOperation)
        {

            unaryOperation = null;

            if (foundOp == null)
                return false;

            if (foundOp.OperandCount != 1)
                return false;

            int oprCount = foundOp.OperandCount;


            OperationData? operandsUnary = null;


            if (prasingIteratorIndex - 1 < tokens.Count && prasingIteratorIndex > 0)
            {
                string operandBefore = tokens[prasingIteratorIndex - 1];

                // do I need to tell the user that the value they've given to that spec. op cannot be converted?
                if (foundOp.TryConvertToOprType(operandBefore, out operandsUnary))
                    foundOp.OperandBeforeSymbol = false;
                    
            }
            else if (prasingIteratorIndex + 1 < tokens.Count && prasingIteratorIndex >= 0)
            {
                string operandAfter = tokens[prasingIteratorIndex + 1];

                // do I need to tell the user that the value they've given to that spec. op cannot be converted?
                if (foundOp.TryConvertToOprType(operandAfter, out operandsUnary))
                    foundOp.OperandBeforeSymbol = true;
            }
            else
            {
                Runtime.ConsoleView.PresentFeedback(new NotFound("Index is out of bounds when searching for unary operand."));
            }

            if (operandsUnary == null) return false;


            unaryOperation = new UnaryOperation(foundOp, operandsUnary);

            return true;
        }

        private bool TryParseBinaryOperation(int prasingIteratorIndex, IOperation? foundOp, List<string> tokens, out BinaryOperation? binaryOperation)
        {
            binaryOperation = default;


            if (foundOp == null)
                return false;


            int oprCount = foundOp.OperandCount;

            // IndexOutOfRangeException prev.
            if (prasingIteratorIndex + 1 >= tokens.Count || prasingIteratorIndex - 1 < 0)
            {
                Runtime.ConsoleView.PresentFeedback(new OutOfBounds());
                return false;
            }

            string operand1Raw = tokens[prasingIteratorIndex - 1];
            string operand2Raw = tokens[prasingIteratorIndex + 1];

            List<OperationData> operandsBinaryList = new List<OperationData>();
            OperationData operandsBinary = new OperationData();



            // do I need to tell the user that the value they've given to that spec. op cannot be converted?
            if (!foundOp.TryConvertToOprType(operand1Raw, out operandsBinary))
            {
                Runtime.ConsoleView.PresentFeedback(new TypeConvertingExeption($"The value of the '{operand1Raw}' operand can not be converted."));
                return false;
            }

            operandsBinaryList.Add(operandsBinary);


            // do I need to tell the user that the value they've given to that spec. op cannot be converted?
            if (!foundOp.TryConvertToOprType(operand2Raw, out operandsBinary))
                return false;

            operandsBinaryList.Add(operandsBinary);



            binaryOperation = new BinaryOperation(foundOp, operandsBinaryList);

            return true;
        }

        //private bool TryFind

        private bool TryParseFlag(int parsingIteratiorIndex, string token, List<string> tokens, out ParsedFlag? flag)
        {
            flag = null;

            if (!IsTokenFlag(token))
                return false;

            if (!_flagRegistry.TryGet(token, out FlagDefinition? foundFlag) || foundFlag == null)
            {
                Runtime.ContractsForModules.ConsoleViewContract.PresentFeedback(new NotFound($"Flag was not found with the token \"{token}\"."));
                return false;
            }

            flag = new ParsedFlag(foundFlag);

            List<string>? values = flag.FlagDefinition!.RequiresValue
                    ? GetFlagValues(tokens, ref parsingIteratiorIndex, foundFlag)
                    : null;

            if (values != null)
            {
                flag.Values.AddRange(values);
            }

            return true;

            /*for (int i = 0; i < tokens.Count; i++)
            {
                string token = tokens[i];

                


                

                flag.Add(parsedFlag);
            }*/
        }

        private bool IsTokenFlag(string token) => token.StartsWith("--");

        private  List<string> GetFlagValues(List<string> tokens, ref int i, FlagDefinition flagDef)
        {
            if (i + flagDef.RequiredValueCount >= tokens.Count)
                throw new ArgumentException($"A(z) '{flagDef.Syntax}' flag-hez {flagDef.RequiredValueCount} db érték szükséges.");

            List<string> foundValues = new List<string>();

            for (int x = i; x < tokens.Count; x++)
            {
                string value = tokens[x];
                foundValues.Add(value);
            }

            
            return foundValues;
        }
    }
}