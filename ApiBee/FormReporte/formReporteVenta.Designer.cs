namespace ApiBee.FormReporte
{
    partial class formReporteVenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formReporteVenta));
            rvVenta = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // 
            // rvVenta
            // 
            rvVenta.Dock = DockStyle.Fill;
            rvVenta.Location = new Point(0, 0);
            rvVenta.Name = "ReportViewer";
            rvVenta.ServerReport.BearerToken = null;
            rvVenta.Size = new Size(800, 450);
            rvVenta.TabIndex = 0;
            // 
            // formReporteVenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rvVenta);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "formReporteVenta";
            Text = "Apibee - Reporte de ventas";
            Load += formReporteVenta_Load;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rvVenta;
    }
}