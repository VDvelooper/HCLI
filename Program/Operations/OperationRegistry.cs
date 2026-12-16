using HCLI.Program.Operations.Types;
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

            InitializeExpression(new Expr_Incrementation(typeof(double)));
            InitializeExpression(new Expr_Decrementation(typeof(double)));
            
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

        private void InitializeExpression(IExpression expression)
        {
            if (expression == null)
            {
                Runtime.ConsoleView.FatalError("In InitializeExpression(IExpression) the argument IExpression was null.");
                return;
            }

            if (expression.RequiredInputDataCount < 0)
            {
                Runtime.ConsoleView.FatalError("In InitializeExpression(IExpression) the given IExpression argument's RequiredInputDataCount property's value was under 0.");
                return;
            }

            CorrectSyntax.Add(expression.Syntax);

            switch (expression.RequiredInputDataCount)
            {
                case 1:
                    UnaryOps.Add(expression.Syntax, expression);
                    break;
                case 2:
                    BinaryOps.Add(expression.Syntax, expression);
                    break;
            }

        }

    }
}
