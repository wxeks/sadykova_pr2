using System.Windows;
using System.Windows.Controls;
using sadykova_pr2.Library;

namespace sadykova_pr2
{
    public partial class MainWindow : Window
    {
        private Calculator _calculator;
        private bool _clearOnNextDigit = false;

        public MainWindow()
        {
            InitializeComponent();
            _calculator = new Calculator();
            UpdateDisplay();
        }

        private void UpdateDisplay() => ExpressionTextBlock.Text = _calculator.Expression;

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            string content = button.Content.ToString();

            if (_clearOnNextDigit && (content.Length == 1 && (char.IsDigit(content[0]) || content == ".")))
            {
                _calculator.Clear();
                _clearOnNextDigit = false;
            }

            _calculator.AddText(content);
            UpdateDisplay();
            ResultTextBlock.Text = "";
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            _calculator.Clear();
            ResultTextBlock.Text = "0";
            _clearOnNextDigit = false;
            UpdateDisplay();
        }

        private void Equals_Click(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text = _calculator.Compute();
            _clearOnNextDigit = true;
        }
    }
}