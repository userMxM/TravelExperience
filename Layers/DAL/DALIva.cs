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

namespace TravelXperience.Layers.DAL
{
    public class DALIva : BaseDLL, IDALIva
    {
        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        private const string SP_INSERTAR = "usp_INSERT_Iva";
        private const string SP_ACTUALIZAR = "usp_UPDATE_Iva";
        private const string SP_SELECCIONAR_POR_ID = "usp_SELECT_Iva_ByID";
        private const string SP_SELECCIONAR_TODOS = "usp_SELECT_Iva_All";
        private const string SP_ELIMINAR = "usp_DELETE_Iva_ByID";

        public Iva SaveIva(Iva pIva)
        {
            SqlCommand comando = CrearComando(SP_INSERTAR);
            string msg = string.Empty;
            Iva oIva = null;
            double row = 0;
            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    AgregarParametrosIva(comando, pIva);
                    row = db.ExecuteNonQuery(comando, IsolationLevel.ReadCommitted);
                }
                if (row > 0)
                {
                    oIva = GetIvaByFecha(pIva.Fecha);
                }
                return oIva;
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

        public Iva GetIvaByFecha(DateTime fecha)
        {
            SqlCommand comando = CrearComando(SP_SELECCIONAR_POR_ID);
            comando.Parameters.AddWithValue("@Fecha", fecha);
            IDataReader reader = null;
            Iva oIva = null;
            string msg = string.Empty;

            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    reader = db.ExecuteReader(comando);
                    if (reader.Read())
                    {
                        oIva = CrearIvaDesdeReader(reader);
                    }
                }

                return oIva;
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

        public List<Iva> GetAllIva()
        {
            List<Iva> lista = new List<Iva>();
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
                            lista.Add(CrearIvaDesdeReader(reader));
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

        public bool DeleteIva(DateTime fecha)
        {
            SqlCommand comando = CrearComando(SP_ELIMINAR);
            string msg = string.Empty;
            double row = 0;

            try
            {
                comando.Parameters.AddWithValue("@Fecha", fecha);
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

        public Iva UpdateIva(Iva pIva)
        {
            SqlCommand comando = CrearComando(SP_ACTUALIZAR);
            Iva oIva = null;
            double row = 0;
            string msg = string.Empty;
            try
            {
                AgregarParametrosIva(comando, pIva);

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    row = db.ExecuteNonQuery(comando, IsolationLevel.ReadCommitted);
                }

                if (row > 0)
                {
                    oIva = GetIvaByFecha(pIva.Fecha);
                }

                return oIva;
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

        private static Iva CrearIvaDesdeReader(IDataReader reader)
        {
            return new Iva
            {
                Fecha = DateTime.Parse(reader["Fecha"].ToString()),
                Porcentaje = decimal.Parse(reader["Porcentaje"].ToString())
            };
        }
        private static void AgregarParametrosIva(SqlCommand comando, Iva pIva)
        {
            comando.Parameters.AddWithValue("@Fecha", pIva.Fecha);
            comando.Parameters.AddWithValue("@Porcentaje", pIva.Porcentaje);
        }
    }
}
