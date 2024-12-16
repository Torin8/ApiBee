namespace ApiBee.FormReporte
{
    partial class formReporteApiario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formReporteApiario));
            rvApiario = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // 
            // rvApiario
            // 
            rvApiario.Dock = DockStyle.Fill;
            rvApiario.Location = new Point(0, 0);
            rvApiario.Name = "ReportViewer";
            rvApiario.ServerReport.BearerToken = null;
            rvApiario.Size = new Size(800, 450);
            rvApiario.TabIndex = 0;
            // 
            // formReporteApiario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rvApiario);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "formReporteApiario";
            Text = "Apibee - Reporte de apiarios";
            Load += formReporteApiario_Load;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rvApiario;
    }
}