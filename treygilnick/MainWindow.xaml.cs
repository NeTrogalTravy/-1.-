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

namespace treygilnick
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int a = 0, b = 0, c = 0;

            try
            {
 
                if (string.IsNullOrWhiteSpace(firstBox.Text) ||
                    string.IsNullOrWhiteSpace(secondBox.Text) ||
                    string.IsNullOrWhiteSpace(thirdBox.Text))
                {
                    MessageBox.Show("Пустое поле");
                    return;
                }


                a = int.Parse(firstBox.Text);
                b = int.Parse(secondBox.Text);
                c = int.Parse(thirdBox.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Введено не целое число или символ");
                return;
            }
            catch (OverflowException)
            {
                MessageBox.Show("Введено слишком большое или малое значение");
                return;
            }

            if (a <= 0 || b <= 0 || c <= 0)
            {
                MessageBox.Show("Отрицательное или нулевое значение");
                return;
            }

            if ((a + b) > c && (a + c) > b && (b + c) > a)
            {

                if (a == b && b == c)
                {
                    resultText.Text = "Треугольник равносторонний";
                }
                else if (a == b || a == c || b == c)
                {
                    resultText.Text = "Треугольник равнобедренный";
                }
                else
                {

                    if (a * a + b * b == c * c ||
                        a * a + c * c == b * b ||
                        b * b + c * c == a * a)
                    {
                        resultText.Text = "Разносторонний прямоугольный треугольник";
                    }
                    else
                    {
                        resultText.Text = "Разносторонний треугольник";
                    }
                }
            }
            else
            {
                resultText.Text = "Треугольника с такими сторонами не существует";
            }
        }
    }
}