namespace WinFormsApp1
{
    partial class TestApp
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
            welcomelabel = new Label();
            welcomebutton = new Button();
            label1 = new Label();
            txtNombre = new TextBox();
            edadlabel = new Label();
            txtedad = new TextBox();
            txtemail = new TextBox();
            emaillabel = new Label();
            SuspendLayout();
            // 
            // welcomelabel
            // 
            welcomelabel.AutoSize = true;
            welcomelabel.Enabled = false;
            welcomelabel.Font = new Font("Rockwell Extra Bold", 14F);
            welcomelabel.ForeColor = SystemColors.HotTrack;
            welcomelabel.Location = new Point(112, 9);
            welcomelabel.Name = "welcomelabel";
            welcomelabel.Size = new Size(547, 22);
            welcomelabel.TabIndex = 0;
            welcomelabel.Text = "Bienvenido a mi aplicacion de Programacion ll";
            // 
            // welcomebutton
            // 
            welcomebutton.BackColor = SystemColors.Highlight;
            welcomebutton.Location = new Point(448, 74);
            welcomebutton.Name = "welcomebutton";
            welcomebutton.Size = new Size(100, 88);
            welcomebutton.TabIndex = 1;
            welcomebutton.Text = "Presionar para Saludo";
            welcomebutton.UseVisualStyleBackColor = false;
            welcomebutton.Click += welcomebutton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(112, 84);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 2;
            label1.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(169, 76);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre";
            txtNombre.Size = new Size(248, 23);
            txtNombre.TabIndex = 3;
            // 
            // edadlabel
            // 
            edadlabel.AutoSize = true;
            edadlabel.Location = new Point(112, 111);
            edadlabel.Name = "edadlabel";
            edadlabel.Size = new Size(33, 15);
            edadlabel.TabIndex = 4;
            edadlabel.Text = "Edad";
            // 
            // txtedad
            // 
            txtedad.Location = new Point(169, 105);
            txtedad.Name = "txtedad";
            txtedad.PlaceholderText = "Edad";
            txtedad.Size = new Size(248, 23);
            txtedad.TabIndex = 5;
            // 
            // txtemail
            // 
            txtemail.Location = new Point(169, 134);
            txtemail.Name = "txtemail";
            txtemail.PlaceholderText = "email";
            txtemail.Size = new Size(248, 23);
            txtemail.TabIndex = 7;
            // 
            // emaillabel
            // 
            emaillabel.AutoSize = true;
            emaillabel.Location = new Point(112, 140);
            emaillabel.Name = "emaillabel";
            emaillabel.Size = new Size(36, 15);
            emaillabel.TabIndex = 6;
            emaillabel.Text = "email";
            emaillabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // TestApp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtemail);
            Controls.Add(emaillabel);
            Controls.Add(txtedad);
            Controls.Add(edadlabel);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(welcomebutton);
            Controls.Add(welcomelabel);
            Name = "TestApp";
            Text = "TestApp";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label welcomelabel;
        private Button welcomebutton;
        private Label label1;
        private TextBox txtNombre;
        private Label edadlabel;
        private TextBox txtedad;
        private TextBox txtemail;
        private Label emaillabel;
    }
}
