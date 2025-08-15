using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting.Messaging;
using log4net;
using TravelXperience.Extensions;
using TravelXperience.Layers.Entities;
using TravelXperience.Interfaces.DAL;

namespace TravelXperience.Layers.DAL
{
    public class DALCliente : BaseDLL, IDALCliente
    {
        #region SP y otros
        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        private const string SP_INSERTAR = "usp_INSERT_Cliente";
        private const string SP_ACTUALIZAR = "usp_UPDATE_Cliente";
        private const string SP_SELECCIONAR_POR_ID = "usp_SELECT_Cliente_ByID";
        private const string SP_SELECCIONAR_TODOS = "usp_SELECT_Cliente_All";
        private const string SP_ELIMINAR = "usp_DELETE_Cliente_ByID";
        #endregion

        public Cliente SaveCliente(Cliente pCliente)
        {
            SqlCommand comando = CrearComando(SP_INSERTAR);
            string msg = string.Empty;
            Cliente oCliente = null;
            double row = 0;
            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    AgregarParametrosCliente(comando, pCliente);
                    row = db.ExecuteNonQuery(comando, IsolationLevel.ReadCommitted);
                }
                if (row > 0)
                {
                    oCliente = GetClienteByIdentificacion(pCliente.Identificacion);
                }
                return oCliente;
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

        public Cliente GetClienteByIdentificacion(string identificacion)
        {
            SqlCommand comando = CrearComando(SP_SELECCIONAR_POR_ID);
            comando.Parameters.AddWithValue("@Identificacion", identificacion);
            IDataReader reader = null;
            Cliente oCliente = null;
            string msg = string.Empty;

            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    reader = db.ExecuteReader(comando);
                    if (reader.Read())
                    {
                        oCliente = CrearClienteDesdeReader(reader);
                    }
                }

                return oCliente;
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

        public List<Cliente> GetAllClientes()
        {
            List<Cliente> lista = new List<Cliente>();
            string msg = string.Empty;
            SqlCommand comando = CrearComando(SP_SELECCIONAR_TODOS);
            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    using (IDataReader reader = db.ExecuteReader(comando))
                    {
                        while (reader.Read())
                        {
                            lista.Add(CrearClienteDesdeReader(reader));
                        }
                    }
                }
                return lista;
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

        public bool DeleteCliente(string identificacion)
        {
            SqlCommand comando = CrearComando(SP_ELIMINAR);
            string msg = string.Empty;
            double row = 0;

            try
            {
                comando.Parameters.AddWithValue("@Identificacion", identificacion);
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    row = db.ExecuteNonQuery(comando, IsolationLevel.ReadCommitted);
                }
                return row > 0;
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

        public Cliente UpdateCliente(Cliente pCliente)
        {
            SqlCommand comando = CrearComando(SP_ACTUALIZAR);
            Cliente oCliente = null;
            double row = 0;
            string msg = string.Empty;
            try
            {
                AgregarParametrosCliente(comando, pCliente);

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    row = db.ExecuteNonQuery(comando, IsolationLevel.ReadCommitted);
                }

                if (row > 0)
                {
                    oCliente = GetClienteByIdentificacion(pCliente.Identificacion);
                }

                return oCliente;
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
        public List<Cliente> GetClienteByFliter(string pDescripcion)
        {
            DataSet ds = null;
            List<Cliente> lista = new List<Cliente>();
            SqlCommand command = new SqlCommand();
            string msg = "";
            try
            {
                string sql = @" select * from  Cliente WITH (NOLOCK) 
                                Where Identificacion like @filtro ";
                command.Parameters.AddWithValue("@filtro", pDescripcion);
                command.CommandText = sql;
                command.CommandType = CommandType.Text;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    ds = db.ExecuteReader(command, "query");
                }

                // Si devolvió filas
                if (ds.Tables[0].Rows.Count > 0)
                {
                    // Iterar en todas las filas y Mapearlas
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Cliente oCliente = new Cliente();
                        oCliente.Identificacion = dr["Identificacion"].ToString();

                        oCliente.Nombre = dr["Nombre"].ToString();
                        oCliente.Apellido1 = dr["Apellido1"].ToString();
                        oCliente.Apellido2 = dr["Apellido2"].ToString();
                        oCliente.Sexo = char.Parse(dr["Sexo"].ToString());
                        oCliente.Telefono = dr["Telefono"].ToString();
                        oCliente.Correo = dr["Correo"].ToString();
                        oCliente.Direccion = dr["Direccion"].ToString();
                        oCliente.IdProvincia = int.Parse(dr["IdProvincia"].ToString());
                        oCliente.Fotografia = dr["Fotografia"] as byte[];

                        lista.Add(oCliente);
                    }
                }

                return lista;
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

        private static Cliente CrearClienteDesdeReader(IDataReader reader)
        {
            return new Cliente
            {
                Identificacion = reader["Identificacion"].ToString(),
               
                Nombre = reader["Nombre"].ToString(),
                Apellido1 = reader["Apellido1"].ToString(),
                Apellido2 = reader["Apellido2"].ToString(),
                Sexo = char.Parse(reader["Sexo"].ToString()),
                Telefono = reader["Telefono"].ToString(),
                Correo = reader["Correo"].ToString(),
                Direccion = reader["Direccion"].ToString(),
                IdProvincia = int.Parse(reader["IdProvincia"].ToString()),
                Fotografia = reader["Fotografia"] as byte[] // Puede venir null
            };
        }

         private static void AgregarParametrosCliente(SqlCommand comando, Cliente pCliente)
       {
            comando.Parameters.AddWithValue("@Identificacion", pCliente.Identificacion);
           
            comando.Parameters.AddWithValue("@Nombre", pCliente.Nombre);
            comando.Parameters.AddWithValue("@Apellido1", pCliente.Apellido1);
            comando.Parameters.AddWithValue("@Apellido2", (object)pCliente.Apellido2 ?? DBNull.Value);
            comando.Parameters.AddWithValue("@Sexo", pCliente.Sexo);
            comando.Parameters.AddWithValue("@Telefono", (object)pCliente.Telefono ?? DBNull.Value);
            comando.Parameters.AddWithValue("@Correo", (object)pCliente.Correo ?? DBNull.Value);
            comando.Parameters.AddWithValue("@Direccion", (object)pCliente.Direccion ?? DBNull.Value);
            comando.Parameters.AddWithValue("@IdProvincia", pCliente.IdProvincia);
            comando.Parameters.AddWithValue("@Fotografia", (object)pCliente.Fotografia ?? DBNull.Value);
       }

    }
}
