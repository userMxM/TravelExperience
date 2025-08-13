using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using TravelXperience.Extensions;
using TravelXperience.Interfaces.DAL;
using TravelXperience.Layers.Entities;
using TravelXperience.Layers.Entities.DTO;

namespace TravelXperience.Layers.DAL
{
    public class DALFactura : BaseDLL, IDALFactura
    {

        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        private const string SP_INSERTAR_ENCABEZADO = "usp_INSERT_FacturaEncabezado";
        private const string SP_INSERTAR_DETALLE = "usp_INSERT_FacturaDetalle";
        private const string SP_SELECCIONAR_ENCABEZADO_POR_ID = "usp_SELECT_FacturaEncabezado_ByID ";
        private const string SP_SELECCIONAR_DETALLE_POR_ID = "usp_SELECT_FacturaDetalle_ByID";
        private const string SP_SIGUIENTE_FACTURA = "usp_SELECT_NextFactura";
        private const string SP_CURRENT_FACTURA = "usp_SELECT_CurrentFactura";

        public EncabezadoFactura SaveFactura(EncabezadoFactura encabezado, List<DetalleFactura> detalles)
        {
            string msg = string.Empty;
            EncabezadoFactura oEncabezadoFactura = null;
            List<IDbCommand> listaCommands = new List<IDbCommand>();
            double rows = 0;

            try
            {
                encabezado.IdFactura = GetNextNumeroFactura();
                // Asignar el ID a los detalles
                detalles.ForEach(d => d.IdFactura = encabezado.IdFactura);

                // Crear comando para encabezado
                SqlCommand cmdEncabezado = CrearComando(SP_INSERTAR_ENCABEZADO);
                AgregarParametrosEncabezado(cmdEncabezado, encabezado);
                listaCommands.Add(cmdEncabezado);

                // Crear comandos para detalles
                foreach (DetalleFactura detalle in detalles)
                {
                    SqlCommand cmdDetalle = CrearComando(SP_INSERTAR_DETALLE);
                    AgregarParametrosDetalle(cmdDetalle, detalle);
                    listaCommands.Add(cmdDetalle);

                    // Comando para actualizar inventario
                  //  SqlCommand cmdInventario = CrearComandoActualizarCupo(detalle);
                 //   listaCommands.Add(cmdInventario);
                }

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    rows = db.ExecuteNonQuery(listaCommands, IsolationLevel.ReadCommitted);
                }

                if (rows == 0)
                {
                    throw new Exception("No se pudo salvar correctamente la factura");
                }

                oEncabezadoFactura = GetFactura(encabezado.IdFactura);
                return oEncabezadoFactura;
            }
            catch (SqlException er)
            {
                msg = msg.ToExceptionDetail(MethodBase.GetCurrentMethod(), er, (System.Data.IDbCommand)listaCommands);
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

        /// <summary>
        /// Extraer un consecutivo para asignar el numero de factura
        ///  Investigue como crear secuencias en SQLServer
        /// http://technet.microsoft.com/es-es/library/ff878091.aspx
        /// CREATE SEQUENCE SecuenciaNoFactura  START WITH 1 INCREMENT BY 1 ;
        /// </summary>
        /// <returns>Num. de factura</returns>
        public int GetNextNumeroFactura()
        {
            DataSet ds = null;
            IDbCommand command = new SqlCommand();
            int numeroFactura = 0;
            string sql = @"SELECT NEXT VALUE FOR SecuenciaNoFactura";
            string msg = "";
            DataTable dt = null;
            try
            {
                command.CommandText = sql;
                command.CommandType = CommandType.Text;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    ds = db.ExecuteReader(command, "query");
                }

                // Extraer la tabla 
                dt = ds.Tables[0];
                //Extraer el valor que viene en el DataTable 
                numeroFactura = int.Parse(dt.Rows[0][0].ToString());
                return numeroFactura;
            }
            catch (SqlException er)
            {
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(MethodBase.GetCurrentMethod(), er, command));
                throw new CustomException(msg.ToSqlServerDetailError(er));
            }
            catch (Exception er)
            {
                msg = msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod());
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToString());
                throw;
            }

        }

        public int GetCurrentNumeroFactura()
        {

            DataSet ds = null;
            IDbCommand command = new SqlCommand();
            int numeroFactura = 0;
            string sql = @"SELECT current_value FROM sys.sequences WHERE name = 'SecuenciaNoFactura'";
            DataTable dt = null;
            string msg = "";
            try
            {

                command.CommandText = sql;
                command.CommandType = CommandType.Text;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {

                    ds = db.ExecuteReader(command, "query");
                }

                // Extraer la tabla 
                dt = ds.Tables[0];
                //Extraer el valor que viene en el DataTable 
                numeroFactura = int.Parse(dt.Rows[0][0].ToString());
                return numeroFactura;
            }
            catch (SqlException er)
            {
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(MethodBase.GetCurrentMethod(), er, command));
                throw new CustomException(msg.ToSqlServerDetailError(er));
            }
            catch (Exception er)
            {
                msg = msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod());
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToString());
                throw;
            }

        }

        public EncabezadoFactura GetFactura(int pIdFactura)
        {
            SqlCommand comando = CrearComando(SP_SELECCIONAR_ENCABEZADO_POR_ID);
            SqlCommand comandoDetalle = CrearComando(SP_SELECCIONAR_DETALLE_POR_ID);
            string msg = string.Empty;
            EncabezadoFactura oEncabezado = null;
            List<DetalleFactura> listaDetalles = new List<DetalleFactura>();

            try
            {
                comando.Parameters.AddWithValue("@IdFactura", pIdFactura);
                comandoDetalle.Parameters.AddWithValue("@IdFactura", pIdFactura);

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    using (IDataReader reader = db.ExecuteReader(comando))
                    {
                        if (reader.Read())
                        {
                            oEncabezado = CrearEncabezadoDesdeReader(reader);
                        }
                    }
                }
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    using (IDataReader reader = db.ExecuteReader(comandoDetalle))
                    {
                        while (reader.Read())
                        {
                            oEncabezado._ListaFacturaDetalle.Add(CrearDetalleDesdeReader(reader));
                        }

                    }
                }
                return oEncabezado;
            }
            catch (SqlException er)
            {
                msg = msg.ToExceptionDetail(MethodBase.GetCurrentMethod(), er, comando);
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
        public async Task<IEnumerable<VentasDTO>> GetTotalVentasXFecha(DateTime pFechaInicial, DateTime pFechaFinal)
        {


            SqlCommand command = new SqlCommand();
            List<VentasDTO> lista = new List<VentasDTO>();
            string msg = "";
            try
            {

                string sql = @"SELECT   Year(FacturaEncabezado.Fecha) as Anno ,
                                    sum((FacturaDetalle.CantidadPersonas * FacturaDetalle.Precio)+ FacturaDetalle.Impuesto) as TotalVenta
                            FROM    FacturaDetalle INNER JOIN
                                     FacturaEncabezado ON FacturaDetalle.IdFactura = FacturaEncabezado.IdFactura 
                            WHERE FacturaEncabezado.Fecha between  @pFechaInicial  and @pFechaFinal
                            GROUP  BY  Year(FacturaEncabezado.Fecha) ";


                command.CommandText = sql;
                command.CommandType = CommandType.Text;
                command.Parameters.AddWithValue("@pFechaInicial", pFechaInicial);
                command.Parameters.AddWithValue("@pFechaFinal", new DateTime(pFechaFinal.Year, pFechaFinal.Month, pFechaFinal.Day, 23, 59, 59));

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {

                    DataTable dt = await db.ExecuteReaderAsync(command, "T");

                    // Iterar en todas las filas 
                    foreach (DataRow reader in dt.Rows)
                    {
                        // Mapearlas
                        VentasDTO oVentasDTO = new VentasDTO();
                        oVentasDTO.Anno = int.Parse(reader["Anno"].ToString());
                        oVentasDTO.TotalVenta = Convert.ToDouble(reader["TotalVenta"]);
                        lista.Add(oVentasDTO);
                    }

                    return lista;
                }
            }
            catch (SqlException er)
            {
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(MethodBase.GetCurrentMethod(), er, command));
                throw new CustomException(msg.ToSqlServerDetailError(er));
            }
            catch (Exception er)
            {
                msg = msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod());
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToString());
                throw;
            }
        }

        private static void AgregarParametrosEncabezado(SqlCommand comando, EncabezadoFactura encabezado)
        {
            comando.Parameters.AddWithValue("@IdFactura", encabezado.IdFactura);
            comando.Parameters.AddWithValue("@IdCliente", encabezado.IdCliente);
            comando.Parameters.AddWithValue("@IdUsuario", encabezado.IdUsuario);
            comando.Parameters.AddWithValue("@IdTipoPago", encabezado.IdTipoPago);
            comando.Parameters.AddWithValue("@Fecha", encabezado.Fecha);
            comando.Parameters.AddWithValue("@NumeroPago", encabezado.NumeroPago ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@XmlFactura", encabezado.XmlFactura ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@FirmaCliente", encabezado.FirmaCliente ?? (object)DBNull.Value);
        }


        private static void AgregarParametrosDetalle(SqlCommand comando, DetalleFactura detalle)
        {
            comando.Parameters.AddWithValue("@NoLinea", detalle.NoLinea);
            comando.Parameters.AddWithValue("@IdFactura", detalle.IdFactura);
            comando.Parameters.AddWithValue("@IdTiquete", detalle.IdTiquete);
            comando.Parameters.AddWithValue("@CantidadPersonas", detalle.CantidadPersonas);
            comando.Parameters.AddWithValue("@DescuentoPorcentaje", detalle.DescuentoPorcentaje);
            comando.Parameters.AddWithValue("@Impuesto", detalle.Impuesto);
            comando.Parameters.AddWithValue("@MontoVentaDolar", detalle.MontoVentaDolar);
            comando.Parameters.AddWithValue("@Precio", detalle.Precio);
        }
        private static EncabezadoFactura CrearEncabezadoDesdeReader(IDataReader reader)
        {
            return new EncabezadoFactura
            {
                IdFactura = Convert.ToInt32(reader["IdFactura"]),
                IdCliente = reader["IdCliente"].ToString(),
                IdUsuario = reader["IdUsuario"].ToString(),
                IdTipoPago = Convert.ToInt32(reader["IdTipoPago"]),
                Fecha = Convert.ToDateTime(reader["Fecha"]),
                NumeroPago = reader["NumeroPago"] != DBNull.Value ? reader["NumeroPago"].ToString() : null,
                //XmlFactura = new XmlDocument { InnerXml = reader["XmlFactura"].ToString() },
                XmlFactura = reader["XmlFactura"].ToString(),
                FirmaCliente = reader["FirmaCliente"] != DBNull.Value ? (byte[])reader["FirmaCliente"] : null
            };
        }

        private static DetalleFactura CrearDetalleDesdeReader(IDataReader reader)
        {
            return new DetalleFactura
            {
                NoLinea = Convert.ToInt32(reader["NoLinea"]),
                IdFactura = Convert.ToInt32(reader["IdFactura"]),
                IdTiquete = Convert.ToInt32(reader["IdTiquete"]),
                CantidadPersonas = Convert.ToInt32(reader["CantidadPersonas"]),
                DescuentoPorcentaje = reader["DescuentoPorcentaje"] != DBNull.Value ? Convert.ToDecimal(reader["DescuentoPorcentaje"]) : 0,
                Impuesto = reader["Impuesto"] != DBNull.Value ? Convert.ToDecimal(reader["Impuesto"]) : 0,
                MontoVentaDolar = reader["MontoVentaDolar"] != DBNull.Value ? Convert.ToDecimal(reader["MontoVentaDolar"]) : 0,
                Precio = reader["Precio"] != DBNull.Value ? Convert.ToDecimal(reader["Precio"]) : 0
                //DescuentoPorcentaje = Convert.ToDecimal(reader["DescuentoPorcentaje"]),
                //Impuesto = Convert.ToDecimal(reader["Impuesto"]),
                //MontoVentaDolar = Convert.ToDecimal(reader["MontoVentaDolar"]),
                //Precio = Convert.ToDecimal(reader["Precio"])
            };
        }

        private static SqlCommand CrearComandoActualizarCupo(DetalleFactura detalle)
        {
            SqlCommand comando = new SqlCommand();
            comando.CommandText = "UPDATE Tiquete SET CupoDisponible = CupoDisponible - @Cantidad WHERE IdTiquete = @IdTiquete";
            comando.CommandType = CommandType.Text;
            comando.Parameters.AddWithValue("@IdTiquete", detalle.IdTiquete);
            comando.Parameters.AddWithValue("@Cantidad", detalle.CantidadPersonas);
            return comando;
        }


    }
}
