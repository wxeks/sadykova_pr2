using Microsoft.VisualStudio.TestTools.UnitTesting;
using sadykova_pr2.Library;

namespace sadykova_pr2.Tests
{
    [TestClass]
    public class CalculatorTests
    {
        private Calculator calc;

        [TestInitialize] public void Setup() => calc = new Calculator();

        [TestMethod] public void Add() => Test("2+3", "5");
        [TestMethod] public void Sub() => Test("10-4", "6");
        [TestMethod] public void Mul() => Test("6*7", "42");
        [TestMethod] public void Div() => Test("15/3", "5");
        [TestMethod] public void Pow() => Test("2^3", "8");
        [TestMethod] public void DivByZero() => Test("5/0", "∞");
        [TestMethod] public void NegativeDivByZero() => Test("-5/0", "-∞");
        [TestMethod] public void ZeroDivZero() => Test("0/0", "NaN");
        [TestMethod] public void Decimal() => Test("1.5+2.3", "3.8");
        [TestMethod] public void UnaryMinus() => Test("-5+2^3", "3");
        [TestMethod] public void DecimalMul() => Test("5.4*2", "10.8");
        [TestMethod] public void Parentheses() => Test("(2+3)*4", "20");
        [TestMethod] public void NestedParentheses() => Test("(2+3)*(4+5)", "45");
        [TestMethod] public void Complex() => Test("2+3*4^2", "50");
        [TestMethod] public void ComplexWithParentheses() => Test("(2+3)^2-5*2", "15");
        [TestMethod]
        public void Clear()
        {
            calc.AddText("123");
            calc.Clear();
            Assert.AreEqual("", calc.Expression);
            Assert.AreEqual("0", calc.Compute());
        }
        [TestMethod] public void Empty() => Assert.AreEqual("0", calc.Compute());
        [TestMethod] public void Invalid() => Test("2++3", "Error");

        private void Test(string expr, string expected)
        {
            calc.AddText(expr);
            Assert.AreEqual(expected, calc.Compute());
            calc.Clear();
        }
    }
}