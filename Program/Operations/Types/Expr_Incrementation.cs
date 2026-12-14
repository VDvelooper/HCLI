using ModuleContracts.Abstractions.Operations;
using ModuleContracts.Operations.Experssions;

namespace HCLI.Program.Operations.Types
{
    internal class Expr_Incrementation : UnaryExpression, IOperation
    {
        public string OperationName { get; private set; }
        public string OperationSymbol { get; private set; }
        public int OperandCount { get; private set; }
        public bool OperandBeforeSymbol { get; set; }
        public Type OperandType { get; private set; }

        public Expr_Incrementation(Type operandType) : base(operandType)
        {
            OperationName = "Incrementation";
            OperationSymbol = "++";
            OperandCount = 1;
            OperandBeforeSymbol = true;
            OperandType = typeof(double);
        }

        public override object Evaluate()
        {
            if (double.TryParse(Operand.ToString(), out double resoult))
                return resoult + 1;
            else 
                return Operand;
        }

        public OperationData? Execute(List<OperationData> data)
        {
            if (data.Count == 0) return null;

            if (data[0].DoubleValue == null) return null;

            OperationData ret = new OperationData();

            ret.DoubleValue = data[0].DoubleValue + 1;

            return ret;
        }

        public bool TryConvertToOprType(string raw, out OperationData operand)
        {
            operand = new OperationData();

            double value = 0;
            bool success = false;

            if (double.TryParse(raw, out value))
            {
                operand.DoubleValue = value;
                success = true;
            }

            return success;
        }

        public bool TryConvertToOprType(List<string> raw, out List<OperationData>? operands)
        {
            operands = new List<OperationData>();

            double value = 0;

            foreach (string r in raw)
            {
                if (double.TryParse(r, out value))
                    operands.Add(new OperationData() { DoubleValue = value });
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
