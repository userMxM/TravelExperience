using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using TravelXperience.Layers.Entities;
using TravelXperience.Interfaces.DAL;
using TravelXperience.Extensions;

namespace TravelXperience.Layers.DAL
{
    public class DALUsuario : IDALUsuario
    {
        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");

        public Usuario SaveUsuario(Usuario pUsuario)
        {
            string msg = "";
            SqlCommand command = new SqlCommand();
            Usuario oUsuario = null;
            string sql = @"INSERT INTO Usuario (NombreUsuario, IdRol, Contrasena, Nombre, Estado, Apellidos, Correo)
                       VALUES (@NombreUsuario, @IdRol, @Contrasena, @Nombre, @Estado, @Apellidos, @Correo)";
            double row = 0;

            try
            {
                command.Parameters.AddWithValue("@NombreUsuario", pUsuario.NombreUsuario);
                command.Parameters.AddWithValue("@IdRol", pUsuario.IdRol);
                command.Parameters.AddWithValue("@Contrasena", pUsuario.Contrasena);
                command.Parameters.AddWithValue("@Nombre", pUsuario.Nombre);
                command.Parameters.AddWithValue("@Estado", pUsuario.Estado);
                command.Parameters.AddWithValue("@Apellidos", pUsuario.Apellidos);
                command.Parameters.AddWithValue("@Correo", pUsuario.Correo);
                command.CommandText = sql;
                command.CommandType = CommandType.Text;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    row = db.ExecuteNonQuery(command, IsolationLevel.ReadCommitted);
                }

                if (row > 0)
                    oUsuario = GetUsuarioById(pUsuario.NombreUsuario);

                return oUsuario;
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

        public Usuario UpdateUsuario(Usuario pUsuario)
        {
            SqlCommand command = new SqlCommand();
            Usuario oUsuario = null;
            string sql = @"UPDATE Usuario SET IdRol = @IdRol, Contrasena = @Contrasena, Nombre = @Nombre, 
                        Estado = @Estado, Apellidos = @Apellidos, Correo = @Correo 
                        WHERE NombreUsuario = @NombreUsuario";
            double row = 0;
            string msg = "";

            try
            {
                command.Parameters.AddWithValue("@NombreUsuario", pUsuario.NombreUsuario);
                command.Parameters.AddWithValue("@IdRol", pUsuario.IdRol);
                command.Parameters.AddWithValue("@Contrasena", pUsuario.Contrasena);
                command.Parameters.AddWithValue("@Nombre", pUsuario.Nombre);
                command.Parameters.AddWithValue("@Estado", pUsuario.Estado);
                command.Parameters.AddWithValue("@Apellidos", pUsuario.Apellidos);
                command.Parameters.AddWithValue("@Correo",pUsuario.Correo);
                command.CommandText = sql;
                command.CommandType = CommandType.Text;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    row = db.ExecuteNonQuery(command, IsolationLevel.ReadCommitted);
                }

                if (row > 0)
                    oUsuario = GetUsuarioById(pUsuario.NombreUsuario);

                return oUsuario;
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



        public Usuario Login(string pLogin, string pPassword)
        {
            SqlCommand command = new SqlCommand();
            IDataReader reader = null;
            Usuario oUsuario = null;
            string msg = "";

            try
            {
                command.CommandText = @"SELECT * FROM Usuario WITH (ROWLOCK) 
                                    WHERE NombreUsuario = @pNombreUsuario AND Contrasena = @pContrasena";
                command.Parameters.AddWithValue("@pNombreUsuario", pLogin);
                command.Parameters.AddWithValue("@pContrasena", pPassword);
                command.CommandType = CommandType.Text;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    reader = db.ExecuteReader(command);
                    while (reader.Read())
                    {
                        oUsuario = new Usuario
                        {
                            NombreUsuario = reader["NombreUsuario"].ToString(),
                            IdRol = int.Parse(reader["IdRol"].ToString()),
                            Contrasena = reader["Contrasena"].ToString(),
                            Nombre = reader["Nombre"].ToString(),
                            Estado = bool.Parse(reader["Estado"].ToString()),
                            Apellidos = reader["Apellidos"].ToString(),
                            Correo = reader["Correo"].ToString()
                        };
                    }
                }

                return oUsuario;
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

        public Usuario GetUsuarioById(string pLogin)
        {
            SqlCommand command = new SqlCommand();
            IDataReader reader = null;
            Usuario oUsuario = null;
            string msg = "";

            try
            {
                command.CommandText = @"SELECT * FROM Usuario WITH (ROWLOCK) WHERE NombreUsuario = @NombreUsuario";
                command.Parameters.AddWithValue("@NombreUsuario", pLogin);
                command.CommandType = CommandType.Text;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    reader = db.ExecuteReader(command);
                    while (reader.Read())
                    {
                        oUsuario = new Usuario
                        {
                            NombreUsuario = reader["NombreUsuario"].ToString(),
                            IdRol = int.Parse(reader["IdRol"].ToString()),
                            Contrasena = reader["Contrasena"].ToString(),
                            Nombre = reader["Nombre"].ToString(),
                            Estado = bool.Parse(reader["Estado"].ToString()),
                            Apellidos = reader["Apellidos"].ToString(),
                            Correo = reader["Correo"].ToString()
                        };
                    }
                }

                return oUsuario;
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

        public IEnumerable<Usuario> GetAllLogin()
        {
            string msg = "";
            SqlCommand command = new SqlCommand();
            IDataReader reader = null;
            Usuario oUsuario = null;
            IList<Usuario> lista = new List<Usuario>();

            try
            {
                command.CommandText = @"SELECT * FROM Usuario WITH (ROWLOCK)";
                command.CommandType = CommandType.Text;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    reader = db.ExecuteReader(command);
                    while (reader.Read())
                    {
                        oUsuario = new Usuario
                        {
                            NombreUsuario = reader["NombreUsuario"].ToString(),
                            IdRol = int.Parse(reader["IdRol"].ToString()),
                            Contrasena = reader["Contrasena"].ToString(),
                            Nombre = reader["Nombre"].ToString(),
                            Estado = bool.Parse(reader["Estado"].ToString()),
                            Apellidos = reader["Apellidos"].ToString(),
                            Correo = reader["Correo"].ToString()
                        };
                        lista.Add(oUsuario);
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

        public bool DeleteUsuario(string pLogin)
        {
            SqlCommand command = new SqlCommand();
            string msg = "";
            string sql = @"DELETE FROM Usuario WHERE NombreUsuario = @NombreUsuario";
            double row = 0;

            try
            {
                command.Parameters.AddWithValue("@NombreUsuario", pLogin);
                command.CommandText = sql;
                command.CommandType = CommandType.Text;

                using (IDataBase db = FactoryDatabase.CreateDataBase(FactoryConexion.CreateConnection()))
                {
                    row = db.ExecuteNonQuery(command, IsolationLevel.ReadCommitted);
                }

                return row > 0;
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
    }
}

