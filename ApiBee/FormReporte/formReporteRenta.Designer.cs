namespace ApiBee.FormReporte
{
    partial class formReporteRenta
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