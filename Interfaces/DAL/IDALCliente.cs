using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Interfaces.DAL
{
    public interface IDALCliente
    {
        Cliente SaveCliente(Cliente pCliente);
        Cliente GetClienteByIdentificacion(string identificacion);
        List<Cliente> GetAllClientes();
        bool DeleteCliente(string identificacion);
        Cliente UpdateCliente(Cliente pCliente);

        List<Cliente> GetClienteByFliter(string pDescripcion);
    }
}
