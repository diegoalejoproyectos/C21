using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using WinFormsApp1.Models;



public class MatrizRepository
{
    private readonly string _connectionString;

    public MatrizRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // =====================================
    // CREATE
    // =====================================
    public void AgregarDetallePago(DetallePago detalle)
    {
        using (var conn = new NpgsqlConnection(_connectionString))
        {
            conn.Open();

            using (var transaction = conn.BeginTransaction())
            {
                try
                {
                    string query = @"
                    INSERT INTO detalle_pago (
                        nro, usuario, nro_factura, fecha_factura, ref_bancaria,
                        carnet, nombres, cod_pago, detalle, monto_total,
                        objeto, volteos, monto_siscoin, monto_extracto,
                        diferencia_monto, observacion
                    )
                    VALUES (
                        @nro, @usuario, @nro_factura, @fecha_factura, @ref_bancaria,
                        @carnet, @nombres, @cod_pago, @detalle, @monto_total,
                        @objeto, @volteos, @monto_siscoin, @monto_extracto,
                        @diferencia_monto, @observacion
                    );
                ";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Transaction = transaction;

                        cmd.Parameters.AddWithValue("@nro", detalle.Nro);
                        cmd.Parameters.AddWithValue("@usuario", detalle.Usuario);
                        cmd.Parameters.AddWithValue("@nro_factura", detalle.NroFactura);
                        cmd.Parameters.AddWithValue("@fecha_factura", detalle.FechaFactura);
                        cmd.Parameters.AddWithValue("@ref_bancaria", detalle.RefBancaria);
                        cmd.Parameters.AddWithValue("@carnet", detalle.Carnet);
                        cmd.Parameters.AddWithValue("@nombres", detalle.Nombres);
                        cmd.Parameters.AddWithValue("@cod_pago", detalle.CodPago);
                        cmd.Parameters.AddWithValue("@detalle", detalle.Detalle);
                        cmd.Parameters.AddWithValue("@monto_total", detalle.MontoTotal);
                        cmd.Parameters.AddWithValue("@objeto", detalle.Objeto);
                        cmd.Parameters.AddWithValue("@volteos", detalle.Volteos);
                        cmd.Parameters.AddWithValue("@monto_siscoin", detalle.MontoSiscoin);
                        cmd.Parameters.AddWithValue("@monto_extracto", detalle.MontoExtracto);
                        cmd.Parameters.AddWithValue("@diferencia_monto", detalle.DiferenciaMonto);
                        cmd.Parameters.AddWithValue("@observacion", detalle.Observacion);

                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    Console.WriteLine("✅ Detalle de pago insertado correctamente.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    Console.WriteLine("❌ Error al insertar detalle de pago: " + ex.Message);
                }
            }
        }
    }

    // =====================================
    // READ
    // =====================================
    private string LeerString(DbDataReader reader, string columna)
    {
        return reader[columna] != DBNull.Value ? reader[columna].ToString() : string.Empty;
    }

    public List<DetallePago> ObtenerDetallePagos()
    {
        var lista = new List<DetallePago>();

        try
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT * FROM detalle_pago ORDER BY nro", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new DetallePago
                        {
                            Nro = LeerString(reader, "nro"),
                            Usuario = LeerString(reader, "usuario"),
                            NroFactura = LeerString(reader, "nrofactura"),
                            FechaFactura = LeerString(reader, "fechafactura"),
                            RefBancaria = LeerString(reader, "refbancaria"),
                            Carnet = LeerString(reader, "carnet"),
                            Nombres = LeerString(reader, "nombres"),
                            CodPago = LeerString(reader, "codpago"),
                            Detalle = LeerString(reader, "detalle"),
                            MontoTotal = LeerString(reader, "montototal"),
                            Objeto = LeerString(reader, "objeto"),
                            Volteos = LeerString(reader, "volteos"),
                            MontoSiscoin = LeerString(reader, "montosiscoin"),
                            MontoExtracto = LeerString(reader, "montoextracto"),
                            DiferenciaMonto = LeerString(reader, "diferenciademonto"),
                            Observacion = LeerString(reader, "observacion")

                        });
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al obtener los detalles de pago: {ex.Message}");
        }

