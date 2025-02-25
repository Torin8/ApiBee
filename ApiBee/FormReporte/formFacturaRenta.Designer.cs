namespace ApiBee.FormReporte
{
    partial class formFacturaRenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formFacturaRenta));
            rvFacturaRenta = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // 
            // rvFacturaRenta
            // 
            rvFacturaRenta.Dock = DockStyle.Fill;
            rvFacturaRenta.Location = new Point(0, 0);
            rvFacturaRenta.Name = "ReportViewer";
            rvFacturaRenta.ServerReport.BearerToken = null;
            rvFacturaRenta.Size = new Size(800, 450);
            rvFacturaRenta.TabIndex = 0;
            // 
            // formFacturaRenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rvFacturaRenta);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "formFacturaRenta";
            Text = "ApiBee - Factura de renta";
            Load += formFacturaRenta_Load;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rvFacturaRenta;
    }
}