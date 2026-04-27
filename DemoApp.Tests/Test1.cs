using Microsoft.VisualStudio.TestTools.UnitTesting;
using DemoApp;

namespace DemoApp.Tests
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void Multiply_Test()
        {
            Calculator calc = new Calculator();
            int result = calc.Multiply(2, 6);

            Assert.AreEqual(12, result);
        }
    }
}