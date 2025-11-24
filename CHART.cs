using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScottPlot.WinForms;
using ScottPlot;

namespace C21
{
    public partial class CHART : UserControl
    {
        public CHART()
        {
            InitializeComponent();

            // Usamos el control que ya existe (no lo volvemos a crear)
            formsPlot.Dock = DockStyle.Fill;

            double[] values = { 10, 20, 30, 15, 25 };

            // Línea corregida
            formsPlot.Plot.Add.Bars(values);

            formsPlot.Refresh();
        }

        private void CHART_Load(object sender, EventArgs e)
        {

        }
    }
}