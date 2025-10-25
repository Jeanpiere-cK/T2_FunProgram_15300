namespace T2_FunProgram_15300
{
    partial class Form1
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
            Nombre = new Label();
            Categoría = new Label();
            Precio = new Label();
            Cantidad = new Label();
            txtNombre = new TextBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            btnMayor = new Button();
            btnMenor = new Button();
            label1 = new Label();
            btnRegistrar = new Button();
            button1 = new Button();
            textBox4 = new TextBox();
            SuspendLayout();
            // 
            // Nombre
            // 
            Nombre.AutoSize = true;
            Nombre.ForeColor = Color.Navy;
            Nombre.Location = new Point(26, 233);
            Nombre.Name = "Nombre";
            Nombre.Size = new Size(95, 20);
            Nombre.TabIndex = 0;
            Nombre.Text = "Nombre       :";
            Nombre.Click += label1_Click;
            // 
            // Categoría
            // 
            Categoría.AutoSize = true;
            Categoría.ForeColor = Color.Navy;
            Categoría.Location = new Point(26, 272);
            Categoría.Name = "Categoría";
            Categoría.Size = new Size(93, 20);
            Categoría.TabIndex = 1;
            Categoría.Text = "Categoría    :";
            // 
            // Precio
            // 
            Precio.AutoSize = true;
            Precio.ForeColor = Color.Navy;
            Precio.Location = new Point(26, 313);
            Precio.Name = "Precio";
            Precio.Size = new Size(93, 20);
            Precio.TabIndex = 2;
            Precio.Text = "Precio          :";
            // 
            // Cantidad
            // 
            Cantidad.AutoSize = true;
            Cantidad.ForeColor = Color.Navy;
            Cantidad.Location = new Point(26, 354);
            Cantidad.Name = "Cantidad";
            Cantidad.Size = new Size(92, 20);
            Cantidad.TabIndex = 3;
            Cantidad.Text = "Cantidad     :";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(127, 233);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(241, 27);
            txtNombre.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(127, 272);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(241, 27);
            textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(127, 313);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(241, 27);
            textBox2.TabIndex = 6;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(127, 354);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(241, 27);
            textBox3.TabIndex = 7;
            // 
            // btnMayor
            // 
            btnMayor.BackColor = Color.MidnightBlue;
            btnMayor.ForeColor = Color.SkyBlue;
            btnMayor.Location = new Point(12, 471);
            btnMayor.Name = "btnMayor";
            btnMayor.Size = new Size(279, 29);
            btnMayor.TabIndex = 8;
            btnMayor.Text = "De mayor a menor";
            btnMayor.UseVisualStyleBackColor = false;
            btnMayor.Click += button1_Click;
            // 
            // btnMenor
            // 
            btnMenor.BackColor = Color.MidnightBlue;
            btnMenor.ForeColor = Color.SkyBlue;
            btnMenor.Location = new Point(454, 471);
            btnMenor.Name = "btnMenor";
            btnMenor.Size = new Size(279, 29);
            btnMenor.TabIndex = 9;
            btnMenor.Text = "De menor a mayor";
            btnMenor.UseVisualStyleBackColor = false;
            btnMenor.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(344, 475);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 10;
            label1.Text = "ORDEN";
            label1.Click += label1_Click_1;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.MediumPurple;
            btnRegistrar.Location = new Point(492, 233);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(214, 29);
            btnRegistrar.TabIndex = 11;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += button1_Click_1;
            // 
            // button1
            // 
            button1.Location = new Point(555, 391);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 12;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(478, 351);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(241, 27);
            textBox4.TabIndex = 13;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(777, 512);
            Controls.Add(textBox4);
            Controls.Add(button1);
            Controls.Add(btnRegistrar);
            Controls.Add(label1);
            Controls.Add(btnMenor);
            Controls.Add(btnMayor);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(txtNombre);
            Controls.Add(Cantidad);
            Controls.Add(Precio);
            Controls.Add(Categoría);
            Controls.Add(Nombre);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Nombre;
        private Label Categoría;
        private Label Precio;
        private Label Cantidad;
        private TextBox txtNombre;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button btnMayor;
        private Button btnMenor;
        private Label label1;
        private Button btnRegistrar;
        private Button button1;
        private TextBox textBox4;
    }
}
