namespace ProyectoBD
{
    partial class FormProductos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtId = new TextBox();
            txtProducto = new TextBox();
            txtDescripcion = new TextBox();
            txtCantidad = new TextBox();
            txtPrecio = new TextBox();
            btnAgregar = new Button();
            btnActualizar = new Button();
            btnBorrar = new Button();
            btnLimpiar = new Button();
            dgvProductos = new DataGridView();
            btnVerReporte = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(86, 84);
            label1.Name = "label1";
            label1.Size = new Size(19, 16);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(86, 118);
            label2.Name = "label2";
            label2.Size = new Size(56, 16);
            label2.TabIndex = 1;
            label2.Text = "Producto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(86, 157);
            label3.Name = "label3";
            label3.Size = new Size(70, 16);
            label3.TabIndex = 2;
            label3.Text = "Descripción";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(86, 188);
            label4.Name = "label4";
            label4.Size = new Size(55, 16);
            label4.TabIndex = 3;
            label4.Text = "Cantidad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(86, 220);
            label5.Name = "label5";
            label5.Size = new Size(40, 16);
            label5.TabIndex = 4;
            label5.Text = "Precio";
            // 
            // txtId
            // 
            txtId.Enabled = false;
            txtId.Location = new Point(238, 79);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 5;
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(238, 111);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(347, 23);
            txtProducto.TabIndex = 6;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(238, 150);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(347, 23);
            txtDescripcion.TabIndex = 7;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(238, 186);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(100, 23);
            txtCantidad.TabIndex = 8;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(238, 218);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(100, 23);
            txtPrecio.TabIndex = 9;
            // 
            // btnAgregar
            // 
            btnAgregar.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.Location = new Point(729, 157);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(185, 32);
            btnAgregar.TabIndex = 10;
            btnAgregar.Text = "Agregar Producto";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.Location = new Point(729, 209);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(185, 32);
            btnActualizar.TabIndex = 11;
            btnActualizar.Text = "Actualizar Producto";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBorrar.Location = new Point(729, 259);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(185, 32);
            btnBorrar.TabIndex = 12;
            btnBorrar.Text = "Eliminar Producto";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(831, 336);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(93, 73);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar Formulario";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(107, 336);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(695, 150);
            dgvProductos.TabIndex = 14;
            dgvProductos.CellClick += dgvProductos_CellClick;
            // 
            // btnVerReporte
            // 
            btnVerReporte.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerReporte.Location = new Point(831, 413);
            btnVerReporte.Name = "btnVerReporte";
            btnVerReporte.Size = new Size(93, 73);
            btnVerReporte.TabIndex = 15;
            btnVerReporte.Text = "Ver reporte de Productos";
            btnVerReporte.UseVisualStyleBackColor = true;
            btnVerReporte.Click += btnVerReporte_Click;
            // 
            // FormProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(955, 514);
            Controls.Add(btnVerReporte);
            Controls.Add(dgvProductos);
            Controls.Add(btnLimpiar);
            Controls.Add(btnBorrar);
            Controls.Add(btnActualizar);
            Controls.Add(btnAgregar);
            Controls.Add(txtPrecio);
            Controls.Add(txtCantidad);
            Controls.Add(txtDescripcion);
            Controls.Add(txtProducto);
            Controls.Add(txtId);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormProductos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Módulo de Productos";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtId;
        private TextBox txtProducto;
        private TextBox txtDescripcion;
        private TextBox txtCantidad;
        private TextBox txtPrecio;
        private Button btnAgregar;
        private Button btnActualizar;
        private Button btnBorrar;
        private Button btnLimpiar;
        private DataGridView dgvProductos;
        private Button btnVerReporte;
    }
}