namespace ProyectoBD.Reportes
{
    partial class FormReporteVentas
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
            panelFiltros = new Panel();
            lblTitulo = new Label();
            lblInicio = new Label();
            dtpInicio = new DateTimePicker();
            lblFin = new Label();
            dtpFin = new DateTimePicker();
            btnGenerar = new Button();
            panelFiltros.SuspendLayout();
            SuspendLayout();
            // 
            // panelFiltros
            // 
            panelFiltros.Controls.Add(lblTitulo);
            panelFiltros.Controls.Add(lblInicio);
            panelFiltros.Controls.Add(dtpInicio);
            panelFiltros.Controls.Add(lblFin);
            panelFiltros.Controls.Add(dtpFin);
            panelFiltros.Controls.Add(btnGenerar);
            panelFiltros.Dock = DockStyle.Top;
            panelFiltros.Location = new Point(0, 0);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Size = new Size(984, 120);
            panelFiltros.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(270, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(420, 36);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Reporte de Ventas por Fechas";
            // 
            // lblInicio
            // 
            lblInicio.AutoSize = true;
            lblInicio.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInicio.Location = new Point(40, 75);
            lblInicio.Name = "lblInicio";
            lblInicio.Size = new Size(122, 22);
            lblInicio.TabIndex = 1;
            lblInicio.Text = "Fecha inicial";
            // 
            // dtpInicio
            // 
            dtpInicio.Format = DateTimePickerFormat.Short;
            dtpInicio.Location = new Point(175, 75);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(130, 23);
            dtpInicio.TabIndex = 2;
            // 
            // lblFin
            // 
            lblFin.AutoSize = true;
            lblFin.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFin.Location = new Point(340, 75);
            lblFin.Name = "lblFin";
            lblFin.Size = new Size(109, 22);
            lblFin.TabIndex = 3;
            lblFin.Text = "Fecha final";
            // 
            // dtpFin
            // 
            dtpFin.Format = DateTimePickerFormat.Short;
            dtpFin.Location = new Point(460, 75);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(130, 23);
            dtpFin.TabIndex = 4;
            // 
            // btnGenerar
            // 
            btnGenerar.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGenerar.Location = new Point(630, 70);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(201, 32);
            btnGenerar.TabIndex = 5;
            btnGenerar.Text = "Generar Reporte";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // FormReporteVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 661);
            Controls.Add(panelFiltros);
            Name = "FormReporteVentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reporte de Ventas";
            WindowState = FormWindowState.Maximized;
            Load += FormReporteVentas_Load;
            panelFiltros.ResumeLayout(false);
            panelFiltros.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFiltros;
        private Label lblTitulo;
        private Label lblInicio;
        private DateTimePicker dtpInicio;
        private Label lblFin;
        private DateTimePicker dtpFin;
        private Button btnGenerar;
    }
}