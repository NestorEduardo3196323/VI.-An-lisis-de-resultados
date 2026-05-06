using System;
using System.Windows.Forms;

namespace GestionAnalisis_3196323
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void btnAlumno_Click(object sender, EventArgs e)
        {
            FormAlumno f = new FormAlumno();
            f.Show();
            this.Hide();
        }

        private void btnMateria_Click(object sender, EventArgs e)
        {
            FormMateria f = new FormMateria();
            f.Show();
            this.Hide();
        }
    }
}
