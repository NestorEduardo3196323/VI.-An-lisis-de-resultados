namespace GestionAnalisis_3196323
{
    partial class FormAlumno
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCodigo          = new System.Windows.Forms.Label();
            this.lblPrimerNombre    = new System.Windows.Forms.Label();
            this.lblSegundoNombre   = new System.Windows.Forms.Label();
            this.lblPrimerApellido  = new System.Windows.Forms.Label();
            this.lblSegundoApellido = new System.Windows.Forms.Label();
            this.lblEdad            = new System.Windows.Forms.Label();
            this.lblDireccion       = new System.Windows.Forms.Label();
            this.txtCodigo          = new System.Windows.Forms.TextBox();
            this.txtPrimerNombre    = new System.Windows.Forms.TextBox();
            this.txtSegundoNombre   = new System.Windows.Forms.TextBox();
            this.txtPrimerApellido  = new System.Windows.Forms.TextBox();
            this.txtSegundoApellido = new System.Windows.Forms.TextBox();
            this.txtEdad            = new System.Windows.Forms.TextBox();
            this.txtDireccion       = new System.Windows.Forms.TextBox();
            this.btnBuscar          = new System.Windows.Forms.Button();
            this.btnInsertar        = new System.Windows.Forms.Button();
            this.btnModificar       = new System.Windows.Forms.Button();
            this.btnEliminar        = new System.Windows.Forms.Button();
            this.btnVolver          = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblCodigo.AutoSize          = true; this.lblCodigo.Location          = new System.Drawing.Point(20,  18); this.lblCodigo.Text          = "CodigoAlumno:";
            this.lblPrimerNombre.AutoSize     = true; this.lblPrimerNombre.Location     = new System.Drawing.Point(20,  48); this.lblPrimerNombre.Text     = "Primer Nombre:";
            this.lblSegundoNombre.AutoSize    = true; this.lblSegundoNombre.Location    = new System.Drawing.Point(20,  78); this.lblSegundoNombre.Text    = "Segundo Nombre:";
            this.lblPrimerApellido.AutoSize   = true; this.lblPrimerApellido.Location   = new System.Drawing.Point(20, 108); this.lblPrimerApellido.Text   = "Primer Apellido:";
            this.lblSegundoApellido.AutoSize  = true; this.lblSegundoApellido.Location  = new System.Drawing.Point(20, 138); this.lblSegundoApellido.Text  = "Segundo Apellido:";
            this.lblEdad.AutoSize             = true; this.lblEdad.Location             = new System.Drawing.Point(20, 168); this.lblEdad.Text             = "Edad:";
            this.lblDireccion.AutoSize        = true; this.lblDireccion.Location        = new System.Drawing.Point(20, 198); this.lblDireccion.Text        = "Direccion:";

            this.txtCodigo.Location          = new System.Drawing.Point(155,  15); this.txtCodigo.Size          = new System.Drawing.Size(120, 22); this.txtCodigo.Name          = "txtCodigo";
            this.txtPrimerNombre.Location     = new System.Drawing.Point(155,  45); this.txtPrimerNombre.Size     = new System.Drawing.Size(180, 22); this.txtPrimerNombre.Name     = "txtPrimerNombre";
            this.txtSegundoNombre.Location    = new System.Drawing.Point(155,  75); this.txtSegundoNombre.Size    = new System.Drawing.Size(180, 22); this.txtSegundoNombre.Name    = "txtSegundoNombre";
            this.txtPrimerApellido.Location   = new System.Drawing.Point(155, 105); this.txtPrimerApellido.Size   = new System.Drawing.Size(180, 22); this.txtPrimerApellido.Name   = "txtPrimerApellido";
            this.txtSegundoApellido.Location  = new System.Drawing.Point(155, 135); this.txtSegundoApellido.Size  = new System.Drawing.Size(180, 22); this.txtSegundoApellido.Name  = "txtSegundoApellido";
            this.txtEdad.Location             = new System.Drawing.Point(155, 165); this.txtEdad.Size             = new System.Drawing.Size( 60, 22); this.txtEdad.Name             = "txtEdad";
            this.txtDireccion.Location        = new System.Drawing.Point(155, 195); this.txtDireccion.Size        = new System.Drawing.Size(200, 22); this.txtDireccion.Name        = "txtDireccion";

            this.btnBuscar.Location    = new System.Drawing.Point(290,  13); this.btnBuscar.Size    = new System.Drawing.Size(75, 26); this.btnBuscar.Text    = "Buscar";    this.btnBuscar.Name    = "btnBuscar";    this.btnBuscar.Click    += new System.EventHandler(this.btnBuscar_Click);
            this.btnInsertar.Location  = new System.Drawing.Point( 20, 240); this.btnInsertar.Size  = new System.Drawing.Size(80, 26); this.btnInsertar.Text  = "Insertar";  this.btnInsertar.Name  = "btnInsertar";  this.btnInsertar.Click  += new System.EventHandler(this.btnInsertar_Click);
            this.btnModificar.Location = new System.Drawing.Point(110, 240); this.btnModificar.Size = new System.Drawing.Size(80, 26); this.btnModificar.Text = "Modificar"; this.btnModificar.Name = "btnModificar"; this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            this.btnEliminar.Location  = new System.Drawing.Point(200, 240); this.btnEliminar.Size  = new System.Drawing.Size(80, 26); this.btnEliminar.Text  = "Eliminar";  this.btnEliminar.Name  = "btnEliminar";  this.btnEliminar.Click  += new System.EventHandler(this.btnEliminar_Click);
            this.btnVolver.Location    = new System.Drawing.Point(290, 240); this.btnVolver.Size    = new System.Drawing.Size(75, 26); this.btnVolver.Text    = "Volver";    this.btnVolver.Name    = "btnVolver";    this.btnVolver.Click    += new System.EventHandler(this.btnVolver_Click);

            this.ClientSize      = new System.Drawing.Size(400, 285);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "FormAlumno";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Mantenimiento - Alumno";
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblCodigo, this.lblPrimerNombre, this.lblSegundoNombre,
                this.lblPrimerApellido, this.lblSegundoApellido, this.lblEdad, this.lblDireccion,
                this.txtCodigo, this.txtPrimerNombre, this.txtSegundoNombre,
                this.txtPrimerApellido, this.txtSegundoApellido, this.txtEdad, this.txtDireccion,
                this.btnBuscar, this.btnInsertar, this.btnModificar, this.btnEliminar, this.btnVolver
            });
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label   lblCodigo, lblPrimerNombre, lblSegundoNombre;
        private System.Windows.Forms.Label   lblPrimerApellido, lblSegundoApellido, lblEdad, lblDireccion;
        private System.Windows.Forms.TextBox txtCodigo, txtPrimerNombre, txtSegundoNombre;
        private System.Windows.Forms.TextBox txtPrimerApellido, txtSegundoApellido, txtEdad, txtDireccion;
        private System.Windows.Forms.Button  btnBuscar, btnInsertar, btnModificar, btnEliminar, btnVolver;
    }
}
