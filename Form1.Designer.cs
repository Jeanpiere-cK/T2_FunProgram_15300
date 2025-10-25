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
            txtCategoría = new TextBox();
            txtPrecio = new TextBox();
            txtCantidad = new TextBox();
            btnMayor = new Button();
            btnMenor = new Button();
            label1 = new Label();
            btnRegistrar = new Button();
            btnBuscar = new Button();
            txtBuscar = new TextBox();
            lstProductos = new ListView();
            btnMostrarTotal = new Button();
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
            // txtCategoría
            // 
            txtCategoría.Location = new Point(127, 272);
            txtCategoría.Name = "txtCategoría";
            txtCategoría.Size = new Size(241, 27);
            txtCategoría.TabIndex = 5;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(127, 313);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(241, 27);
            txtPrecio.TabIndex = 6;
            txtPrecio.TextChanged += textBox2_TextChanged;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(127, 354);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(241, 27);
            txtCantidad.TabIndex = 7;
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
            btnMayor.Click += btnMayor_Click;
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
            btnMenor.Click += btnMenor_Click;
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
            btnRegistrar.Location = new Point(61, 403);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(214, 29);
            btnRegistrar.TabIndex = 11;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click_1;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.MidnightBlue;
            btnBuscar.BackgroundImageLayout = ImageLayout.Zoom;
            btnBuscar.ForeColor = Color.SkyBlue;
            btnBuscar.Location = new Point(546, 272);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 12;
            btnBuscar.Text = "BUSCAR";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click_2;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(471, 233);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(241, 27);
            txtBuscar.TabIndex = 13;
            txtBuscar.TextChanged += textBox4_TextChanged;
            // 
            // lstProductos
            // 
            lstProductos.Location = new Point(13, 34);
            lstProductos.Name = "lstProductos";
            lstProductos.Size = new Size(721, 171);
            lstProductos.TabIndex = 14;
            lstProductos.UseCompatibleStateImageBehavior = false;
            lstProductos.SelectedIndexChanged += lstProductos_SelectedIndexChanged;
            // 
            // btnMostrarTotal
            // 
            btnMostrarTotal.Location = new Point(454, 335);
            btnMostrarTotal.Name = "btnMostrarTotal";
            btnMostrarTotal.Size = new Size(279, 29);
            btnMostrarTotal.TabIndex = 15;
            btnMostrarTotal.Text = "Mostrar Total de Productos";
            btnMostrarTotal.UseVisualStyleBackColor = true;
            btnMostrarTotal.Click += btnMostrarTotal_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(777, 512);
            Controls.Add(btnMostrarTotal);
            Controls.Add(lstProductos);
            Controls.Add(txtBuscar);
            Controls.Add(btnBuscar);
            Controls.Add(btnRegistrar);
            Controls.Add(label1);
            Controls.Add(btnMenor);
            Controls.Add(btnMayor);
            Controls.Add(txtCantidad);
            Controls.Add(txtPrecio);
            Controls.Add(txtCategoría);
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
        private TextBox txtCategoría;
        private TextBox txtPrecio;
        private TextBox txtCantidad;
        private Button btnMayor;
        private Button btnMenor;
        private Label label1;
        private Button btnRegistrar;
        private Button btnBuscar;
        private TextBox txtBuscar;
        private ListView lstProductos;
        private Button btnMostrarTotal;
    }
}
