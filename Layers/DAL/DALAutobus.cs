using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;
using System.Reflection;
using TravelXperience.Extensions;
using TravelXperience.Layers.Entities;
using TravelXperience.Interfaces.DAL;

namespace TravelXperience.Layers.DAL
{
    public class DALAutobus : BaseDLL, IDALAutobus
    {
        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        private const string SP_INSERTAR = "usp_INSERT_Autobus";
        private const string SP_ACTUALIZAR = "usp_UPDATE_Autobus";
        private const string SP_SELECCIONAR_POR_ID = "usp_SELECT_Autobus_ByID";
        private const string SP_SELECCIONAR_TODOS = "usp_SELECT_Autobus_All";
        private const string SP_ELIMINAR = "usp_DELETE_Autobus_ByID";


        public Autobus SaveAutobus(Autobus pAutobus)
        {
            SqlCommand comando = CrearComando(SP_INSERTAR);
            string msg = string.Empty;
            Autobus oAutobus = null;
            double row = 0;
            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    AgregarParametrosAutobus(comando, pAutobus);
                    row = db.ExecuteNonQuery(comando, IsolationLevel.ReadCommitted);
                }
                if (row > 0)
                {
                    oAutobus = GetAutobusByPlaca(pAutobus.IdAutobus);
                }
                return oAutobus;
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

        public Autobus GetAutobusByPlaca(int placa)
        {
            SqlCommand comando = CrearComando(SP_SELECCIONAR_POR_ID);
            comando.Parameters.AddWithValue("@IdAutobus", placa);
            IDataReader reader = null;
            Autobus oAutobus = null;
            string msg = string.Empty;

            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    reader = db.ExecuteReader(comando);
                    if (reader.Read())
                    {
                        oAutobus = CrearAutobusDesdeReader(reader);
                    }
                }

                return oAutobus;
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

        public List<Autobus> GetAllAutobus()
        {
            List<Autobus> lista = new List<Autobus>();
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
                            lista.Add(CrearAutobusDesdeReader(reader));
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

        public bool DeleteAutobus(int placa)
        {
            SqlCommand comando = CrearComando(SP_ELIMINAR);
            string msg = string.Empty;
            double row = 0;

            try
            {
                comando.Parameters.AddWithValue("@IdAutobus", placa);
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

        public Autobus UpdateAutobus(Autobus pAutobus)
        {
            SqlCommand comando = CrearComando(SP_ACTUALIZAR);
            Autobus oAutobus = null;
            double row = 0;
            string msg = string.Empty;
            try
            {
                AgregarParametrosAutobus(comando, pAutobus);

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    row = db.ExecuteNonQuery(comando, IsolationLevel.ReadCommitted);
                }

                if (row > 0)
                {
                    oAutobus = GetAutobusByPlaca(pAutobus.IdAutobus);
                }

                return oAutobus;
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

        private static Autobus CrearAutobusDesdeReader(IDataReader reader)
        {
            return new Autobus
            {
                IdAutobus = int.Parse(reader["IdAutobus"].ToString()),
                Descripcion = reader["Descripcion"].ToString(),
                CantidadAsientos = int.Parse(reader["CantidadAsientos"].ToString()),
              
            };
        }
   

        private static void AgregarParametrosAutobus(SqlCommand comando, Autobus pAutobus)
        {
            comando.Parameters.AddWithValue("@IdAutobus", pAutobus.IdAutobus);
            comando.Parameters.AddWithValue("@Descripcion", pAutobus.Descripcion);
            comando.Parameters.AddWithValue("@CantidadAsientos", pAutobus.CantidadAsientos);
            
        }
    }
}
