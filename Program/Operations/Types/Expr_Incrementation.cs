using ModuleContracts.Abstractions.Operations;
using ModuleContracts.Feedback.Error;
using ModuleContracts.Operations.Experssions;

namespace HCLI.Program.Operations.Types
{
    internal class Expr_Incrementation : UnaryExpression
    {
        public override string Name { get; }
        public override string Syntax { get; }
        public override Type InputDataType { get; }
        public override int RequiredInputDataCount { get; }
        public override Type OutputDataType { get; }
        public override bool OperandBeforeSymbol { get; }
        public override string Description { get; }

        public Expr_Incrementation(Type operandType) 
        {
            Name = "Incrementation";
            Syntax = "++";
            InputDataType = typeof(double);
            RequiredInputDataCount = 1;
            OutputDataType = typeof(double);
            OperandBeforeSymbol = true;
            Description = "EEEEEEEEEE";
        }

        public override object Evaluate(OperationData data)
        {
            if (data.TryQuerryData<double>(out double ddata))
                return ddata++;
            else
                return new TypeConvertingExeption();
        }
    }
}
