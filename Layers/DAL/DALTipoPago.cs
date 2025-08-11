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
    public class DALTipoPago : IDALTipoPago
    {
        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");

        public List<TipoPago> GetAllTipoPago()
        {
            StringBuilder conexion = new StringBuilder();

            IDataReader reader = null;
            List<TipoPago> lista = new List<TipoPago>();
            SqlCommand command = new SqlCommand();
            string msg = "";
            string sql = @"SELECT * FROM TipoPago";
            command.CommandText = sql;
            command.CommandType = CommandType.Text;

            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    reader = db.ExecuteReader(command);

                    while (reader.Read())
                    {
                        TipoPago oTipoPago = new TipoPago
                        {
                            IdTipoPago = int.Parse(reader["IdTipoPago"].ToString()),
                            DescripcionTipoPago = reader["DescripcionTipoPago"].ToString()
                        };
                        lista.Add(oTipoPago);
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
