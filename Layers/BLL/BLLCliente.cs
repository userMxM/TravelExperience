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

        /// <summary>
        /// Valida que un objeto Cliente cumpla con todas las reglas de negocio requeridas.
        /// </summary>
        /// <param name="pCliente">Objeto Cliente a validar</param>
        /// <param name="mensaje">Mensaje de salida que describe los errores de validación encontrados</param>
        /// <returns>True si el cliente es válido, False en caso contrario</returns>
        /// <remarks>
        /// Las validaciones incluyen:
        /// - Cliente no nulo
        /// - Identificación requerida
        /// - Nombre requerido
        /// - Primer apellido requerido
        /// - Sexo válido ('M' o 'F')
        /// - Correo electrónico requerido
        /// </remarks>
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

        /// <summary>
        /// Procesa un cliente según su tipo de identificación (cédula nacional o pasaporte).
        /// </summary>
        /// <param name="identificacion">Número de identificación (cédula o pasaporte)</param>
        /// <returns>Objeto Cliente con los datos procesados</returns>
        /// <exception cref="ArgumentException">Se lanza cuando el formato del pasaporte no es válido</exception>
        /// <exception cref="Exception">Se lanza cuando no se encuentra información para la cédula</exception>
        /// <remarks>
        /// Para nacionales: Obtiene datos automáticamente de la API
        /// Para extranjeros: Crea un cliente básico que debe ser completado en la UI
        /// </remarks>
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

        /// <summary>
        /// Procesa un cliente nacional obteniendo sus datos de la API correspondiente.
        /// </summary>
        /// <param name="cedula">Número de cédula del cliente nacional</param>
        /// <returns>Objeto Cliente con datos obtenidos de la API</returns>
        /// <exception cref="Exception">Se lanza cuando no se encuentra información para la cédula</exception>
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

        /// <summary>
        /// Separa un nombre completo en sus componentes individuales (nombres, apellido1, apellido2).
        /// </summary>
        /// <param name="nombreCompleto">Nombre completo a separar</param>
        /// <returns>Objeto NombreCompleto con los componentes separados</returns>
        /// <exception cref="ArgumentException">Se lanza cuando el formato del nombre no es válido</exception>
        /// <remarks>
        /// Soporta dos formatos:
        /// - 3 palabras: [Nombre] [Apellido1] [Apellido2]
        /// - 4 palabras: [Nombre1] [Nombre2] [Apellido1] [Apellido2]
        /// </remarks>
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
        /// <summary>
        /// Valida el formato de un número de pasaporte.
        /// </summary>
        /// <param name="pasaporte">Número de pasaporte a validar</param>
        /// <returns>True si el formato es válido, False en caso contrario</returns>
        /// <remarks>
        /// Formato esperado: Una letra seguida de 6 dígitos (ej: A123456, B987654)
        /// La validación es case-insensitive.
        /// </remarks>
        public bool ValidarPasaporte(string pasaporte)
        {
            return Regex.IsMatch(pasaporte, @"^[A-Z][0-9]{6}$", RegexOptions.IgnoreCase);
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
