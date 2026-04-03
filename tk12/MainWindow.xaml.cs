using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace tk12
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            TextBoxResult.Text = string.Empty;

            try
            {
                if (!double.TryParse(TextBoxOperand1.Text, out double operand1) ||
                !double.TryParse(TextBoxOperand2.Text, out double operand2))
                {
                    MessageBox.Show("Пожалуйста, введите корректные числа.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double result = 0;
                if (RadioAdd.IsChecked == true)
                {
                    result = operand1 + operand2;
                }
                else if (RadioSub.IsChecked == true)
                {
                    result = operand1 - operand2;
                }
                else if (RadioMult.IsChecked == true)
                {
                    result = operand1 * operand2;
                }
                else if (RadioDiv.IsChecked == true)
                {
                    if (operand2 == 0)
                    {
                        throw new DivideByZeroException("Деление на ноль недопустимо!");
                    }
                    result = operand1 / operand2;
                }

                TextBoxResult.Text = result.ToString();
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка вычисления", MessageBoxButton.OK, MessageBoxImage.Error);
                TextBoxResult.Text = "Ошибка";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public double Calculate(double op1, double op2, string op)
        {
            switch (op)
            {
                case "+": return op1 + op2;
                case "-": return op1 - op2;
                case "*": return op1 * op2;
                case "/":
                    if (op2 == 0) throw new DivideByZeroException();
                    return op1 / op2;
                default: return 0;
            }
        }

    }
}
