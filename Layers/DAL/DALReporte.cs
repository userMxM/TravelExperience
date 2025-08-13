using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Interfaces.DAL;
using TravelXperience.Layers.Entities;
using TravelXperience.Layers.Entities.DTO;
using System.Reflection;
using TravelXperience.Extensions;
using log4net;

namespace TravelXperience.Layers.DAL
{
    public class DALReporte : BaseDLL, IDALReporte
    {
        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        private const string SP_FACTURAS_RANGO = "usp_SELECT_FacturasPorRango";
        private const string SP_EXCURSIONES_RANGO = "usp_SELECT_ExcursionesPorRango";

        public List<FacturaDTO> GetFacturasPorRango(DateTime fechaInicio, DateTime fechaFin)
        {
            List<FacturaDTO> lista = new List<FacturaDTO>();
            string msg = string.Empty;

            using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
            {
                SqlCommand cmd = CrearComando(SP_FACTURAS_RANGO);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);
                try
                {
                    using (IDataReader reader = db.ExecuteReader(cmd))
                    {
                        while (reader.Read())
                        {
                            lista.Add(new FacturaDTO
                            {
                                IdFactura = Convert.ToInt32(reader["IdFactura"]),
                                Cliente = reader["Cliente"].ToString(),
                                Fecha = Convert.ToDateTime(reader["Fecha"]),
                                SubTotal = Convert.ToDecimal(reader["SubTotal"]),
                                Impuesto = Convert.ToDecimal(reader["Impuesto"]),
                                Total = Convert.ToDecimal(reader["Total"])
                            });
                        }
                    }

                    return lista;
                }

                catch (SqlException er)
                {
                    msg = msg.ToExceptionDetail(MethodBase.GetCurrentMethod(), er, cmd);
                    _MyLogControlEventos.ErrorFormat("Error {0}", msg);
                    throw new CustomException(msg.ToSqlServerDetailError(er));
                }
                catch (Exception er)
                {
                    msg = msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod());
                    _MyLogControlEventos.ErrorFormat("Error {0}", msg);
                    throw;
                }
            }
        }

        public List<ReporteExcursion> GetExcursionesPorRango(DateTime fechaInicio, DateTime fechaFin)
        {
            List<ReporteExcursion> lista = new List<ReporteExcursion>();
            string msg = string.Empty;
           
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    SqlCommand cmd = CrearComando(SP_EXCURSIONES_RANGO);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fechaFin);
                    try
                    {
                        using (IDataReader reader = db.ExecuteReader(cmd))
                        {
                            while (reader.Read())
                            {
                                lista.Add(new ReporteExcursion
                                {
                                    IdExcursion = Convert.ToInt32(reader["IdExcursion"]),
                                    Descripcion = reader["Descripcion"].ToString(),
                                    FechaSalida = Convert.ToDateTime(reader["FechaSalida"]),
                                    FechaRegreso = Convert.ToDateTime(reader["FechaRegreso"]),
                                    Autobus = reader["Autobus"].ToString(),
                                    Precio = Convert.ToDecimal(reader["Precio"])
                                });
                            }
                        }

                        return lista;
                    }
                    catch (SqlException er)
                    {
                        msg = msg.ToExceptionDetail(MethodBase.GetCurrentMethod(), er, cmd);
                        _MyLogControlEventos.ErrorFormat("Error {0}", msg);
                        throw new CustomException(msg.ToSqlServerDetailError(er));
                    }
                    catch (Exception er)
                    {
                        msg = msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod());
                        _MyLogControlEventos.ErrorFormat("Error {0}", msg);
                        throw;
                    }
                }
        }

    }
}
      

