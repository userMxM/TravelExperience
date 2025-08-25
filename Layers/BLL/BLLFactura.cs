using System;
using System.Collections.Generic;
using System.Linq;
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
    public class BLLFactura : IBLLFactura
    {
        private readonly IDALFactura _dalFactura = new DALFactura();
        private static readonly ILog _logger = LogManager.GetLogger(typeof(BLLFactura));


        public EncabezadoFactura SaveFactura(EncabezadoFactura encabezado)
        {
            try
            {

                // Calcular impuestos y totales
                CalcularTotalesEImpuestos(encabezado._ListaFacturaDetalle);

                return _dalFactura.SaveFactura(encabezado, encabezado._ListaFacturaDetalle);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error al guardar factura: {ex.Message}", ex);
                throw new BusinessException("Error al procesar la factura", ex);
            }
        }
        /// <summary>
        /// Obtiene el siguiente número de factura
        /// </summary>
        /// <returns>El número de factura</returns>
        /// <exception cref="BusinessException"></exception>
        public int GetNextNumeroFactura()
        {
            try
            {
                return _dalFactura.GetNextNumeroFactura();
            }
            catch (Exception ex)
            {
                _logger.Error($"Error al obtener siguiente número de factura: {ex.Message}", ex);
                throw new BusinessException("Error al obtener número de factura", ex);
            }
        }
        /// <summary>
        /// Obtiene el número actual de factura
        /// </summary>
        /// <returns>El número de factura</returns>
        /// <exception cref="BusinessException"></exception>
        public int GetCurrentNumeroFactura()
        {

            try
            {
                return _dalFactura.GetCurrentNumeroFactura();
            }
            catch (Exception ex)
            {
                _logger.Error($"Error al obtener siguiente número de factura: {ex.Message}", ex);
                throw new BusinessException("Error al obtener número de factura", ex);
            }
        }
        public EncabezadoFactura GetFactura(int idFactura)
        {
            try
            {
                var factura = _dalFactura.GetFactura(idFactura);
                if (factura == null)
                {
                    throw new BusinessException($"No se encontró la factura con ID {idFactura}");
                }
                return factura;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error al obtener factura: {ex.Message}", ex);
                throw new BusinessException("Error al recuperar la factura", ex);
            }
        }
        public async Task<IEnumerable<VentasDTO>> GetTotalVentasXFecha(DateTime pFechaInicial, DateTime pFechaFinal)
        {
            DALFactura dalFactura = new DALFactura();
            return await dalFactura.GetTotalVentasXFecha(pFechaInicial, pFechaFinal);
        }
        private void ValidateFactura(EncabezadoFactura encabezado, List<DetalleFactura> detalles)
        {
            if (encabezado == null)
                throw new BusinessException("El encabezado de la factura es requerido");

            if (detalles == null || !detalles.Any())
                throw new BusinessException("La factura debe contener al menos un detalle");

            //if (encabezado.IdCliente <= 0)
            //    throw new BusinessException("La identificación del cliente es requerida");

            //if (encabezado.IdUsuario <= 0)
            //    throw new BusinessException("El vendedor es requerido");

            // Validación básica de detalles
            foreach (var detalle in detalles)
            {
                if (detalle.CantidadPersonas <= 0)
                    throw new BusinessException($"La cantidad debe ser mayor a 0 para el producto {detalle.IdTiquete}");

                if (detalle.Precio <= 0)
                    throw new BusinessException($"El precio debe ser mayor a 0 para el producto {detalle.IdTiquete}");
            }
        }

        private void ValidateTarjeta(EncabezadoFactura encabezado)
        {
            if (encabezado.IdTipoPago > 0)
            {
                if (string.IsNullOrEmpty(encabezado.NumeroPago))
                    throw new BusinessException("El número de tarjeta es requerido para pagos con tarjeta");

                if (!ValidarTarjeta(encabezado.NumeroPago))
                    throw new BusinessException("El número de tarjeta no es válido");
            }
        }

        private void EncryptTarjeta(EncabezadoFactura encabezado)
        {
            // Verificar si la tarjeta tiene un tipo válido y un número asociado.
            if (encabezado.IdTipoPago > 0 && !string.IsNullOrEmpty(encabezado.NumeroPago))
            {
                // Obtener el número completo de la tarjeta.
                string numeroTarjeta = encabezado.NumeroPago;

                // Calcular la longitud de los asteriscos y obtener los últimos 4 dígitos.
                int longitudAsteriscos = numeroTarjeta.Length - 4;
                string numeroEnmascarado = new string('*', longitudAsteriscos) + numeroTarjeta.Substring(numeroTarjeta.Length - 4);

                // Asignar el número enmascarado al encabezado.
                encabezado.NumeroPago = numeroEnmascarado;
            }
        }



        private void ValidateFechas(DateTime fechaInicio, DateTime fechaFin)
        {
            if (fechaInicio > fechaFin)
                throw new BusinessException("La fecha inicial no puede ser mayor que la fecha final");

            if (fechaFin > DateTime.Now)
                throw new BusinessException("La fecha final no puede ser mayor que la fecha actual");
        }

        private void CalcularTotalesEImpuestos(List<DetalleFactura> detalles)
        {
            foreach (var detalle in detalles)
            {
                //  convertir CantidadPersonas a decimal para evitar problemas de tipo
                detalle.Impuesto = Math.Round(detalle.Precio * (decimal)detalle.CantidadPersonas * 0.13m, 2);
            }
        }


        private bool ValidarTarjeta(string numeroTarjeta)
        {
            // Implementar algoritmo de validación de tarjeta (por ejemplo, Luhn)
            if (string.IsNullOrEmpty(numeroTarjeta) || numeroTarjeta.Length < 13 || numeroTarjeta.Length > 16)
                return ValidarNoTarjeta.ValidateCardNumber(numeroTarjeta);

            return numeroTarjeta.All(char.IsDigit);
        }

    }
}
