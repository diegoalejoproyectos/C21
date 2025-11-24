using System.Diagnostics;

// ✅ Services/BackupHelper.cs
using System;


namespace WinFormsApp1.Services
{
    public static class BackupHelper
    {
        public static void RealizarBackupPostgres()
        {
            try
            {
                var nombreArchivo = $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.sql";
                var rutaArchivo = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), nombreArchivo);

                var startInfo = new ProcessStartInfo
                {
                    FileName = "pg_dump",
                    Arguments = "-h localhost -U postgres -d postgres -f \"" + rutaArchivo + "\"",
                    UseShellExecute = false,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    EnvironmentVariables = { ["PGPASSWORD"] = "diegoalejo726" }
                };

                using var process = Process.Start(startInfo);
                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    string error = process.StandardError.ReadToEnd();
                    throw new Exception("Error en pg_dump: " + error);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error al realizar backup:\n" + ex.Message);
            }
        }
    }
}
