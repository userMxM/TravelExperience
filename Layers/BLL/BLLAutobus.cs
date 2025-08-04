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
    public class BLLAutobus : IBLLAutobus
    {

        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        private IDALAutobus _dalAutobus;

        private bool ValidarAutobus(Autobus pAutobus, ref string mensaje)
        {
            bool isValid = true;

            if (pAutobus == null)
            {
                mensaje = "La tienda no puede ser nula";
                return false;
            }

            if (string.IsNullOrEmpty(pAutobus.Descripcion))
            {
                isValid = false;
                mensaje += "La cédula jurídica de la tienda es requerida.\n";
            }

            return isValid;
        }

        public Autobus SaveAutobus(Autobus pAutobus)
        {
            _dalAutobus = new DALAutobus();
            string mensaje = string.Empty;
            try
            {
                // Validaciones de negocio
                if (!ValidarAutobus(pAutobus, ref mensaje))
                {
                    throw new BusinessException(mensaje);
                }

                Autobus oAutobus = null;
                if (_dalAutobus.GetAutobusByPlaca(pAutobus.IdAutobus) == null)
                    oAutobus = _dalAutobus.SaveAutobus(pAutobus);
                else
                    oAutobus = _dalAutobus.UpdateAutobus(pAutobus);
                return oAutobus;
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

        public Autobus GetAutobusByPlaca(int placa)
        {
            _dalAutobus = new DALAutobus();
            try
            {
                if (placa == 0)
                {
                    throw new BusinessException("La cédula jurídica de la tienda no puede estar vacía.");
                }

                return _dalAutobus.GetAutobusByPlaca(placa);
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

        public List<Autobus> GetAllAutobus()
        {
            _dalAutobus = new DALAutobus();
            try
            {
                return _dalAutobus.GetAllAutobus();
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

        public bool DeleteAutobus(int placa)
        {
            _dalAutobus = new DALAutobus();
            try
            {
                if (placa == 0)
                {
                    throw new BusinessException("La cédula jurídica de la tienda no puede estar vacía.");
                }

                // Verificar si la tienda existe antes de eliminarla
                var tienda = GetAutobusByPlaca(placa);
                if (tienda == null)
                {
                    throw new BusinessException("No se encontró la tienda especificada.");
                }

                return _dalAutobus.DeleteAutobus(placa);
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

        public Autobus UpdateAutobus(Autobus pAutobus)
        {
            _dalAutobus = new DALAutobus();
            string mensaje = string.Empty;
            try
            {
                // Validaciones de negocio
                if (!ValidarAutobus(pAutobus, ref mensaje))
                {
                    throw new BusinessException(mensaje);
                }

                // Verificar si la tienda existe antes de actualizarla
                var tiendaExistente = GetAutobusByPlaca(pAutobus.IdAutobus);
                if (tiendaExistente == null)
                {
                    throw new BusinessException("No se encontró la tienda especificada para actualizar.");
                }

                return _dalAutobus.UpdateAutobus(pAutobus);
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
