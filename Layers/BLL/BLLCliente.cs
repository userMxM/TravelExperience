using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using TravelXperience.Interfaces.BLL;
using TravelXperience.Interfaces.DAL;
using TravelXperience.Layers.DAL;
using TravelXperience.Layers.Entities;
using Wild_Rider.Util;

namespace TravelXperience.Layers.BLL
{
    public class BLLCliente : IBLLCliente
    {
        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        private IDALCliente _dalCliente;

        private bool ValidarCliente(Cliente pCliente, ref string mensaje)
        {
            bool isValid = true;

            if (pCliente == null)
            {
                mensaje = "El cliente no puede ser nulo";
                return false;
            }

            if (string.IsNullOrEmpty(pCliente.Identificacion))
            {
                isValid = false;
                mensaje += "La identificación del cliente es requerida.\n";
            }

            if (string.IsNullOrEmpty(pCliente.Nombre))
            {
                isValid = false;
                mensaje += "El nombre del cliente es requerido.\n";
            }

            if (string.IsNullOrEmpty(pCliente.Apellido1))
            {
                isValid = false;
                mensaje += "Los apellidos del cliente son requeridos.\n";
            }

            if (pCliente.Sexo != 'M' && pCliente.Sexo != 'F')
            {
                isValid = false;
                mensaje += "El género del cliente debe ser 'M' o 'F'.\n";
            }

            if (string.IsNullOrEmpty(pCliente.Correo))
            {
                isValid = false;
                mensaje += "El correo electrónico del cliente es requerido.\n";
            }

            return isValid;
        }

        public Cliente SaveCliente(Cliente pCliente)
        {
            _dalCliente = new DALCliente();
            string mensaje = string.Empty;
            try
            {
                Cliente oCliente = null;
                if (_dalCliente.GetClienteByIdentificacion(pCliente.Identificacion) == null)
                    oCliente = _dalCliente.SaveCliente(pCliente);
                else
                    oCliente = _dalCliente.UpdateCliente(pCliente);
                return oCliente;
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception er)
            {
                string msg = $"Error en {MethodBase.GetCurrentMethod().Name}: {er.Message}";
                _MyLogControlEventos.Error(msg, er);
                throw;
            }
        }

        public Cliente GetClienteByIdentificacion(string identificacion)
        {
            _dalCliente = new DALCliente();
            try
            {
                if (string.IsNullOrEmpty(identificacion))
                {
                    throw new BusinessException("La identificación del cliente no puede estar vacía.");
                }

                return _dalCliente.GetClienteByIdentificacion(identificacion);
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception er)
            {
                string msg = $"Error en {MethodBase.GetCurrentMethod().Name}: {er.Message}";
                _MyLogControlEventos.Error(msg, er);
                throw;
            }
        }

        public List<Cliente> GetAllClientes()
        {
            _dalCliente = new DALCliente();
            try
            {
                return _dalCliente.GetAllClientes();
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception er)
            {
                string msg = $"Error en {MethodBase.GetCurrentMethod().Name}: {er.Message}";
                _MyLogControlEventos.Error(msg, er);
                throw;
            }
        }

        public bool DeleteCliente(string identificacion)
        {
            _dalCliente = new DALCliente();
            try
            {
                if (string.IsNullOrEmpty(identificacion))
                {
                    throw new BusinessException("La identificación del cliente no puede estar vacía.");
                }

                // Verificar si el cliente existe antes de eliminarlo
                var cliente = GetClienteByIdentificacion(identificacion);
                if (cliente == null)
                {
                    throw new BusinessException("No se encontró el cliente especificado.");
                }

                return _dalCliente.DeleteCliente(identificacion);
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception er)
            {
                string msg = $"Error en {MethodBase.GetCurrentMethod().Name}: {er.Message}";
                _MyLogControlEventos.Error(msg, er);
                throw;
            }
        }

        public Cliente UpdateCliente(Cliente pCliente)
        {
            _dalCliente = new DALCliente();
            string mensaje = string.Empty;
            try
            {
                // Validaciones de negocio
                if (!ValidarCliente(pCliente, ref mensaje))
                {
                    throw new BusinessException(mensaje);
                }

                // Verificar si el cliente existe antes de actualizarlo
                var clienteExistente = GetClienteByIdentificacion(pCliente.Identificacion);
                if (clienteExistente == null)
                {
                    throw new BusinessException("No se encontró el cliente especificado para actualizar.");
                }

                return _dalCliente.UpdateCliente(pCliente);
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception er)
            {
                string msg = $"Error en {MethodBase.GetCurrentMethod().Name}: {er.Message}";
                _MyLogControlEventos.Error(msg, er);
                throw;
            }
        }
    }
}
