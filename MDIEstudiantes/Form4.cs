using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MDIEstudiantes
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            this.Load += Form4_Load;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            RefreshChart();
        }

        public void RefreshChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();

            chart1.ChartAreas.Add(new ChartArea("Main"));
            chart1.Titles.Add("Mejores Promedios");

            var serie = new Series("Promedios")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };
            chart1.Series.Add(serie);

            var top = DatosCompartidos.GetTopPromedios(5);
            if (top.Count == 0)
            {
                MessageBox.Show("No hay estudiantes para graficar.");
                return;
            }

            foreach (var est in top)
            {
                int index = serie.Points.AddXY(est.Nombre, est.Promedio);
                serie.Points[index].Label = est.Promedio.ToString("F2");
            }

            chart1.ChartAreas[0].AxisX.Interval = 1;
            chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
        }
    }
}
