using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using log4net;
using TravelXperience.Interfaces.BLL;
using TravelXperience.Interfaces.DAL;
using TravelXperience.Layers.DAL;
using TravelXperience.Layers.DAL.Apis;
using TravelXperience.Layers.Entities;
using TravelXperience.Layers.Entities.DTO;
using TravelXperience.Util;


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

        private readonly NacionalApi _nacionalApi = new NacionalApi();
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<Cliente> ProcesarCliente(string identificacion)
        {
            Nacional nacional = await _nacionalApi.ObtenerNacional(identificacion);

            if (nacional != null)
            {
                return await ProcesarClienteNacional(identificacion);
            }
            else
            {
                if (!ValidarPasaporte(identificacion))
                    throw new ArgumentException("El número de pasaporte no tiene un formato válido. Ej: A123456");

                // Datos deben venir del formulario en UI para extranjeros
                return new Cliente
                {
                    Identificacion = identificacion,
                    // Nombres, Apellidos, etc. deben ser asignados desde la UI
                };
            }
        }

        private async Task<Cliente> ProcesarClienteNacional(string cedula)
        {
            Nacional nacional = await _nacionalApi.ObtenerNacional(cedula);

            if (nacional == null)
                throw new Exception("No se encontró información para esta cédula.");

            var nombreSeparado = SepararNombre(nacional.nombre);

            return new Cliente
            {
                Identificacion = cedula,
                Nombre = nombreSeparado.Nombres,
                Apellido1 = nombreSeparado.Apellido1,
                Apellido2 = nombreSeparado.Apellido2
                // Los demás datos como sexo, correo, etc., se completan en la UI
            };
        }

        private NombreCompleto SepararNombre(string nombreCompleto)
        {
            string[] partes = nombreCompleto.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var resultado = new NombreCompleto();

            switch (partes.Length)
            {
                case 3:
                    resultado.Nombres = partes[0];
                    resultado.Apellido1 = partes[1];
                    resultado.Apellido2 = partes[2];
                    break;

                case 4:
                    resultado.Nombres = $"{partes[0]} {partes[1]}";
                    resultado.Apellido1 = partes[2];
                    resultado.Apellido2 = partes[3];
                    break;

                default:
                    throw new ArgumentException("El formato del nombre no es válido. Debe tener 3 o 4 palabras.");
            }

            return resultado;
        }

        public bool ValidarPasaporte(string pasaporte)
        {
            return Regex.IsMatch(pasaporte, @"^[A-Z][0-9]{6}$", RegexOptions.IgnoreCase);
        }

        //public async Task<List<string>> ObtenerProvincias()
        //{
        //    try
        //    {
        //        string url = "https://raw.githubusercontent.com/lateraluz/Datos/master/provincias.json";
        //        string json = await _httpClient.GetStringAsync(url);

        //        List<ProvinciaDTO> provincias = JsonSerializer.Deserialize<List<ProvinciaDTO>>(json);
        //        List<string> nombres = new List<string>();

        //        foreach (var provincia in provincias)
        //            nombres.Add(provincia.nombre);

        //        return nombres;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error al obtener provincias: " + ex.Message);
        //    }
        //}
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

        public List<Cliente> GetClienteByFliter(string pDescripcion)
        {
            DALCliente _DAL = new DALCliente();
            return _DAL.GetClienteByFliter(pDescripcion);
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
