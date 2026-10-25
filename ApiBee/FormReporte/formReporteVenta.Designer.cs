namespace ApiBee.FormReporte
{
    partial class formReporteVenta
    {
        // Required designer variable.
        private System.ComponentModel.IContainer components = null;
        // Clean up any resources being used.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        // Required method for Designer support - do not modify
        // the contents of this method with the code editor.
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