        return lista;
    }

    // =====================================
    // UPDATE
    // =====================================
    public bool ActualizarDetallePago(DetallePago detalle)
    {
        try
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(@"
                        UPDATE detalle_pago SET
                            usuario = @usuario,
                            nrofactura = @nrofactura,
                            fechafactura = @fechafactura,
                            refbancaria = @refbancaria,
                            carnet = @carnet,
                            nombres = @nombres,
                            codpago = @codpago,
                            detalle = @detalle,
                            montototal = @montototal,
                            objeto = @objeto,
                            volteos = @volteos,
                            montosiscoin = @montosiscoin,
                            montoextracto = @montoextracto,
                            diferenciademonto = @diferenciademonto,
                            observacion = @observacion
                        WHERE nro = @nro", conn))
                {
                    cmd.Parameters.AddWithValue("@nro", detalle.Nro);
                    cmd.Parameters.AddWithValue("@usuario", detalle.Usuario);
                    cmd.Parameters.AddWithValue("@nrofactura", detalle.NroFactura);
                    cmd.Parameters.AddWithValue("@fechafactura", detalle.FechaFactura);
                    cmd.Parameters.AddWithValue("@refbancaria", detalle.RefBancaria);
                    cmd.Parameters.AddWithValue("@carnet", detalle.Carnet);
                    cmd.Parameters.AddWithValue("@nombres", detalle.Nombres);
                    cmd.Parameters.AddWithValue("@codpago", detalle.CodPago);
                    cmd.Parameters.AddWithValue("@detalle", detalle.Detalle);
                    cmd.Parameters.AddWithValue("@montototal", detalle.MontoTotal);
                    cmd.Parameters.AddWithValue("@objeto", detalle.Objeto);
                    cmd.Parameters.AddWithValue("@volteos", detalle.Volteos);
                    cmd.Parameters.AddWithValue("@montosiscoin", detalle.MontoSiscoin);
                    cmd.Parameters.AddWithValue("@montoextracto", detalle.MontoExtracto);
                    cmd.Parameters.AddWithValue("@diferenciademonto", detalle.DiferenciaMonto);
                    cmd.Parameters.AddWithValue("@observacion", detalle.Observacion);

                    cmd.ExecuteNonQuery();
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al actualizar el detalle de pago: {ex.Message}");
            return false;
        }
    }

    // =====================================
    // DELETE
    // =====================================
    public bool EliminarDetallePago(string nro)
    {
        try
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM detalle_pago WHERE nro = @nro", conn))
                {
                    cmd.Parameters.AddWithValue("@nro", nro);
                    cmd.ExecuteNonQuery();
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al eliminar el detalle de pago: {ex.Message}");
            return false;
        }
    }

    // =====================================
    // IMPORTAR DESDE DATATABLE (con transacción)
    // =====================================
    public bool ImportarDesdeDataTable(DataTable tablaDatos)
    {
        try
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (DataRow row in tablaDatos.Rows)
                        {
                            using (var cmd = new NpgsqlCommand(@"
                                    INSERT INTO detalle_pago 
                                    (nro, usuario, nrofactura, fechafactura, refbancaria, carnet, nombres, codpago, detalle, 
                                     montototal, objeto, volteos, montosiscoin, montoextracto, diferenciademonto, observacion)
                                    VALUES 
                                    (@nro, @usuario, @nrofactura, @fechafactura, @refbancaria, @carnet, @nombres, @codpago, @detalle, 
                                     @montototal, @objeto, @volteos, @montosiscoin, @montoextracto, @diferenciademonto, @observacion)", conn))
                            {
                                cmd.Parameters.AddWithValue("@nro", row["Nro"].ToString());
                                cmd.Parameters.AddWithValue("@usuario", row["Usuario"].ToString());
                                cmd.Parameters.AddWithValue("@nrofactura", row["NroFactura"].ToString());
                                cmd.Parameters.AddWithValue("@fechafactura", row["FechaFactura"].ToString());
                                cmd.Parameters.AddWithValue("@refbancaria", row["RefBancaria"].ToString());
                                cmd.Parameters.AddWithValue("@carnet", row["Carnet"].ToString());
                                cmd.Parameters.AddWithValue("@nombres", row["Nombres"].ToString());
                                cmd.Parameters.AddWithValue("@codpago", row["CodPago"].ToString());
                                cmd.Parameters.AddWithValue("@detalle", row["Detalle"].ToString());
                                cmd.Parameters.AddWithValue("@montototal", row["MontoTotal"].ToString());
                                cmd.Parameters.AddWithValue("@objeto", row["Objeto"].ToString());
                                cmd.Parameters.AddWithValue("@volteos", row["Volteos"].ToString());
                                cmd.Parameters.AddWithValue("@montosiscoin", row["MontoSiscoin"].ToString());
                                cmd.Parameters.AddWithValue("@montoextracto", row["MontoExtracto"].ToString());
                                cmd.Parameters.AddWithValue("@diferenciademonto", row["DiferenciaMonto"].ToString());
                                cmd.Parameters.AddWithValue("@observacion", row["Observacion"].ToString());

                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Error al importar los datos: {ex.Message}");
                        return false;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error de conexión o transacción: {ex.Message}");
            return false;
        }
    }

}
