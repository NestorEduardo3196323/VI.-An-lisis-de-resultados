using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GestionAnalisis_3196323
{
    public partial class FormAlumno : Form
    {
        private SqlConnection conn1;
        private SqlDataAdapter da1;
        private SqlDataReader dr1;
        private string sCn1;

        public FormAlumno()
        {
            InitializeComponent();

            conexion cn1 = new conexion();
            cn1.conec();
            sCn1  = cn1.cadena;
            conn1 = new SqlConnection(sCn1);
            conn1.Open();

            txtPrimerNombre.Visible    = false;
            txtSegundoNombre.Visible   = false;
            txtPrimerApellido.Visible  = false;
            txtSegundoApellido.Visible = false;
            txtEdad.Visible            = false;
            txtDireccion.Visible       = false;
            btnModificar.Visible       = false;
            btnEliminar.Visible        = false;
        }

        private void AbrirConexion()
        {
            if (conn1.State != ConnectionState.Open)
                conn1.Open();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            txtPrimerNombre.Visible    = true;
            txtSegundoNombre.Visible   = true;
            txtPrimerApellido.Visible  = true;
            txtSegundoApellido.Visible = true;
            txtEdad.Visible            = true;
            txtDireccion.Visible       = true;
            btnModificar.Visible       = true;
            btnEliminar.Visible        = true;

            AbrirConexion();
            string sql = "SELECT * FROM Alumno WHERE CodigoAlumno=@cod";
            da1 = new SqlDataAdapter(sql, conn1);
            da1.SelectCommand.Parameters.AddWithValue("@cod", txtCodigo.Text.Trim());
            dr1 = da1.SelectCommand.ExecuteReader();

            while (dr1.Read())
            {
                txtPrimerNombre.Text    = dr1["PrimerNombre"].ToString().Trim();
                txtSegundoNombre.Text   = dr1["SegundoNombre"].ToString().Trim();
                txtPrimerApellido.Text  = dr1["PrimerApellido"].ToString().Trim();
                txtSegundoApellido.Text = dr1["SegundoApellido"].ToString().Trim();
                txtEdad.Text            = dr1["Edad"].ToString().Trim();
                txtDireccion.Text       = dr1["Direccion"].ToString().Trim();
            }

            if (dr1 != null) { dr1.Close(); MessageBox.Show("Datos Encontrados"); }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                AbrirConexion();
                string sql = "INSERT INTO Alumno(CodigoAlumno,PrimerNombre,SegundoNombre,PrimerApellido,SegundoApellido,Edad,Direccion) " +
                             "VALUES(@cod,@pnom,@snom,@pape,@sape,@edad,@dir)";
                SqlCommand cmd = new SqlCommand(sql, conn1);
                cmd.Parameters.AddWithValue("@cod",  txtCodigo.Text.Trim());
                cmd.Parameters.AddWithValue("@pnom", txtPrimerNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@snom", txtSegundoNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@pape", txtPrimerApellido.Text.Trim());
                cmd.Parameters.AddWithValue("@sape", txtSegundoApellido.Text.Trim());
                cmd.Parameters.AddWithValue("@edad", int.Parse(txtEdad.Text));
                cmd.Parameters.AddWithValue("@dir",  txtDireccion.Text.Trim());
                cmd.ExecuteNonQuery();
                MessageBox.Show("Registro agregado");
                Reset();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                AbrirConexion();
                string sql = "UPDATE Alumno SET " +
                             "PrimerNombre=@pnom, " +
                             "SegundoNombre=@snom, " +
                             "PrimerApellido=@pape, " +
                             "SegundoApellido=@sape, " +
                             "Edad=@edad, " +
                             "Direccion=@dir " +
                             "WHERE CodigoAlumno=@cod";
                SqlCommand cmd = new SqlCommand(sql, conn1);
                cmd.Parameters.AddWithValue("@pnom", txtPrimerNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@snom", txtSegundoNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@pape", txtPrimerApellido.Text.Trim());
                cmd.Parameters.AddWithValue("@sape", txtSegundoApellido.Text.Trim());
                cmd.Parameters.AddWithValue("@edad", int.Parse(txtEdad.Text));
                cmd.Parameters.AddWithValue("@dir",  txtDireccion.Text.Trim());
                cmd.Parameters.AddWithValue("@cod",  txtCodigo.Text.Trim());
                cmd.ExecuteNonQuery();
                MessageBox.Show("REGISTRO ACTUALIZADO");
                Reset();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show(
                "¿Eliminar alumno con codigo: " + txtCodigo.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo);

            if (res == DialogResult.Yes)
            {
                try
                {
                    AbrirConexion();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Alumno WHERE CodigoAlumno=@cod", conn1);
                    cmd.Parameters.AddWithValue("@cod", txtCodigo.Text.Trim());
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("REGISTRO ELIMINADO");
                    Reset();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            FormMenu menu = new FormMenu();
            menu.Show();
            this.Hide();
        }

        private void Reset()
        {
            txtCodigo.Text          = "";
            txtPrimerNombre.Text    = "";
            txtSegundoNombre.Text   = "";
            txtPrimerApellido.Text  = "";
            txtSegundoApellido.Text = "";
            txtEdad.Text            = "";
            txtDireccion.Text       = "";

            txtPrimerNombre.Visible    = false;
            txtSegundoNombre.Visible   = false;
            txtPrimerApellido.Visible  = false;
            txtSegundoApellido.Visible = false;
            txtEdad.Visible            = false;
            txtDireccion.Visible       = false;
            btnModificar.Visible       = false;
            btnEliminar.Visible        = false;
        }
    }
}
