
namespace Ejercicio2
{
    partial class Termometro
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtTemperatura = new TextBox();
            cmbConversion = new ComboBox();
            btnConvertir = new Button();
            lblResultado = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtTemperatura
            // 
            txtTemperatura.Location = new Point(52, 49);
            txtTemperatura.Name = "txtTemperatura";
            txtTemperatura.PlaceholderText = "Ingrese Temperatura";
            txtTemperatura.Size = new Size(161, 23);
            txtTemperatura.TabIndex = 0;
            // 
            // cmbConversion
            // 
            cmbConversion.FormattingEnabled = true;
            cmbConversion.Items.AddRange(new object[] { "Celsius a Fahrenheit", "Fahrengeit a Celsius" });
            cmbConversion.Location = new Point(52, 78);
            cmbConversion.Name = "cmbConversion";
            cmbConversion.Size = new Size(161, 23);
            cmbConversion.TabIndex = 1;
            cmbConversion.Text = "Medida de Conversion";
            // 
            // btnConvertir
            // 
            btnConvertir.Location = new Point(233, 45);
            btnConvertir.Name = "btnConvertir";
            btnConvertir.Size = new Size(77, 56);
            btnConvertir.TabIndex = 2;
            btnConvertir.Text = "Convertir";
            btnConvertir.UseVisualStyleBackColor = true;
            btnConvertir.Click += btnConvertir_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 14F);
            lblResultado.ForeColor = Color.Firebrick;
            lblResultado.Location = new Point(52, 21);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 25);
            lblResultado.TabIndex = 3;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Termometro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 156);
            Controls.Add(lblResultado);
            Controls.Add(btnConvertir);
            Controls.Add(cmbConversion);
            Controls.Add(txtTemperatura);
            KeyPreview = true;
            Name = "Termometro";
            Tag = "";
            Text = "Conversor Celsius ↔ Fahrenheit";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!double.TryParse(txtTemperatura.Text, out double temp))
            {
                errorProvider1.SetError(txtTemperatura, "Ingrese un número válido");
                return;
            }

            if (cmbConversion.SelectedItem == null)
            {
                errorProvider1.SetError(cmbConversion, "Seleccione un tipo de conversión");
                return;
            }

            double resultado;
            if (cmbConversion.SelectedIndex == 0)
            {
                resultado = (temp * 9 / 5) + 32;
                lblResultado.Text = $"{temp}°C = {resultado:F2}°F";
            }
            else 
            {
                resultado = (temp - 32) * 5 / 9;
                lblResultado.Text = $"{temp}°F = {resultado:F2}°C";
            }
        }

        #endregion

        private TextBox txtTemperatura;
        private ComboBox cmbConversion;
        private Button btnConvertir;
        private Label lblResultado;
        private ErrorProvider errorProvider1;
    }
}
