using System;
using System.Linq;
using System.Windows.Forms;

namespace MDIEstudiantes
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            if (DatosCompartidos.Estudiantes.Count == 0)
            {
                MessageBox.Show("No hay estudiantes registrados.");
                return;
            }

            // Crear columnas si no existen
            if (dgvDatos.Columns.Count == 0)
            {
                dgvDatos.Columns.Add("Asignatura", "Asignatura");
                dgvDatos.Columns.Add("Nota", "Nota");
            }

            // Llenar combo
            cboEstudiantes.DataSource = null;
            cboEstudiantes.DataSource = DatosCompartidos.Estudiantes.ToList();
            cboEstudiantes.DisplayMember = "Nombre";
            cboEstudiantes.ValueMember = "Carnet";

            cboEstudiantes.SelectedIndex = 0;
        }

        private void cboEstudiantes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboEstudiantes.SelectedItem is Estudiante est)
            {
                txtCarnet.Text = est.Carnet;
                txtNombre.Text = est.Nombre;

                dgvDatos.Rows.Clear();
                foreach (var asig in est.Asignaturas)
                {
                    dgvDatos.Rows.Add(asig.Nombre, asig.Nota);
                }
            }
        }
    }
}
