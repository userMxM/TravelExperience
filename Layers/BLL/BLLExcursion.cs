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
using TravelXperience.Layers.Entities.DTO;
using TravelXperience.Util;


namespace TravelXperience.Layers.BLL
{
    public class BLLExcursion : IBLLExcursion
    {
        private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
        private IDALExcursion _dalExcursion;

        private bool ValidarExcursion(Excursion pExcursion, ref string mensaje)
        {
            bool isValid = true;

            if (pExcursion == null)
            {
                mensaje = "La tienda no puede ser nula";
                return false;
            }

            if (string.IsNullOrEmpty(pExcursion.Descripcion))
            {
                isValid = false;
                mensaje += "La cédula jurídica de la tienda es requerida.\n";
            }

            return isValid;
        }

        public Excursion SaveExcursion(Excursion pExcursion)
        {
            _dalExcursion = new DALExcursion();
            string mensaje = string.Empty;
            try
            {
                // Validaciones de negocio
                if (!ValidarExcursion(pExcursion, ref mensaje))
                {
                    throw new BusinessException(mensaje);
                }

                Excursion oExcursion = null;
                if (_dalExcursion.GetExcursionByIdentificacion(pExcursion.IdExcursion) == null)
                    oExcursion = _dalExcursion.SaveExcursion(pExcursion);
                else
                    oExcursion = _dalExcursion.UpdateExcursion(pExcursion);
                return oExcursion;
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

        public Excursion GetExcursionByIdentificacion(int id)
        {
            _dalExcursion = new DALExcursion();
            try
            {
                if (id == 0)
                {
                    throw new BusinessException("La cédula jurídica de la tienda no puede estar vacía.");
                }

                return _dalExcursion.GetExcursionByIdentificacion(id);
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

        public List<Excursion> GetAllExcursiones()
        {
            _dalExcursion = new DALExcursion();
            try
            {
                return _dalExcursion.GetAllExcursiones();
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

        public bool DeleteExcursion(int id)
        {
            _dalExcursion = new DALExcursion();
            try
            {
                if (id == 0)
                {
                    throw new BusinessException("La cédula jurídica de la tienda no puede estar vacía.");
                }

                // Verificar si la tienda existe antes de eliminarla
                var excursion = GetExcursionByIdentificacion(id);
                if (excursion == null)
                {
                    throw new BusinessException("No se encontró la tienda especificada.");
                }

                return _dalExcursion.DeleteExcursion(id);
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
        public List<ExcursionDTO> GetExcursionByFilter(string pDescripcion)
        {
            try
            {
                IDALExcursion _IDALExcursion = new DALExcursion();
                return _IDALExcursion.GetExcursionByFilter(pDescripcion);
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

        public Excursion UpdateExcursion(Excursion pExcursion)
        {
            _dalExcursion = new DALExcursion();
            string mensaje = string.Empty;
            try
            {
                // Validaciones de negocio
                if (!ValidarExcursion(pExcursion, ref mensaje))
                {
                    throw new BusinessException(mensaje);
                }

                // Verificar si la tienda existe antes de actualizarla
                var excursionExistente = GetExcursionByIdentificacion(pExcursion.IdExcursion);
                if (excursionExistente == null)
                {
                    throw new BusinessException("No se encontró la tienda especificada para actualizar.");
                }

                return _dalExcursion.UpdateExcursion(pExcursion);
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

        public Excursion AvabilitySeat(int pId, double pCantidadSolicitada)
        {
            IDALExcursion _IDALExcursion = new DALExcursion();
            Excursion oExcursion = _IDALExcursion.GetExcursionByIdentificacion(pId);

            if (oExcursion == null)
            {
                throw new Exception($"El código {pId} no existe!");
            }

            if (oExcursion.CantidadAsientos < pCantidadSolicitada)
                throw new Exception($"No hay cantidad suficiente en inventario para el producto {oExcursion.IdExcursion} {oExcursion.Descripcion}, cantidad disponible: {oExcursion.CantidadAsientos}");
            else
                return oExcursion;
        }

    }
}
