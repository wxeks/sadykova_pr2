using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace sadykova_pr2.Library
{
    public class Calculator
    {
        public string Expression { get; private set; } = "";

        public void AddText(string text) => Expression += text;
        public void Clear() => Expression = "";

        public string Compute()
        {
            if (string.IsNullOrWhiteSpace(Expression)) return "0";
            try
            {
                double result = Evaluate(Expression);
                if (double.IsPositiveInfinity(result)) return "∞";
                if (double.IsNegativeInfinity(result)) return "-∞";
                if (double.IsNaN(result)) return "NaN";
                return result.ToString(CultureInfo.InvariantCulture).Replace(',', '.');
            }
            catch { return "Error"; }
        }

        private double Evaluate(string expr)
        {
            var output = new Queue<string>();
            var ops = new Stack<string>();

            for (int i = 0; i < expr.Length; i++)
            {
                char c = expr[i];
                if (c == ' ') continue;

                if (char.IsDigit(c) || c == '.')
                {
                    string num = "";
                    while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.'))
                        num += expr[i++];
                    i--;
                    output.Enqueue(num);
                }
                else if (c == '(') ops.Push("(");
                else if (c == ')')
                {
                    while (ops.Peek() != "(") output.Enqueue(ops.Pop());
                    ops.Pop();
                }
                else if (c == '^') ops.Push("^");
                else if (c == '+' || c == '-')
                {
                    bool unary = (c == '-' && (i == 0 || expr[i - 1] == '(' || "+-*/^".Contains(expr[i - 1])));
                    if (unary) ops.Push("neg");
                    else
                    {
                        string op = c.ToString();
                        while (ops.Count > 0 && Priority(ops.Peek()) >= Priority(op))
                            output.Enqueue(ops.Pop());
                        ops.Push(op);
                    }
                }
                else if (c == '*' || c == '/')
                {
                    string op = c.ToString();
                    while (ops.Count > 0 && Priority(ops.Peek()) >= Priority(op))
                        output.Enqueue(ops.Pop());
                    ops.Push(op);
                }
                else throw new Exception();
            }

            while (ops.Count > 0) output.Enqueue(ops.Pop());

            return EvalRPN(output);
        }

        private double EvalRPN(Queue<string> rpn)
        {
            var stack = new Stack<double>();
            while (rpn.Count > 0)
            {
                string t = rpn.Dequeue();
                if (double.TryParse(t, NumberStyles.Any, CultureInfo.InvariantCulture, out double n))
                    stack.Push(n);
                else if (t == "neg")
                {
                    double a = stack.Pop();
                    stack.Push(-a);
                }
                else
                {
                    double b = stack.Pop(), a = stack.Pop();
                    switch (t)
                    {
                        case "+": stack.Push(a + b); break;
                        case "-": stack.Push(a - b); break;
                        case "*": stack.Push(a * b); break;
                        case "/":
                            if (b == 0) stack.Push(a == 0 ? double.NaN : (a > 0 ? double.PositiveInfinity : double.NegativeInfinity));
                            else stack.Push(a / b);
                            break;
                        case "^": stack.Push(Math.Pow(a, b)); break;
                    }
                }
            }
            return stack.Pop();
        }

        private int Priority(string op)
        {
            switch (op)
            {
                case "neg": return 4;
                case "^": return 3;
                case "*":
                case "/": return 2;
                case "+":
                case "-": return 1;
                default: return 0;
            }
        }
    }
}