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

namespace TravelXperience.Layers.DAL
{
    public class DALRol : IDALRol
    {
        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");

        public List<Rol> GetAllRol()
        {
            StringBuilder conexion = new StringBuilder();

            IDataReader reader = null;
            List<Rol> lista = new List<Rol>();
            SqlCommand command = new SqlCommand();
            string msg = "";
            string sql = @" select * from  Rol ";
            command.CommandText = sql;
            command.CommandType = CommandType.Text;

            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    reader = db.ExecuteReader(command);

                    while (reader.Read())
                    {
                        Rol oRol = new Rol();
                        oRol.IdRol = int.Parse(reader["IdRol"].ToString());
                        oRol.Descripcion = reader["Descripcion"].ToString();
                        lista.Add(oRol);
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
    }
}
