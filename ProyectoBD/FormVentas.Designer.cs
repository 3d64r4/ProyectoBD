namespace ProyectoBD
{
    partial class FormVentas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblFecha = new Label();
            lblCliente = new Label();
            lblProducto = new Label();
            lblExistencia = new Label();
            lblPrecio = new Label();
            lblCantidad = new Label();
            lblTotal = new Label();
            dtpFecha = new DateTimePicker();
            cboCliente = new ComboBox();
            cboProducto = new ComboBox();
            txtPrecio = new TextBox();
            txtCantidad = new TextBox();
            txtTotal = new TextBox();
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            dgvVentas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(320, 30);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(251, 36);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Módulo de Ventas";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFecha.Location = new Point(55, 100);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(62, 22);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCliente.Location = new Point(55, 135);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(68, 22);
            lblCliente.TabIndex = 2;
            lblCliente.Text = "Cliente";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProducto.Location = new Point(55, 170);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(87, 22);
            lblProducto.TabIndex = 3;
            lblProducto.Text = "Producto";
            // 
            // lblExistencia
            // 
            lblExistencia.AutoSize = true;
            lblExistencia.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExistencia.Location = new Point(505, 172);
            lblExistencia.Name = "lblExistencia";
            lblExistencia.Size = new Size(97, 18);
            lblExistencia.TabIndex = 4;
            lblExistencia.Text = "Existencia: -";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrecio.Location = new Point(55, 205);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(64, 22);
            lblPrecio.TabIndex = 5;
            lblPrecio.Text = "Precio";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCantidad.Location = new Point(55, 240);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(84, 22);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(55, 275);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(51, 22);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Total";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(178, 100);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(150, 23);
            dtpFecha.TabIndex = 8;
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(178, 135);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(314, 23);
            cboCliente.TabIndex = 9;
            // 
            // cboProducto
            // 
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(178, 170);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(314, 23);
            cboProducto.TabIndex = 10;
            cboProducto.SelectedIndexChanged += cboProducto_SelectedIndexChanged;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(178, 205);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.ReadOnly = true;
            txtPrecio.Size = new Size(120, 23);
            txtPrecio.TabIndex = 11;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(178, 240);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(120, 23);
            txtCantidad.TabIndex = 12;
            txtCantidad.TextChanged += txtCantidad_TextChanged;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(178, 275);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(120, 23);
            txtTotal.TabIndex = 13;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(650, 100);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(201, 32);
            btnRegistrar.TabIndex = 14;
            btnRegistrar.Text = "Registrar Venta";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(650, 140);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(201, 32);
            btnLimpiar.TabIndex = 15;
            btnLimpiar.Text = "Limpiar Formulario";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvVentas
            // 
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Location = new Point(55, 320);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.ReadOnly = true;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.Size = new Size(796, 250);
            dgvVentas.TabIndex = 16;
            // 
            // FormVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(dgvVentas);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtTotal);
            Controls.Add(txtCantidad);
            Controls.Add(txtPrecio);
            Controls.Add(cboProducto);
            Controls.Add(cboCliente);
            Controls.Add(dtpFecha);
            Controls.Add(lblTotal);
            Controls.Add(lblCantidad);
            Controls.Add(lblPrecio);
            Controls.Add(lblExistencia);
            Controls.Add(lblProducto);
            Controls.Add(lblCliente);
            Controls.Add(lblFecha);
            Controls.Add(lblTitulo);
            Name = "FormVentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Módulo de Ventas";
            Load += FormVentas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblFecha;
        private Label lblCliente;
        private Label lblProducto;
        private Label lblExistencia;
        private Label lblPrecio;
        private Label lblCantidad;
        private Label lblTotal;
        private DateTimePicker dtpFecha;
        private ComboBox cboCliente;
        private ComboBox cboProducto;
        private TextBox txtPrecio;
        private TextBox txtCantidad;
        private TextBox txtTotal;
        private Button btnRegistrar;
        private Button btnLimpiar;
        private DataGridView dgvVentas;
    }
}