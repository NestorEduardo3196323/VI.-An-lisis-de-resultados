namespace GestionAnalisis_3196323
{
    partial class FormMenu
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo   = new System.Windows.Forms.Label();
            this.btnAlumno   = new System.Windows.Forms.Button();
            this.btnMateria  = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblTitulo.AutoSize  = true;
            this.lblTitulo.Location  = new System.Drawing.Point(80, 30);
            this.lblTitulo.Text      = "VI. Análisis de Resultados";
            this.lblTitulo.Font      = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);

            this.btnAlumno.Location  = new System.Drawing.Point(60, 80);
            this.btnAlumno.Size      = new System.Drawing.Size(150, 35);
            this.btnAlumno.Text      = "Mantenimiento Alumno";
            this.btnAlumno.Click    += new System.EventHandler(this.btnAlumno_Click);

            this.btnMateria.Location = new System.Drawing.Point(60, 130);
            this.btnMateria.Size     = new System.Drawing.Size(150, 35);
            this.btnMateria.Text     = "Mantenimiento Materia";
            this.btnMateria.Click   += new System.EventHandler(this.btnMateria_Click);

            this.ClientSize      = new System.Drawing.Size(290, 200);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "FormMenu";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Menu Principal";
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitulo, this.btnAlumno, this.btnMateria
            });
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label  lblTitulo;
        private System.Windows.Forms.Button btnAlumno;
        private System.Windows.Forms.Button btnMateria;
    }
}
