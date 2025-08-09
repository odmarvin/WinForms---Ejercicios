namespace WinFormsApp1
{
    public partial class TestApp : Form
    {
        public TestApp()
        {
            InitializeComponent();
        }

        private void welcomebutton_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string email = txtemail.Text;
            string edad = txtedad.Text;

            bool correoValido = email.Contains("@");
            bool edadValida = int.TryParse(edad, out int numero);

            if (correoValido && edadValida)
            {
                MessageBox.Show($"Hola {txtNombre.Text}: Bienvenido al sistema");

            } if(!correoValido) {
                MessageBox.Show($"Correo invalido");
            }
            if (!edadValida)
            {
                MessageBox.Show($"Edad invalida");
            }

        }
    }
}
