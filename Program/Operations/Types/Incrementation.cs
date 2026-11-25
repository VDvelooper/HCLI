using ModuleContracts.Abstractions.Operations;

namespace HCLI.Program.Operations.Types
{
    internal class Incrementation : IOperation
    {
        public string OperationName { get; private set; }
        public string OperationSymbol { get; private set; }
        public int OperandCount { get; private set; }
        public bool OperandBeforeSymbol { get; private set; }
        public Type OperandType { get; private set; }

        public Incrementation()
        {
            OperationName = "Incrementation";
            OperationSymbol = "++";
            OperandCount = 1;
            OperandBeforeSymbol = true;
            OperandType = typeof(double);
        }

        public OperationInOutData? Execute(List<string> input)
        {
            List<OperationInOutData>? operandValues = new List<OperationInOutData>();

            if (TryConvertToOprType(input, out operandValues))
            {
                if (operandValues!.Count != OperandCount)
                    return null;

                OperationInOutData ret = operandValues[0];

                ret.DoubleValue++;

                return ret;

            }
            else return null;
        }

        public bool TryConvertToOprType(string raw, out OperationInOutData operand)
        {
            operand = new OperationInOutData();

            double value = 0;
            bool success = false;

            if (double.TryParse(raw, out value))
            {
                operand.DoubleValue = value;
                success = true;
            }

            return success;
        }

        public bool TryConvertToOprType(List<string> raw, out List<OperationInOutData>? operands)
        {
            operands = new List<OperationInOutData>();

            double value = 0;

            foreach (string r in raw)
            {
                if (double.TryParse(r, out value))
                    operands.Add(new OperationInOutData() { DoubleValue = value });
                else
                {
                    operands = null!;
                    return false;
                }
            }

            return true;

        }
    }
}
