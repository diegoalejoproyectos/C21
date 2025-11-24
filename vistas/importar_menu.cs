using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.IO;
using System.Windows.Forms;
using ExcelDataReader;
using Npgsql;


namespace C21.vistas
{
    public partial class importar_menu : UserControl
    {
        DataTable tablaDatos;

        public importar_menu()
        {
            InitializeComponent();
        }

        private void Seleccionar_Click(object sender, EventArgs e)
        {
            ImportacionDeExcel importer = new ImportacionDeExcel();
            DataTable tablaDatos = importer.ImportarExcel();

            if (tablaDatos != null)
            {
                dtgv_matriz.DataSource = tablaDatos;
            }
            else
            {
                MessageBox.Show("No se seleccionó ningún archivo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ImportacionDeExcel importer = new ImportacionDeExcel();
            DataTable tablaDatos = importer.ImportarExcel();

            if (tablaDatos != null)
            {
                dtgv_extracto.DataSource = tablaDatos;
            }
            else
            {
                MessageBox.Show("No se seleccionó ningún archivo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }





        private void btnImportarPostgres_Click(object sender, EventArgs e)
        {
            string connString = "Host=localhost;Port=5432;Username=postgres;Password=tu_contraseña;Database=tu_basedatos";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                foreach (DataRow row in tablaDatos.Rows)
                {
                    using (var cmd = new NpgsqlCommand(@"INSERT INTO empleados (nombre, edad, salario)
                                                 VALUES (@nombre, @edad, @salario)", conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", row["nombre"].ToString());
                        cmd.Parameters.AddWithValue("@edad", Convert.ToInt32(row["edad"]));
                        cmd.Parameters.AddWithValue("@salario", Convert.ToDecimal(row["salario"]));

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Datos importados correctamente ✅");
            }
        }

        
    }
}
