using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GestionAnalisis_3196323
{
    public partial class FormMateria : Form
    {
        private SqlConnection conn1;
        private SqlDataAdapter da1;
        private SqlDataReader dr1;
        private string sCn1;

        public FormMateria()
        {
            InitializeComponent();

            conexion cn1 = new conexion();
            cn1.conec();
            sCn1  = cn1.cadena;
            conn1 = new SqlConnection(sCn1);
            conn1.Open();

            txtNombreMateria.Visible = false;
            txtUV.Visible            = false;
            txtPrerequisitos.Visible = false;
            btnModificar.Visible     = false;
            btnEliminar.Visible      = false;
        }

        private void AbrirConexion()
        {
            if (conn1.State != ConnectionState.Open)
                conn1.Open();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            txtNombreMateria.Visible = true;
            txtUV.Visible            = true;
            txtPrerequisitos.Visible = true;
            btnModificar.Visible     = true;
            btnEliminar.Visible      = true;

            AbrirConexion();
            string sql = "SELECT * FROM Materia WHERE CodigoMateria=@cod";
            da1 = new SqlDataAdapter(sql, conn1);
            da1.SelectCommand.Parameters.AddWithValue("@cod", txtCodigo.Text.Trim());
            dr1 = da1.SelectCommand.ExecuteReader();

            while (dr1.Read())
            {
                txtNombreMateria.Text = dr1["NombreMateria"].ToString().Trim();
                txtUV.Text            = dr1["UV"].ToString().Trim();
                txtPrerequisitos.Text = dr1["Prerequisitos"].ToString().Trim();
            }

            if (dr1 != null) { dr1.Close(); MessageBox.Show("Datos Encontrados"); }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                AbrirConexion();
                string sql = "INSERT INTO Materia(CodigoMateria,NombreMateria,UV,Prerequisitos) " +
                             "VALUES(@cod,@nom,@uv,@pre)";
                SqlCommand cmd = new SqlCommand(sql, conn1);
                cmd.Parameters.AddWithValue("@cod", txtCodigo.Text.Trim());
                cmd.Parameters.AddWithValue("@nom", txtNombreMateria.Text.Trim());
                cmd.Parameters.AddWithValue("@uv",  int.Parse(txtUV.Text));
                cmd.Parameters.AddWithValue("@pre", txtPrerequisitos.Text.Trim());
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
                string sql = "UPDATE Materia SET " +
                             "NombreMateria=@nom, " +
                             "UV=@uv, " +
                             "Prerequisitos=@pre " +
                             "WHERE CodigoMateria=@cod";
                SqlCommand cmd = new SqlCommand(sql, conn1);
                cmd.Parameters.AddWithValue("@nom", txtNombreMateria.Text.Trim());
                cmd.Parameters.AddWithValue("@uv",  int.Parse(txtUV.Text));
                cmd.Parameters.AddWithValue("@pre", txtPrerequisitos.Text.Trim());
                cmd.Parameters.AddWithValue("@cod", txtCodigo.Text.Trim());
                cmd.ExecuteNonQuery();
                MessageBox.Show("REGISTRO ACTUALIZADO");
                Reset();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show(
                "¿Eliminar materia con codigo: " + txtCodigo.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo);

            if (res == DialogResult.Yes)
            {
                try
                {
                    AbrirConexion();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Materia WHERE CodigoMateria=@cod", conn1);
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
            txtCodigo.Text        = "";
            txtNombreMateria.Text = "";
            txtUV.Text            = "";
            txtPrerequisitos.Text = "";

            txtNombreMateria.Visible = false;
            txtUV.Visible            = false;
            txtPrerequisitos.Visible = false;
            btnModificar.Visible     = false;
            btnEliminar.Visible      = false;
        }
    }
}
