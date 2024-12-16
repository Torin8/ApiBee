namespace ApiBee.FormReporte
{
    partial class formReporteColmena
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formReporteColmena));
            rvColmena = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // 
            // rvColmena
            // 
            rvColmena.Dock = DockStyle.Fill;
            rvColmena.Location = new Point(0, 0);
            rvColmena.Name = "ReportViewer";
            rvColmena.ServerReport.BearerToken = null;
            rvColmena.Size = new Size(800, 450);
            rvColmena.TabIndex = 0;
            // 
            // formReporteColmena
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rvColmena);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "formReporteColmena";
            Text = "Apibee - Reporte de colmenas";
            Load += formReporteColmena_Load;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rvColmena;
    }
}