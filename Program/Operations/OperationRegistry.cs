using HCLI.Program.Operations.Types;
using ModuleContracts.Abstractions.Operations;
using ModuleContracts.Operations.Expressions;

namespace HCLI.Program.Operations
{
    internal class OperationRegistry
    {
        public List<string> CorrectSyntax { get; private set; }
        public Dictionary<string, IExpression> UnaryOps { get; set; }
        public Dictionary<string, IExpression> BinaryOps { get; set; }
        public Dictionary<string, IExpression> TrinaryOps { get; set; }

        internal OperationRegistry()
        {
            UnaryOps = new Dictionary<string, IExpression>();
            BinaryOps = new Dictionary<string, IExpression>();
            TrinaryOps = new Dictionary<string, IExpression>();
            CorrectSyntax = new List<string>();

            InitializeOperator(new Op_Incrementation());
            InitializeOperator(new Op_Decrementation());
            
        }



        public bool DoesOperationExist(string operation)
        {
            return CorrectSyntax.Contains(operation);
        }


        public bool TryGetExpression(string operation, out IExpression? foundOp)
        {
            if (UnaryOps.ContainsKey(operation))
            {
                foundOp = UnaryOps[operation];
                return true;
            }
            else if (BinaryOps.ContainsKey(operation))
            {
                foundOp = BinaryOps[operation];
                return true;
            }
            else if (TrinaryOps.ContainsKey(operation))
            {
                foundOp = TrinaryOps[operation];
                return true;
            }

            foundOp = null;
            return false;
        }

        public bool IsCharPartOfMultiSymbOp(char c)
        {
            //bool b1 = UnaryOps.Where(p => p.Value.OperationSymbol.Contains(c) && p.Value.OperationSymbol.Length > 1).Any();
            //bool b2 = BinaryOps.Where(p => p.Value.OperationSymbol.Contains(c) && p.Value.OperationSymbol.Length > 1).Any();
            //bool b3 = TrinaryOps.Where(p => p.Value.OperationSymbol.Contains(c) && p.Value.OperationSymbol.Length > 1).Any();

            return CorrectSyntax.Where(s => s.Contains(c) && s.Length > 1).Any();
        }

        private void InitializeOperator(IOperation operation)
        {
            if (operation == null)
            {
                Runtime.ConsoleView.FatalError("In InitializeOperator(IOperation) the argument IOperation was null.");
                return;
            }

            CorrectSyntax.Add(operation.OperationSymbol);

            switch (operation.OperandCount)
            {
                case 1:
                    UnaryOps.Add(operation.OperationSymbol, operation);
                    break;
                case 2:
                    BinaryOps.Add(operation.OperationSymbol, operation);
                    break;
            }

        }

    }
}
