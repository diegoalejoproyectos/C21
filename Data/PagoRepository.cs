using Npgsql;
using WinFormsApp1.Models;
using System.Collections.Generic;

namespace WinFormsApp1.Data
{
    public class PagoRepository
    {
        private readonly string connStr = "Host=localhost;Username=postgres;Password=diegoalejo726;Database=postgres";

        // Método auxiliar para obtener strings sin riesgo de valores nulos
        private string GetStringSafe(NpgsqlDataReader reader, string columnName)
        {
            var valor = reader[columnName];
            return valor == DBNull.Value ? string.Empty : valor.ToString();
        }

        public List<ResumenPago> ObtenerResumenPagos(int codigo)
        {
            var lista = new List<ResumenPago>();

            string sql = @"
                
SELECT pagos.cod_pago,
       SUM(REPLACE(pagos.monto_total, ',', '.')::numeric) AS total_monto
FROM public.pagos
INNER JOIN public.extracto 
       ON pagos.ref_bancaria = extracto.transaccion::TEXT
WHERE extracto.codigo = @codigo
GROUP BY pagos.cod_pago

UNION ALL

SELECT 'TOTAL' AS cod_pago,
       SUM(REPLACE(pagos.monto_total, ',', '.')::numeric) AS total_monto
FROM public.pagos
INNER JOIN public.extracto 
       ON pagos.ref_bancaria = extracto.transaccion::TEXT
WHERE extracto.codigo = @codigo

ORDER BY cod_pago

;";

            using var conn = new NpgsqlConnection(connStr);
            conn.Open();

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("codigo", codigo);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new ResumenPago
                {
                    CodPago = GetStringSafe(reader, "cod_pago"),
                    TotalMonto = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1)
                });
            }

            return lista;
        }

        public List<DetallePago> ObtenerDetallePagos(int codigo)
        {
            var lista = new List<DetallePago>();

            string sql = @"
        SELECT 
            pagos.nro, 
            pagos.usuario, 
            pagos.nro_factura, 
            pagos.fecha_factura,
            pagos.ref_bancaria, 
            pagos.carnet, 
            pagos.nombres, 
            pagos.cod_pago,
            pagos.detalle, 
            pagos.monto_total, 
            pagos.objeto, 
            REPLACE(REPLACE(pagos.volteos::TEXT, '.', ''), ',', '') AS volteos,
            pagos.monto_siscoin,
            pagos.monto_extracto,
            pagos.diferencia_monto,
            REPLACE(REPLACE(pagos.observacion::TEXT, '.', ''), ',', '') AS observacion
        FROM public.pagos
        INNER JOIN public.extracto ON pagos.ref_bancaria = extracto.transaccion::TEXT
        WHERE extracto.codigo = @codigo
        ORDER BY pagos.nro_factura;";

            using var conn = new NpgsqlConnection(connStr);
            conn.Open();

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("codigo", codigo);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new DetallePago
                {
                    Nro = GetStringSafe(reader, "nro"),
                    Usuario = GetStringSafe(reader, "usuario"),
                    NroFactura = GetStringSafe(reader, "nro_factura"),
                    FechaFactura = GetStringSafe(reader, "fecha_factura"),
                    RefBancaria = GetStringSafe(reader, "ref_bancaria"),
                    Carnet = GetStringSafe(reader, "carnet"),
                    Nombres = GetStringSafe(reader, "nombres"),
                    CodPago = GetStringSafe(reader, "cod_pago"),
                    Detalle = GetStringSafe(reader, "detalle"),
                    MontoTotal = GetStringSafe(reader, "monto_total"),
                    Objeto = GetStringSafe(reader, "objeto"),
                    Volteos = GetStringSafe(reader, "volteos"),
                    MontoSiscoin = GetStringSafe(reader, "monto_siscoin"),
                    MontoExtracto = GetStringSafe(reader, "monto_extracto"),
                    DiferenciaMonto = GetStringSafe(reader, "diferencia_monto"),
                    Observacion = GetStringSafe(reader, "observacion"),
                });
            }

            return lista;
        }


        public List<DetallePago> ObtenerDetalleMATRIZ()
        {
            var lista = new List<DetallePago>();

            string sql = @"
                SELECT pagos.nro, pagos.usuario, pagos.nro_factura, pagos.fecha_factura,
                       pagos.ref_bancaria, pagos.carnet, pagos.nombres, pagos.cod_pago,
                       pagos.detalle, pagos.monto_total, pagos.objeto, pagos.volteos,
                       pagos.monto_siscoin, pagos.monto_extracto, pagos.diferencia_monto,pagos.observacion
                FROM public.pagos
                INNER JOIN public.extracto ON pagos.ref_bancaria = extracto.transaccion::TEXT
                ORDER BY pagos.nro_factura";

            using var conn = new NpgsqlConnection(connStr);
            conn.Open();

            using var cmd = new NpgsqlCommand(sql, conn);
            

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new DetallePago
                {
                    Nro = GetStringSafe(reader, "nro"),
                    Usuario = GetStringSafe(reader, "usuario"),
                    NroFactura = GetStringSafe(reader, "nro_factura"),
                    FechaFactura = GetStringSafe(reader, "fecha_factura"),
                    RefBancaria = GetStringSafe(reader, "ref_bancaria"),
                    Carnet = GetStringSafe(reader, "carnet"),
                    Nombres = GetStringSafe(reader, "nombres"),
                    CodPago = GetStringSafe(reader, "cod_pago"),
                    Detalle = GetStringSafe(reader, "detalle"),
                    MontoTotal = GetStringSafe(reader, "monto_total"),
                    Objeto = GetStringSafe(reader, "objeto"),
                    Volteos = GetStringSafe(reader, "volteos"),
                    MontoSiscoin = GetStringSafe(reader, "monto_siscoin"),
                    MontoExtracto = GetStringSafe(reader, "monto_extracto"),
                    DiferenciaMonto = GetStringSafe(reader, "diferencia_monto"),
                    Observacion = GetStringSafe(reader, "observacion"),
                });
            }

            return lista;
        }





        public List<DatosExtracto> ObtenerDatos_Extracto(int codigo)
        {
            var lista = new List<DatosExtracto>();

            string sql = @"
        SELECT fecha, sede, detalle, transaccion, monto  
        FROM extracto
        WHERE codigo = @codigo
        ORDER BY monto desc;";

            try
            {
                using var conn = new NpgsqlConnection(connStr);
                conn.Open();

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("codigo", codigo);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new DatosExtracto
                    {
                        // 'codigo' no está en el SELECT, así que lo asignamos desde el parámetro
                        Codigo = codigo.ToString(),
                        fecha = GetStringSafe(reader, "fecha"),
                        Sede = GetStringSafe(reader, "sede"),
                        Detalle = GetStringSafe(reader, "detalle"),
                        Transaccion = reader["transaccion"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["transaccion"]),
                        Monto = reader["monto"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["monto"])
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener datos del extracto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return lista;
        }



    }
}
