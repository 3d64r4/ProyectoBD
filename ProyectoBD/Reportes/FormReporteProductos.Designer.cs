namespace ProyectoBD.Reportes
{
    partial class FormReporteProductos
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
            btnReporte = new Button();
            label1 = new Label();
            panelFiltros = new Panel();
            label2 = new Label();
            label3 = new Label();
            txtCantidadMin = new TextBox();
            txtCantidadMax = new TextBox();
            panelFiltros.SuspendLayout();
            SuspendLayout();
            // 
            // btnReporte
            // 
            btnReporte.Font = new Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReporte.Location = new Point(605, 28);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(183, 58);
            btnReporte.TabIndex = 0;
            btnReporte.Text = "Generar Reporte";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(185, 9);
            label1.Name = "label1";
            label1.Size = new Size(360, 30);
            label1.TabIndex = 1;
            label1.Text = "Generar Reporte de Productos";
            // 
            // panelFiltros
            // 
            panelFiltros.Controls.Add(txtCantidadMax);
            panelFiltros.Controls.Add(txtCantidadMin);
            panelFiltros.Controls.Add(label3);
            panelFiltros.Controls.Add(label2);
            panelFiltros.Controls.Add(label1);
            panelFiltros.Controls.Add(btnReporte);
            panelFiltros.Dock = DockStyle.Top;
            panelFiltros.Location = new Point(0, 0);
            panelFiltros.MaximumSize = new Size(0, 120);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Size = new Size(800, 100);
            panelFiltros.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 61);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 2;
            label2.Text = "Cantidad Minima";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(346, 61);
            label3.Name = "label3";
            label3.Size = new Size(101, 15);
            label3.TabIndex = 3;
            label3.Text = "Cantidad Maxima";
            // 
            // txtCantidadMin
            // 
            txtCantidadMin.Location = new Point(208, 59);
            txtCantidadMin.Name = "txtCantidadMin";
            txtCantidadMin.Size = new Size(100, 23);
            txtCantidadMin.TabIndex = 4;
            // 
            // txtCantidadMax
            // 
            txtCantidadMax.Location = new Point(470, 59);
            txtCantidadMax.Name = "txtCantidadMax";
            txtCantidadMax.Size = new Size(100, 23);
            txtCantidadMax.TabIndex = 5;
            // 
            // FormReporteProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(800, 450);
            Controls.Add(panelFiltros);
            Name = "FormReporteProductos";
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reporte de Productos";
            Load += FormReporteProductos_Load;
            panelFiltros.ResumeLayout(false);
            panelFiltros.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnReporte;
        private Label label1;
        private Panel panelFiltros;
        private TextBox txtCantidadMin;
        private Label label3;
        private Label label2;
        private TextBox txtCantidadMax;
    }
}