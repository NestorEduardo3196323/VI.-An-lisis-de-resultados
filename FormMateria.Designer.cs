namespace GestionAnalisis_3196323
{
    partial class FormMateria
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCodigo        = new System.Windows.Forms.Label();
            this.lblNombreMateria = new System.Windows.Forms.Label();
            this.lblUV            = new System.Windows.Forms.Label();
            this.lblPrerequisitos = new System.Windows.Forms.Label();
            this.txtCodigo        = new System.Windows.Forms.TextBox();
            this.txtNombreMateria = new System.Windows.Forms.TextBox();
            this.txtUV            = new System.Windows.Forms.TextBox();
            this.txtPrerequisitos = new System.Windows.Forms.TextBox();
            this.btnBuscar        = new System.Windows.Forms.Button();
            this.btnInsertar      = new System.Windows.Forms.Button();
            this.btnModificar     = new System.Windows.Forms.Button();
            this.btnEliminar      = new System.Windows.Forms.Button();
            this.btnVolver        = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblCodigo.AutoSize        = true; this.lblCodigo.Location        = new System.Drawing.Point(20,  18); this.lblCodigo.Text        = "CodigoMateria:";
            this.lblNombreMateria.AutoSize  = true; this.lblNombreMateria.Location  = new System.Drawing.Point(20,  48); this.lblNombreMateria.Text  = "Nombre Materia:";
            this.lblUV.AutoSize             = true; this.lblUV.Location             = new System.Drawing.Point(20,  78); this.lblUV.Text             = "UV:";
            this.lblPrerequisitos.AutoSize  = true; this.lblPrerequisitos.Location  = new System.Drawing.Point(20, 108); this.lblPrerequisitos.Text  = "Prerequisitos:";

            this.txtCodigo.Location        = new System.Drawing.Point(155,  15); this.txtCodigo.Size        = new System.Drawing.Size(100, 22); this.txtCodigo.Name        = "txtCodigo";
            this.txtNombreMateria.Location  = new System.Drawing.Point(155,  45); this.txtNombreMateria.Size  = new System.Drawing.Size(180, 22); this.txtNombreMateria.Name  = "txtNombreMateria";
            this.txtUV.Location             = new System.Drawing.Point(155,  75); this.txtUV.Size             = new System.Drawing.Size( 60, 22); this.txtUV.Name             = "txtUV";
            this.txtPrerequisitos.Location  = new System.Drawing.Point(155, 105); this.txtPrerequisitos.Size  = new System.Drawing.Size(200, 22); this.txtPrerequisitos.Name  = "txtPrerequisitos";

            this.btnBuscar.Location    = new System.Drawing.Point(270,  13); this.btnBuscar.Size    = new System.Drawing.Size(75, 26); this.btnBuscar.Text    = "Buscar";    this.btnBuscar.Name    = "btnBuscar";    this.btnBuscar.Click    += new System.EventHandler(this.btnBuscar_Click);
            this.btnInsertar.Location  = new System.Drawing.Point( 20, 150); this.btnInsertar.Size  = new System.Drawing.Size(80, 26); this.btnInsertar.Text  = "Insertar";  this.btnInsertar.Name  = "btnInsertar";  this.btnInsertar.Click  += new System.EventHandler(this.btnInsertar_Click);
            this.btnModificar.Location = new System.Drawing.Point(110, 150); this.btnModificar.Size = new System.Drawing.Size(80, 26); this.btnModificar.Text = "Modificar"; this.btnModificar.Name = "btnModificar"; this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            this.btnEliminar.Location  = new System.Drawing.Point(200, 150); this.btnEliminar.Size  = new System.Drawing.Size(80, 26); this.btnEliminar.Text  = "Eliminar";  this.btnEliminar.Name  = "btnEliminar";  this.btnEliminar.Click  += new System.EventHandler(this.btnEliminar_Click);
            this.btnVolver.Location    = new System.Drawing.Point(290, 150); this.btnVolver.Size    = new System.Drawing.Size(75, 26); this.btnVolver.Text    = "Volver";    this.btnVolver.Name    = "btnVolver";    this.btnVolver.Click    += new System.EventHandler(this.btnVolver_Click);

            this.ClientSize      = new System.Drawing.Size(400, 200);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "FormMateria";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Mantenimiento - Materia";
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblCodigo, this.lblNombreMateria, this.lblUV, this.lblPrerequisitos,
                this.txtCodigo, this.txtNombreMateria, this.txtUV, this.txtPrerequisitos,
                this.btnBuscar, this.btnInsertar, this.btnModificar, this.btnEliminar, this.btnVolver
            });
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label   lblCodigo, lblNombreMateria, lblUV, lblPrerequisitos;
        private System.Windows.Forms.TextBox txtCodigo, txtNombreMateria, txtUV, txtPrerequisitos;
        private System.Windows.Forms.Button  btnBuscar, btnInsertar, btnModificar, btnEliminar, btnVolver;
    }
}
