namespace CalculadoraAvanzada
{
    public partial class MainPage : ContentPage
    {
        private string currentInput = "";
        private string operatorSymbol = "";
        private double firstOperand;
        private double secondOperand;
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnNumberoClicked(object? sender, EventArgs e)
        {
            if (sender is Button button)
            {
                currentInput += button.Text;
                txtDisplay.Text = currentInput;
            }
        }

        private void OnRetrocesoClicked(object? sender, EventArgs e)
        {
            if (currentInput.Length > 0)
            {
                currentInput = currentInput.Remove(currentInput.Length - 1);
                txtDisplay.Text = currentInput;
            }
        }
        private void OnCEClicked(object? sender, EventArgs e)
        {
          
            currentInput = "";
            txtDisplay.Text = "";

        }
        private void OnLimpiarClicked(object? sender, EventArgs e)
        {
           
            currentInput = "";
            txtDisplay.Text = "";
            operatorSymbol = "";
            firstOperand = 0;
            secondOperand = 0;
        }
        private void OnMasMenosClicked(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDisplay.Text))
            {
                double q;
                if(double.TryParse(txtDisplay.Text, out q))
                {
                    q = -q;
                    txtDisplay.Text = q.ToString();
                    currentInput= txtDisplay.Text;
                }
            }
        }
        private void OnOperadorClicked(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDisplay.Text))
            {
                firstOperand = double.Parse(currentInput);
                if (sender is Button button)
                {
                    operatorSymbol = button.Text;
                    currentInput = "";
                    txtDisplay.Text = operatorSymbol;
                }
            }
        }
        private void OnDecimalClicked(object? sender, EventArgs e)
        {
            if (sender is Button button)
            {
                if (!currentInput.Contains("."))
                {
                    currentInput += ".";
                    txtDisplay.Text = currentInput;
                }
            }


        }
        private void OnIGUALClicked(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentInput))
            {
                secondOperand = double.Parse(currentInput);
                double result = 0;


                switch (operatorSymbol)
                {
                    case "+":
                        result = firstOperand + secondOperand;
                        break;
                    case "-":
                        result = firstOperand - secondOperand;
                        break;
                    case "*":
                        result = firstOperand * secondOperand;
                        break;
                    case "/":
                        if (secondOperand != 0)
                        {
                            result = firstOperand / secondOperand;
                        }
                        else
                        {
                            txtDisplay.Text = "Error: División por cero";
                            return;
                        }
                        break;
                   
                }
                txtDisplay.Text=result.ToString();
                currentInput = result.ToString();
            }
        }
    }
}