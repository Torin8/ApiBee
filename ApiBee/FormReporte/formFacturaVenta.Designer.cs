namespace ApiBee.FormReporte
{
    partial class formFacturaVenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formFacturaVenta));
            rvFacturaVenta = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // 
            // rvFacturaVenta
            // 
            rvFacturaVenta.Dock = DockStyle.Fill;
            rvFacturaVenta.Location = new Point(0, 0);
            rvFacturaVenta.Name = "ReportViewer";
            rvFacturaVenta.ServerReport.BearerToken = null;
            rvFacturaVenta.Size = new Size(800, 450);
            rvFacturaVenta.TabIndex = 0;
            // 
            // formFacturaVenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rvFacturaVenta);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "formFacturaVenta";
            Text = "Apibee - Factura de venta";
            Load += formFacturaVenta_Load;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rvFacturaVenta;
    }
}