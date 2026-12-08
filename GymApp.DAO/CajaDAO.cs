using GymApp.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Data;


namespace GymApp.DAO
{
    public class CajaDAO : ConexionDB
    {
        public DataTable ObtenerMovimientos( DateTime desde, DateTime hasta)
        {
            DataTable dt = new DataTable();
            using (var conexion = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("sp_ConsultarMovimientosCaja", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.AddWithValue("@FiltroTexto"); // Nuevo parámetro
                    cmd.Parameters.AddWithValue("@FechaDesde", desde);
                    cmd.Parameters.AddWithValue("@FechaHasta", hasta);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable BuscarMovimientosTexto(string filtro)
        {
            DataTable dt = new DataTable();
            using (var conexion = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("sp_BuscarMovimientosCajaTexto", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FiltroTexto", filtro);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        
        //Corte Diario
/*        public int RegistrarCorte(int idEmpleado, decimal fondo, decimal declarado, string obs)
        {
            using (var conexion = GetConnection())
            {
                using (var cmd = new SqlCommand("sp_RegistrarCorteTurno", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@fiEmpleado", idEmpleado);
                    cmd.Parameters.AddWithValue("@fiFondoInicial", fondo);
                    cmd.Parameters.AddWithValue("@fiMontoDeclarado", declarado);
                    cmd.Parameters.AddWithValue("@fcObservaciones", obs);

                    conexion.Open();
                    // ExecuteScalar atrapa el SCOPE_IDENTITY() del SQL
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
*/

        public int RegistrarCorte(int idEmpleado, decimal fondo, decimal esperado, decimal declarado, string obs, DateTime fechaOperacion)
        {
            using (var conexion = GetConnection())
            {
                using (var cmd = new SqlCommand("sp_RegistrarCorteTurno", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@fiEmpleado", idEmpleado);
                    cmd.Parameters.AddWithValue("@fiFondoInicial", fondo);
                    cmd.Parameters.AddWithValue("@fiMontoEsperado", esperado); // <-- NUEVO PARÁMETRO ENVIADO A SQL
                    cmd.Parameters.AddWithValue("@fiMontoDeclarado", declarado);
                    cmd.Parameters.AddWithValue("@fcObservaciones", string.IsNullOrEmpty(obs) ? (object)DBNull.Value : obs);
                    cmd.Parameters.AddWithValue("@fdFechaOperacion", fechaOperacion.Date);

                    conexion.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
        public decimal ObtenerTotalEsperadoDia(int empleadoTurno)
        {
            using (var conexion = GetConnection())
            {
                using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("sp_ObtenerTotalTurno", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@fiEmpleado", empleadoTurno);
                    conexion.Open();
                    object resultado = cmd.ExecuteScalar();
                    return resultado != null ? Convert.ToDecimal(resultado) : 0m;
                }
            }
        }

        public DataTable ObtenerDetalleMovimientos(DateTime inicio, DateTime fin, int empleadoturno)
        {
            DataTable dt = new DataTable();

            // GetConnection() proviene de tu clase base ConexionDB
            using (var conexion = GetConnection())
            {
                using (var cmd = new SqlCommand("sp_ConsultarDetalleMovimientosCorte", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Pasamos los parámetros tal como los definimos en el SP
                    cmd.Parameters.Add("@FechaInicio", SqlDbType.DateTime).Value = inicio;
                    cmd.Parameters.Add("@FechaFin", SqlDbType.DateTime).Value = fin;
                    cmd.Parameters.Add("@idEmpleado", SqlDbType.Int).Value = empleadoturno;

                    try
                    {
                        conexion.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            // Rellenamos el DataTable con las filas devueltas por el SP
                            da.Fill(dt);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Lanza la excepción para que sea capturada y mostrada en la UI
                        throw new Exception("Error en CajaDAO.ObtenerDetalleMovimientos: " + ex.Message, ex);
                    }
                }
            }

            return dt;
        }

        public DataTable ConsultarCortesTurno(DateTime fechaDesde, DateTime fechaHasta)
        {
            DataTable dt = new DataTable();
            using (var conexion = GetConnection())
            {
                using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("sp_ConsultarCortes", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FechaDesde", fechaDesde.Date);
                    cmd.Parameters.AddWithValue("@FechaHasta", fechaHasta.Date);

                    using (var da = new Microsoft.Data.SqlClient.SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public DataTable ConsultarCortesDiarios(DateTime fechaDesde, DateTime fechaHasta)
        {
            DataTable dt = new DataTable();
            using (var conexion = GetConnection())
            {
                using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("sp_ConsultarCortesDiarios", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FechaDesde", fechaDesde.Date);
                    cmd.Parameters.AddWithValue("@FechaHasta", fechaHasta.Date);

                    using (var da = new Microsoft.Data.SqlClient.SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public (decimal Entradas, decimal Salidas) PrevisualizarCorte()
        {
            using (var conexion = GetConnection())
            {
                using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("sp_PrevisualizarCorte", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conexion.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (Convert.ToDecimal(reader["TotalEntradas"]), Convert.ToDecimal(reader["TotalSalidas"]));
                        }
                    }
                }
            }
            return (0, 0);
        }


        //Corte Diario
        public int GenerarCorte(int idEmpleado, decimal fondoInicial, decimal montoEsperado, decimal montoDeclarado, string observaciones, DateTime fechaOperacion)
        {
            using (var conexion = GetConnection())
            {
                using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("sp_GenerarCorteCaja", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@fiEmpleado", idEmpleado);
                    cmd.Parameters.AddWithValue("@fiFondoInicial", fondoInicial);
          
                    cmd.Parameters.AddWithValue("@fiMontoEsperado", montoEsperado);
                    cmd.Parameters.AddWithValue("@fiMontoDeclarado", montoDeclarado);
                    cmd.Parameters.AddWithValue("@fcObservaciones", string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones);
                    cmd.Parameters.AddWithValue("@fdFechaOperacion", fechaOperacion.Date);


                    conexion.Open();
                    // ExecuteScalar atrapa el SCOPE_IDENTITY() del SQL
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public (int VisitaGym, int VisitaBox, int Zumba, int Cardio, int Baile, int VisitaGym2x1, int TotalMembresias, int TotalVisitas) ObtenerConteoAsistencias(DateTime fechaInicioPDF)
        {
            using (var conexion = GetConnection())
            {
                using (var cmd = new SqlCommand("sp_ObtenerConteoAsistenciasDia", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = fechaInicioPDF.Date;

                    conexion.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int vGym = reader["VisitaGym"] != DBNull.Value ? Convert.ToInt32(reader["VisitaGym"]) : 0;
                            int vBox = reader["VisitaBox"] != DBNull.Value ? Convert.ToInt32(reader["VisitaBox"]) : 0;
                            int zumba = reader["Zumba"] != DBNull.Value ? Convert.ToInt32(reader["Zumba"]) : 0;
                            int cardio = reader["Cardio"] != DBNull.Value ? Convert.ToInt32(reader["Cardio"]) : 0;
                            int baile = reader["Baile"] != DBNull.Value ? Convert.ToInt32(reader["Baile"]) : 0;
                            int vGym2x1 = reader["VisitaGym2x1"] != DBNull.Value ? Convert.ToInt32(reader["VisitaGym2x1"]) : 0;
                            int totalMem = reader["TotalMembresias"] != DBNull.Value ? Convert.ToInt32(reader["TotalMembresias"]) : 0;
                            int totalVis = reader["TotalVisitas"] != DBNull.Value ? Convert.ToInt32(reader["TotalVisitas"]) : 0;

                            return (vGym, vBox, zumba, cardio, baile, vGym2x1, totalMem, totalVis);
                        }
                    }
                }
            }

            // Retorno por defecto si no hay datos
            return (0, 0, 0, 0, 0, 0, 0, 0);
        }


    }
}