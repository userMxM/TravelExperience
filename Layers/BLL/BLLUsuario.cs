using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Interfaces.BLL;
using TravelXperience.Interfaces.DAL;
using TravelXperience.Layers.DAL;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.BLL
{
    public class BLLUsuario : IBLLUsuario
    {
        public Usuario Login(string pLogin, string pPassword)
        {
            IDALUsuario _DALUsuario = new DALUsuario();
            // Encriptar la contraseña
            string encryptedPassword = Cryptography.EncrypthAES(pPassword);

            return _DALUsuario.Login(pLogin, encryptedPassword);
        }

        public IEnumerable<Usuario> GetAllLogin()
        {
            IDALUsuario _DALUsuario = new DALUsuario();
            return _DALUsuario.GetAllLogin();
        }

        public Usuario SaveUsuario(Usuario pUsuario)
        {
            IDALUsuario _DALUsuario = new DALUsuario();
            string mensaje = "";
            Usuario oUsuario = null;

            if (!IsValidPassword(pUsuario.Contrasena, ref mensaje))
            {
                throw new Exception(mensaje);
            }

            // Encriptar la contraseña
            pUsuario.Contrasena = Cryptography.EncrypthAES(pUsuario.Contrasena);

            if (_DALUsuario.GetUsuarioById(pUsuario.NombreUsuario) != null)
                oUsuario = _DALUsuario.UpdateUsuario(pUsuario);
            else
                oUsuario = _DALUsuario.SaveUsuario(pUsuario);

            return oUsuario;
        }

        public Usuario GetUsuarioById(string pLogin)
        {
            IDALUsuario _DALUsuario = new DALUsuario();
            return _DALUsuario.GetUsuarioById(pLogin);
        }

        public bool DeleteUsuario(string pLogin)
        {
            IDALUsuario _DALUsuario = new DALUsuario();
            return _DALUsuario.DeleteUsuario(pLogin);
        }

        private bool IsValidPassword(string pPassword, ref string pMensaje)
        {
            if (pPassword.Trim().Length <= 6)
            {
                pMensaje = "La contraseña debe ser mayor o igual a 6 caracteres";
                return false;
            }

            if (pPassword.Trim().Length > 10)
            {
                pMensaje = "La contraseña debe ser mayor o igual a 6 caracteres y menor o igual a 10";
                return false;
            }

            return true;
        }
    }
}
