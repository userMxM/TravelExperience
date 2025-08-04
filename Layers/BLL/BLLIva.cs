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
using TravelXperience.Util;


namespace TravelXperience.Layers.BLL
{
    public class BLLIva : IBLLIva
    {
        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        private IDALIva _dalIva;

        private bool ValidarIva(Iva pIva, ref string mensaje)
        {
            bool isValid = true;

            if (pIva == null)
            {
                mensaje = "La tienda no puede ser nula";
                return false;
            }

         

            return isValid;
        }

        public Iva SaveIva(Iva pIva)
        {
            _dalIva = new DALIva();
            string mensaje = string.Empty;
            try
            {
                // Validaciones de negocio
                if (!ValidarIva(pIva, ref mensaje))
                {
                    throw new BusinessException(mensaje);
                }

                Iva oIva = null;
                if (_dalIva.GetIvaByFecha(pIva.Fecha) == null)
                    oIva = _dalIva.SaveIva(pIva);
                else
                    oIva = _dalIva.UpdateIva(pIva);
                return oIva;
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

        public Iva GetIvaByFecha(DateTime fecha)
        {
            _dalIva = new DALIva();
            try
            {
                if (fecha == null)
                {
                    throw new BusinessException("La fecha no puede estar vacía.");
                }

                return _dalIva.GetIvaByFecha(fecha);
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

        public List<Iva> GetAllIva()
        {
            _dalIva = new DALIva();
            try
            {
                return _dalIva.GetAllIva();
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

        public bool DeleteIva(DateTime fecha)
        {
            _dalIva = new DALIva();
            try
            {
                if (fecha == null)
                {
                    throw new BusinessException("La fecha no puede estar vacía.");
                }

                // Verificar si la tienda existe antes de eliminarla
                var iva = GetIvaByFecha(fecha);
                if (iva == null)
                {
                    throw new BusinessException("No se encontró la tienda especificada.");
                }

                return _dalIva.DeleteIva(fecha);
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

        public Iva UpdateIva(Iva pIva)
        {
            _dalIva = new DALIva();
            string mensaje = string.Empty;
            try
            {
                // Validaciones de negocio
                if (!ValidarIva(pIva, ref mensaje))
                {
                    throw new BusinessException(mensaje);
                }

                // Verificar si la tienda existe antes de actualizarla
                var ivaExistente = GetIvaByFecha(pIva.Fecha);
                if (ivaExistente == null)
                {
                    throw new BusinessException("No se encontró la tienda especificada para actualizar.");
                }

                return _dalIva.UpdateIva(pIva);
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
