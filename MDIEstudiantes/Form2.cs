using System;
using System.Windows.Forms;

namespace MDIEstudiantes
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCarnet.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Carnet y Nombre son obligatorios.");
                return;
            }

            var estudiante = new Estudiante
            {
                Carnet = txtCarnet.Text.Trim(),
                Nombre = txtNombre.Text.Trim()
            };

            foreach (DataGridViewRow fila in dgvAsignaturas.Rows)
            {
                if (fila.IsNewRow) continue;

                if (fila.Cells[0].Value != null && fila.Cells[1].Value != null &&
                    double.TryParse(fila.Cells[1].Value.ToString(), out double nota))
                {
                    estudiante.Asignaturas.Add(new Asignatura
                    {
                        Nombre = fila.Cells[0].Value.ToString(),
                        Nota = nota
                    });
                }
            }

            DatosCompartidos.AddOrUpdate(estudiante);

            MessageBox.Show("Datos guardados correctamente.");
            this.Close();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
