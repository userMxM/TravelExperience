using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using TravelXperience.Extensions;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.DAL
{
    public class DALProvincia
    {
        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        public void SincronizarProvincias(List<Provincia> provinciasDesdeAPI)
        {
            string msg = "";
            SqlCommand command = new SqlCommand();

            try
            {
                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                   

                    foreach (var provincia in provinciasDesdeAPI)
                    {
                        // Verificar si ya existe
                        SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Provincia WHERE IdProvincia = @IdProvincia");
                        checkCmd.Parameters.AddWithValue("@IdProvincia", provincia.IdProvincia);
                        int count = (int)db.ExecuteScalar(checkCmd);

                        if (count == 0)
                        {
                            // Insertar si no existe
                            SqlCommand insertCmd = new SqlCommand(@"INSERT INTO Provincia (IdProvincia, Descripcion) 
                                                            VALUES (@IdProvincia, @Descripcion)");
                            insertCmd.Parameters.AddWithValue("@IdProvincia", provincia.IdProvincia);
                            insertCmd.Parameters.AddWithValue("@Descripcion", provincia.Descripcion);
                           

                            db.ExecuteNonQuery(insertCmd, IsolationLevel.ReadCommitted);
                        }
                    }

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

    }
}
