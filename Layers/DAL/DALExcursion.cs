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
using TravelXperience.Layers.Entities;
using TravelXperience.Interfaces.DAL;
using TravelXperience.Layers.Entities.DTO;

namespace TravelXperience.Layers.DAL
{
    public class DALExcursion : BaseDLL, IDALExcursion
    {

        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        private const string SP_INSERTAR = "usp_INSERT_Excursion";
        private const string SP_ACTUALIZAR = "usp_UPDATE_Excursion";
        private const string SP_SELECCIONAR_POR_DESCRIPCION = "usp_SELECT_Excursion_ByFilter";
        private const string SP_SELECCIONAR_POR_ID = "usp_SELECT_Excursion_ByID";
        private const string SP_SELECCIONAR_TODOS = "usp_SELECT_Excursion_All";
        private const string SP_ELIMINAR = "usp_DELETE_Excursion_ByID";

        public Excursion SaveExcursion(Excursion pExcursion)
        {
            SqlCommand comando = CrearComando(SP_INSERTAR);
            string msg = string.Empty;
            Excursion oExcursion = null;
            double row = 0;
            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    AgregarParametrosExcursion(comando, pExcursion);
                    row = db.ExecuteNonQuery(comando, IsolationLevel.ReadCommitted);
                }
                if (row > 0)
                {
                    oExcursion = GetExcursionByIdentificacion(pExcursion.IdExcursion);
                }
                return oExcursion;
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

        public Excursion GetExcursionByIdentificacion(int id)
        {
            SqlCommand comando = CrearComando(SP_SELECCIONAR_POR_ID);
            comando.Parameters.AddWithValue("@IdExcursion", id);
            IDataReader reader = null;
            Excursion oExcursion = null;
            string msg = string.Empty;

            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    reader = db.ExecuteReader(comando);
                    if (reader.Read())
                    {
                        oExcursion = CrearExcursionDesdeReader(reader);
                    }
                }

                return oExcursion;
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

        public List<Excursion> GetAllExcursiones()
        {
            List<Excursion> lista = new List<Excursion>();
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
                            lista.Add(CrearExcursionDesdeReader(reader));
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

        public bool DeleteExcursion(int id)
        {
            SqlCommand comando = CrearComando(SP_ELIMINAR);
            string msg = string.Empty;
            double row = 0;

            try
            {
                comando.Parameters.AddWithValue("@IdExcursion", id);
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

        public Excursion UpdateExcursion(Excursion pExcursion)
        {
            SqlCommand comando = CrearComando(SP_ACTUALIZAR);
            Excursion oExcursion = null;
            double row = 0;
            string msg = string.Empty;
            try
            {
                AgregarParametrosExcursion(comando, pExcursion);

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    row = db.ExecuteNonQuery(comando, IsolationLevel.ReadCommitted);
                }

                if (row > 0)
                {
                    oExcursion = GetExcursionByIdentificacion(pExcursion.IdExcursion);
                }

                return oExcursion;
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

        public List<ExcursionDTO> GetExcursionByFilter(string descripcion)
        {
            SqlCommand comando = CrearComando(SP_SELECCIONAR_POR_DESCRIPCION);
            comando.Parameters.AddWithValue("@Descripcion", descripcion);
            IDataReader reader = null;
            List<ExcursionDTO> listaProductos = new List<ExcursionDTO>();
            string msg = string.Empty;

            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    reader = db.ExecuteReader(comando);
                    while (reader.Read())
                    {
                        ExcursionDTO oExcursion = CrearProductoDesdeReaderDTO(reader);
                        listaProductos.Add(oExcursion);
                    }
                }
                return listaProductos;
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
        private static ExcursionDTO CrearProductoDesdeReaderDTO(IDataReader reader)
        {
            return new ExcursionDTO
            {
                IdExcursion = int.Parse(reader["IdExcursion"].ToString()),
                Descripcion = reader["Descripcion"].ToString(),
                CantidadAsientos = int.Parse(reader["CantidadAsientos"].ToString()),
                Precio = decimal.Parse(reader["Precio"].ToString())
            };
        }

        private static Excursion CrearExcursionDesdeReader(IDataReader reader)
        {
            return new Excursion
            {
                IdExcursion = int.Parse(reader["IdExcursion"].ToString()),
                IdAutobus = int.Parse(reader["IdAutobus"].ToString()),
                Descripcion = reader["ExcursionDescripcion"].ToString(),
                FechaSalida = DateTime.Parse(reader["FechaSalida"].ToString()),
                FechaRegreso = DateTime.Parse(reader["FechaRegreso"].ToString()),
                CantidadAsientos = int.Parse(reader["CantidadAsientos"].ToString()),
                Precio = Decimal.Parse(reader["Precio"].ToString())

            };
        }



        private static void AgregarParametrosExcursion(SqlCommand comando, Excursion pExcursion)
        {
            comando.Parameters.AddWithValue("@IdExcursion", pExcursion.IdExcursion);
            comando.Parameters.AddWithValue("@IdAutobus", pExcursion.IdAutobus);
            comando.Parameters.AddWithValue("@ExcursionDescripcion", pExcursion.Descripcion);
            comando.Parameters.AddWithValue("@FechaSalida", pExcursion.FechaSalida);
            comando.Parameters.AddWithValue("@FechaRegreso", pExcursion.FechaRegreso);
            comando.Parameters.AddWithValue("@CantidadAsientos", pExcursion.CantidadAsientos);
            comando.Parameters.AddWithValue("@Precio", pExcursion.Precio);
        }

    }
}
