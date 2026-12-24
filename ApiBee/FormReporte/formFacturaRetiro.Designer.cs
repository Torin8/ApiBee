namespace ApiBee.FormReporte
{
    partial class formFacturaRetiro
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
            rvFacturaRetiro = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // 
            // rvFacturaRetiro
            // 
            rvFacturaRetiro.Dock = DockStyle.Fill;
            rvFacturaRetiro.Location = new Point(0, 0);
            rvFacturaRetiro.Name = "ReportViewer";
            rvFacturaRetiro.ServerReport.BearerToken = null;
            rvFacturaRetiro.Size = new Size(800, 450);
            rvFacturaRetiro.TabIndex = 0;
            // 
            // formFacturaRetiro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rvFacturaRetiro);
            Name = "formFacturaRetiro";
            Text = "formFacturaRetiro";
            Load += formFacturaRetiro_Load;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rvFacturaRetiro;
    }
}