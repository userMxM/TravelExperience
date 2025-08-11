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
using TravelXperience.Interfaces.DAL;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.DAL
{
    public class DALTiquete : BaseDLL, IDALTiquete
    {

        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        public List<Tiquete> GetTiquetesByExcursion(int idExcursion)
        {
            string msg = "";
            SqlCommand command = new SqlCommand();
            IDataReader reader = null;
            Tiquete oTiquete = null;
            List<Tiquete> lista = new List<Tiquete>();

            try
            {
                command.CommandText = @"SELECT * FROM Tiquete WHERE IdExcursion = @IdExcursion";
                command.Parameters.AddWithValue("@IdExcursion", idExcursion);
                command.CommandType = CommandType.Text;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    reader = db.ExecuteReader(command);
                    while (reader.Read())
                    {
                        oTiquete = new Tiquete
                        {
                            IdTiquete = (int)reader["IdTiquete"],
                            IdExcursion = (int)reader["IdExcursion"],
                            Estado = (bool)reader["Estado"],
                            Precio = (decimal)reader["Precio"]
                        };
                        lista.Add(oTiquete);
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
                _MyLogControlEventos.ErrorFormat("Error {0}", msg);
                throw;
            }
        }
 
        public int GetTiquetesSold(int idExcursion)
        {
            SqlCommand command = new SqlCommand();
            string msg = "";
            string sql = @"SELECT COUNT(*) FROM Tiquete WHERE IdExcursion = @IdExcursion AND Estado = 1";
            int count = 0;

            try
            {
                command.Parameters.AddWithValue("@IdExcursion", idExcursion);
                command.CommandText = sql;
                command.CommandType = CommandType.Text;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    var result = db.ExecuteNonQuery(command, IsolationLevel.ReadCommitted);
                    count = result != null ? Convert.ToInt32(result) : 0;
                }

                return count;
            }
            catch (SqlException er)
            {
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(MethodBase.GetCurrentMethod(), er, command));
                throw new CustomException(msg.ToSqlServerDetailError(er));
            }
            catch (Exception er)
            {
                msg = msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod());
                _MyLogControlEventos.ErrorFormat("Error {0}", msg);
                throw;
            }
        }

        public Tiquete GetTiqueteById(int pId)
        {

            Tiquete oTiquete = null;
            SqlCommand command = new SqlCommand();
            string msg = "";
            try
            {

                string sql = @" select * from  Tiquete Where IdTiquete = @IdTiquete ";
                command.Parameters.AddWithValue("@IdTiquete", pId);
                command.CommandText = sql;
                command.CommandType = CommandType.Text;


                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    using (IDataReader dr = db.ExecuteReader(command))
                    {

                        while (dr.Read())
                        {
                            oTiquete = new Tiquete();

                            oTiquete.IdTiquete = Convert.ToInt32(dr["IdTiquete"]);
                            oTiquete.IdExcursion = Convert.ToInt32(dr["IdExcursion"]);
                            oTiquete.Estado = Convert.ToBoolean(dr["Estado"]);
                            oTiquete.Precio = Convert.ToDecimal(dr["Precio"]);
                          
                        }
                    }
                }

                return oTiquete;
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
        public Tiquete SaveTiquete(Tiquete pTiquete)
        {
            string msg = "";
            Tiquete oTiquete = null;
            SqlCommand command = new SqlCommand();

            string sql = @"
        DECLARE @NuevoId INT = NEXT VALUE FOR SecuenciaNoTiquete;

        INSERT INTO Tiquete (IdTiquete, IdExcursion, Estado, Precio)
        VALUES (@NuevoId, @IdExcursion, @Estado, @Precio);

        SELECT * FROM Tiquete WHERE IdTiquete = @NuevoId;
    ";

            try
            {
                command.Parameters.AddWithValue("@IdExcursion", pTiquete.IdExcursion);
                command.Parameters.AddWithValue("@Estado", pTiquete.Estado);
                command.Parameters.AddWithValue("@Precio", pTiquete.Precio);
                command.CommandType = CommandType.Text;
                command.CommandText = sql;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    using (IDataReader reader = db.ExecuteReader(command))
                    {
                        if (reader.Read())
                        {
                            oTiquete = new Tiquete
                            {
                                IdTiquete = Convert.ToInt32(reader["IdTiquete"]),
                                IdExcursion = Convert.ToInt32(reader["IdExcursion"]),
                                Estado = Convert.ToBoolean(reader["Estado"]),
                                Precio = Convert.ToDecimal(reader["Precio"])
                            };
                        }
                    }
                }

                return oTiquete;
            }
            catch (SqlException er)
            {
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(MethodBase.GetCurrentMethod(), er, command));
                throw new CustomException(msg.ToSqlServerDetailError(er));
            }
            catch (Exception er)
            {
                msg = msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod());
                _MyLogControlEventos.ErrorFormat("Error {0}", msg);
                throw;
            }
        }


        //public Tiquete SaveTiquete(Tiquete pTiquete)
        //{
        //    string msg = "";
        //    Tiquete oTiquete = null;
        //    SqlCommand command = new SqlCommand();
        //    // Insert
        //    string sql = @"
        //    DECLARE @NuevoId INT = NEXT VALUE FOR SecuenciaNoTiquete;
        //    INSERT INTO Tiquete (IdTiquete, IdExcursion, Estado, Precio)
        //    VALUES (@NuevoId, @IdExcursion, @Estado, @Precio);

        //    SELECT * FROM Tiquete WHERE IdTiquete = @NuevoId;";
        //    /* @"Insert into Tiquete (IdTiquete, IdExcursion, Estado, Precio) values(@IdTiquete,@IdExcursion, @Estado,@Precio)";*/
        //    try
        //    {
        //       // command.Parameters.AddWithValue("@IdTiquete", oTiquete.IdTiquete);
        //        command.Parameters.AddWithValue("@IdExcursion", pTiquete.IdExcursion);
        //        command.Parameters.AddWithValue("@Estado", pTiquete.Estado);
        //        command.Parameters.AddWithValue("@Precio", pTiquete.Precio);
        //        command.CommandType = CommandType.Text;
        //        command.CommandText = sql;

        //        using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
        //        {
        //            var rows = db.ExecuteNonQuery(command, IsolationLevel.ReadCommitted);

        //            // Si devuelve filas quiere decir que se salvo entonces extraerlo
        //            if (rows > 0)
        //                oTiquete = this.GetTiqueteById(pTiquete.IdTiquete);
        //        }

        //        return oTiquete;

        //    }
        //    catch (SqlException er)
        //    {
        //        _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(MethodBase.GetCurrentMethod(), er, command));
        //        throw new CustomException(msg.ToSqlServerDetailError(er));
        //    }
        //    catch (Exception er)
        //    {
        //        msg = msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod());
        //        _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToString());
        //        throw;
        //    }
        //}



    }
}
