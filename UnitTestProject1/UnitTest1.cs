using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using tk12;
namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        [TestClass]
        public class CalculatorUiTests
        {
            /// <summary>
            /// Проверка базовой операции сложения двух целых чисел.
            /// </summary>
            [TestMethod]
            public void Test_Addition_Simple()
            {
                MainWindow window = new MainWindow();
                double result = window.Calculate(10, 5, "+");
                Assert.AreEqual(15, result, "Сложение 10 + 5 должно быть равно 15.");
            }

            /// <summary>
            /// Проверка операции вычитания, приводящей к отрицательному результату.
            /// </summary>
            [TestMethod]
            public void Test_Subtraction_NegativeResult()
            {
                MainWindow window = new MainWindow();
                double result = window.Calculate(5, 12, "-");
                Assert.AreEqual(-7, result, "Вычитание 5 - 12 должно быть равно -7.");
            }

            /// <summary>
            /// Проверка деления на ноль. Ожидается генерация исключения DivideByZeroException.
            /// </summary>
            [TestMethod]
            [ExpectedException(typeof(DivideByZeroException))]
            public void Test_DivisionByZero_Exception()
            {
                MainWindow window = new MainWindow();
                // Метод должен выбросить исключение, так как второй операнд равен 0
                window.Calculate(10, 0, "/");
            }

            /// <summary>
            /// Проверка умножения на ноль. Результат должен быть равен 0.
            /// </summary>
            [TestMethod]
            public void Test_Multiplication_ByZero()
            {
                MainWindow window = new MainWindow();
                double result = window.Calculate(55.5, 0, "*");
                Assert.AreEqual(0, result, "Умножение любого числа на 0 должно давать 0.");
            }

            /// <summary>
            /// Проверка работы с вещественными числами (дробная часть).
            /// </summary>
            [TestMethod]
            public void Test_Addition_FloatingPoint()
            {
                MainWindow window = new MainWindow();
                double result = window.Calculate(1.2, 2.3, "+");
                // Используем Delta (0.0001) для сравнения double из-за особенностей точности
                Assert.AreEqual(3.5, result, 0.0001, "Сложение 1.2 + 2.3 должно быть равно 3.5.");
            }

            /// <summary>
            /// Проверка деления, результатом которого является дробное число.
            /// </summary>
            [TestMethod]
            public void Test_Division_FloatingPointResult()
            {
                MainWindow window = new MainWindow();
                double result = window.Calculate(5, 2, "/");
                Assert.AreEqual(2.5, result, "Деление 5 на 2 должно давать 2.5.");
            }

            /// <summary>
            /// Проверка операции умножения двух отрицательных чисел. Результат должен быть положительным.
            /// </summary>
            [TestMethod]
            public void Test_Multiplication_TwoNegatives()
            {
                MainWindow window = new MainWindow();
                double result = window.Calculate(-4, -3, "*");
                Assert.AreEqual(12, result, "Умножение -4 на -3 должно давать 12.");
            }

            /// <summary>
            /// Проверка вычитания отрицательного числа (эквивалентно сложению).
            /// </summary>
            [TestMethod]
            public void Test_Subtraction_NegativeOperand()
            {
                MainWindow window = new MainWindow();
                double result = window.Calculate(10, -5, "-");
                Assert.AreEqual(15, result, "Вычитание 10 - (-5) должно быть равно 15.");
            }

            /// <summary>
            /// Проверка реакции метода на неизвестный символ операции.
            /// Ожидается возврат 0 (согласно логике default в методе Calculate).
            /// </summary>
            [TestMethod]
            public void Test_UnknownOperation_ReturnsZero()
            {
                MainWindow window = new MainWindow();
                double result = window.Calculate(10, 10, "%");
                Assert.AreEqual(0, result, "При неизвестной операции метод должен возвращать 0.");
            }
        }
    }
}