namespace ApiBee.FormReporte
{
    partial class formReporteRetiro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formReporteRetiro));
            rvRetiro = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // 
            // rvRetiro
            // 
            rvRetiro.Dock = DockStyle.Fill;
            rvRetiro.Location = new Point(0, 0);
            rvRetiro.Name = "ReportViewer";
            rvRetiro.ServerReport.BearerToken = null;
            rvRetiro.Size = new Size(975, 449);
            rvRetiro.TabIndex = 0;
            // 
            // formReporteRetiro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(975, 449);
            Controls.Add(rvRetiro);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "formReporteRetiro";
            Text = "Apibee - Reporte de retiros";
            Load += formReporteRetiro_Load;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rvRetiro;
    }
}