using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public static class BackupHelper
    {
        public static void RealizarBackupPostgres()
        {
            try
            {
                // Ruta destino: Descargas
                string rutaDescargas = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Downloads"
                );

                string archivoBackup = Path.Combine(
                    rutaDescargas,
                    $"backup_postgres_{DateTime.Now:yyyyMMdd_HHmmss}.sql"
                );

                // Ruta al ejecutable pg_dump
                //string pgDumpPath = @"C:\Program Files\PostgreSQL\15\bin\pg_dump.exe";
                string pgDumpPath = @"C:\Program Files\PostgreSQL\17\bin\pg_dump.exe";

                if (!File.Exists(pgDumpPath))
                {
                    MessageBox.Show("No se encontró pg_dump.exe en la ruta especificada.\n\n" + pgDumpPath,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Configuración conexión
                string nombreBD = "postgres";
                string usuario = "postgres";
                string password = "diegoalejo726";
                string host = "localhost";
                string puerto = "5432";

                var startInfo = new ProcessStartInfo
                {
                    FileName = pgDumpPath,
                    Arguments = $"-h {host} -p {puerto} -U {usuario} -F p -b -v -f \"{archivoBackup}\" {nombreBD}",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                // Variable de entorno para contraseña
                startInfo.EnvironmentVariables["PGPASSWORD"] = password;

                using var process = new Process { StartInfo = startInfo };
                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (process.ExitCode == 0)
                {
                    MessageBox.Show($"Backup generado con éxito:\n{archivoBackup}",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Error al generar backup:\n{error}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error general:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
