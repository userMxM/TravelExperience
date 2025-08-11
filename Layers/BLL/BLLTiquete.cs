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
    public class BLLTiquete : IBLLTiquete
    {
 
            private static readonly ILog _MyLogControlEventos = LogManager.GetLogger("MyControlEventos");
            private IDALTiquete _dalTiquete;

            private bool ValidarTiquete(Tiquete pTiquete, ref string mensaje)
            {
                bool isValid = true;

                if (pTiquete == null)
                {
                    mensaje = "El tiquete no puede ser nulo";
                    return false;
                }

                if (pTiquete.IdExcursion <= 0)
                {
                    mensaje = "Debe especificar una excursión válida";
                    isValid = false;
                }

                if (pTiquete.Precio <= 0)
                {
                    mensaje = "El precio debe ser mayor que cero";
                    isValid = false;
                }

                return isValid;
            }

            public List<Tiquete> GetTiquetesByExcursion(int idExcursion)
            {
                _dalTiquete = new DALTiquete();
                try
                {
                    if (idExcursion <= 0)
                    {
                        throw new BusinessException("El ID de excursión debe ser mayor que cero");
                    }

                    return _dalTiquete.GetTiquetesByExcursion(idExcursion);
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

            public int GetTiquetesSold(int idExcursion)
            {
                _dalTiquete = new DALTiquete();
                try
                {
                    if (idExcursion <= 0)
                    {
                        throw new BusinessException("El ID de excursión debe ser mayor que cero");
                    }

                    return _dalTiquete.GetTiquetesSold(idExcursion);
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

            public Tiquete GetTiqueteById(int pId)
            {
                _dalTiquete = new DALTiquete();
                try
                {
                    if (pId <= 0)
                    {
                        throw new BusinessException("El ID del tiquete debe ser mayor que cero");
                    }

                    return _dalTiquete.GetTiqueteById(pId);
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

            public Tiquete SaveTiquete(Tiquete pTiquete)
            {
                _dalTiquete = new DALTiquete();
                string mensaje = string.Empty;
                try
                {
                    // Validaciones de negocio
                    if (!ValidarTiquete(pTiquete, ref mensaje))
                    {
                        throw new BusinessException(mensaje);
                    }

                    // Verificar si el tiquete ya existe
                    var tiqueteExistente = _dalTiquete.GetTiqueteById(pTiquete.IdTiquete);
                    if (tiqueteExistente != null)
                    {
                        throw new BusinessException("El tiquete ya existe");
                    }

                    return _dalTiquete.SaveTiquete(pTiquete);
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
