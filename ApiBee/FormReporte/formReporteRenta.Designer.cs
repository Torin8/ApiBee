namespace ApiBee.FormReporte
{
    partial class formReporteRenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formReporteRenta));
            rvRenta = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // 
            // rvRenta
            // 
            rvRenta.Dock = DockStyle.Fill;
            rvRenta.Location = new Point(0, 0);
            rvRenta.Name = "ReportViewer";
            rvRenta.ServerReport.BearerToken = null;
            rvRenta.Size = new Size(800, 450);
            rvRenta.TabIndex = 0;
            // 
            // formReporteRenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rvRenta);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "formReporteRenta";
            Text = "ApiBee - Reporte de rentas";
            Load += formReporteRenta_Load;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rvRenta;
    }
}