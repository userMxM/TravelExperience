using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Interfaces.BLL
{
    public interface IBLLUsuario
    {
        Usuario Login(string pLogin, string pPassword);
        IEnumerable<Usuario> GetAllLogin();
        Usuario GetUsuarioById(string pLogin);
        Usuario SaveUsuario(Usuario pUsuario);
        bool DeleteUsuario(string pLogin);
    }
}
