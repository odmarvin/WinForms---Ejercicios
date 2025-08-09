namespace Ejercicio3
{
    public partial class Calculadora : Form
    {
        public Calculadora()
        {
            InitializeComponent();
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNum1.Text, out double num1) && double.TryParse(txtNum2.Text, out double num2))
            {
                lblResultado.Text = (num1 + num2).ToString();
            }
            else
            {
                MessageBox.Show("Ingrese valores numéricos válidos.");
            }
        }

        private void btnRestar_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNum1.Text, out double num1) && double.TryParse(txtNum2.Text, out double num2))
            {
                lblResultado.Text = (num1 - num2).ToString();
            }
            else
            {
                MessageBox.Show("Ingrese valores numéricos válidos.");
            }
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNum1.Text, out double num1) && double.TryParse(txtNum2.Text, out double num2))
            {
                lblResultado.Text = (num1 * num2).ToString();
            }
            else
            {
                MessageBox.Show("Ingrese valores numéricos válidos.");
            }
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNum1.Text, out double num1) && double.TryParse(txtNum2.Text, out double num2))
            {
                if (num2 != 0)
                {
                    lblResultado.Text = (num1 / num2).ToString();
                }
                else
                {
                    MessageBox.Show("No se puede dividir entre cero.");
                }
            }
            else
            {
                MessageBox.Show("Ingrese valores numéricos válidos.");
            }
        }
    }
}
