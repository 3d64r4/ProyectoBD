namespace ProyectoBD
{
    partial class FormPrincipal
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
            label1 = new Label();
            btnClientes = new Button();
            btnProductos = new Button();
            btnReporteVentas = new Button();
            btnVentas = new Button();
            btnSalir = new Button();
            btnReporteProductos = new Button();
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(208, 51);
            label1.Name = "label1";
            label1.Size = new Size(296, 37);
            label1.TabIndex = 0;
            label1.Text = "MENU PRINCIPAL";
            // 
            // btnClientes
            // 
            btnClientes.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClientes.Location = new Point(197, 124);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(390, 50);
            btnClientes.TabIndex = 1;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnProductos
            // 
            btnProductos.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProductos.Location = new Point(197, 180);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(390, 50);
            btnProductos.TabIndex = 2;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = true;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnReporteVentas
            // 
            btnReporteVentas.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReporteVentas.Location = new Point(197, 292);
            btnReporteVentas.Name = "btnReporteVentas";
            btnReporteVentas.Size = new Size(170, 78);
            btnReporteVentas.TabIndex = 3;
            btnReporteVentas.Text = "Reporte de ventas";
            btnReporteVentas.UseVisualStyleBackColor = true;
            btnReporteVentas.Click += btnReporteVentas_Click;
            // 
            // btnVentas
            // 
            btnVentas.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVentas.Location = new Point(197, 236);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(390, 50);
            btnVentas.TabIndex = 4;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = true;
            btnVentas.Click += btnVentas_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(654, 388);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(120, 50);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnReporteProductos
            // 
            btnReporteProductos.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReporteProductos.Location = new Point(417, 292);
            btnReporteProductos.Name = "btnReporteProductos";
            btnReporteProductos.Size = new Size(170, 78);
            btnReporteProductos.TabIndex = 6;
            btnReporteProductos.Text = "Reporte de Productos";
            btnReporteProductos.UseVisualStyleBackColor = true;
            btnReporteProductos.Click += btnReporteProductos_Click;
            // 
            // reportViewer1
            // 
            reportViewer1.Location = new Point(0, 0);
            reportViewer1.Name = "ReportViewer";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(396, 246);
            reportViewer1.TabIndex = 0;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReporteProductos);
            Controls.Add(btnSalir);
            Controls.Add(btnVentas);
            Controls.Add(btnReporteVentas);
            Controls.Add(btnProductos);
            Controls.Add(btnClientes);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SISTEMA DE VENTAS";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnClientes;
        private Button btnProductos;
        private Button btnReporteVentas;
        private Button btnVentas;
        private Button btnSalir;
        private Button btnReporteProductos;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
    }
}