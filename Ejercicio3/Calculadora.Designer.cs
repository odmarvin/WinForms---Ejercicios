
namespace Ejercicio3
{
    partial class Calculadora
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
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            btnSumar = new Button();
            btnRestar = new Button();
            btnMultiplicar = new Button();
            btnDividir = new Button();
            lblResultado = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(23, 87);
            txtNum1.Name = "txtNum1";
            txtNum1.PlaceholderText = "Numero 1 ";
            txtNum1.Size = new Size(100, 23);
            txtNum1.TabIndex = 0;
            txtNum1.TextChanged += textBox1_TextChanged;
            // 
            // txtNum2
            // 
            txtNum2.Location = new Point(137, 87);
            txtNum2.Name = "txtNum2";
            txtNum2.PlaceholderText = "Numero 2";
            txtNum2.Size = new Size(100, 23);
            txtNum2.TabIndex = 1;
            txtNum2.TextChanged += textNum2_TextChanged;
            // 
            // btnSumar
            // 
            btnSumar.Font = new Font("Segoe UI", 14F);
            btnSumar.Location = new Point(23, 116);
            btnSumar.Name = "btnSumar";
            btnSumar.Size = new Size(51, 48);
            btnSumar.TabIndex = 2;
            btnSumar.Text = "+";
            btnSumar.UseVisualStyleBackColor = true;
            btnSumar.Click += btnSumar_Click;
            // 
            // btnRestar
            // 
            btnRestar.Font = new Font("Segoe UI", 14F);
            btnRestar.Location = new Point(80, 116);
            btnRestar.Name = "btnRestar";
            btnRestar.Size = new Size(51, 48);
            btnRestar.TabIndex = 3;
            btnRestar.Text = "-";
            btnRestar.UseVisualStyleBackColor = true;
            btnRestar.Click += btnRestar_Click;
            // 
            // btnMultiplicar
            // 
            btnMultiplicar.Font = new Font("Segoe UI", 14F);
            btnMultiplicar.Location = new Point(137, 116);
            btnMultiplicar.Name = "btnMultiplicar";
            btnMultiplicar.Size = new Size(51, 48);
            btnMultiplicar.TabIndex = 4;
            btnMultiplicar.Text = "x";
            btnMultiplicar.UseVisualStyleBackColor = true;
            btnMultiplicar.Click += btnMultiplicar_Click;
            // 
            // btnDividir
            // 
            btnDividir.Font = new Font("Segoe UI", 14F);
            btnDividir.Location = new Point(194, 116);
            btnDividir.Name = "btnDividir";
            btnDividir.Size = new Size(51, 48);
            btnDividir.TabIndex = 5;
            btnDividir.Text = "÷ ";
            btnDividir.UseVisualStyleBackColor = true;
            btnDividir.Click += btnDividir_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 14F);
            lblResultado.ForeColor = Color.Firebrick;
            lblResultado.Location = new Point(114, 44);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 25);
            lblResultado.TabIndex = 6;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Calculadora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(274, 200);
            Controls.Add(lblResultado);
            Controls.Add(btnDividir);
            Controls.Add(btnMultiplicar);
            Controls.Add(btnRestar);
            Controls.Add(btnSumar);
            Controls.Add(txtNum2);
            Controls.Add(txtNum1);
            Name = "Calculadora";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void textNum2_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!double.TryParse(txtNum2.Text, out double num2))
            {
                errorProvider1.SetError(txtNum2, "Ingrese un número válido");
                return;
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!double.TryParse(txtNum1.Text, out double num1))
            {
                errorProvider1.SetError(txtNum1, "Ingrese un número válido");
                return;
            }

        }




        #endregion

        private TextBox txtNum1;
        private TextBox txtNum2;
        private Button btnSumar;
        private Button btnRestar;
        private Button btnMultiplicar;
        private Button btnDividir;
        private Label lblResultado;
        private ErrorProvider errorProvider1;
    }
}
