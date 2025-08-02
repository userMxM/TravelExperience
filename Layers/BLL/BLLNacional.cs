using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelXperience.Layers.DAL.Apis;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.BLL
{
    public class BLLNacional
    {
        //private readonly NacionalApi _nacionalApi;

        //public BLLNacional()
        //{
        //    _nacionalApi = new NacionalApi();
        //}

        //// Método para obtener y procesar la información del contribuyente
        //public async Task<NombreCompleto> ObtenerYProcesarNacional(string identificacion)
        //{
        //    try
        //    {
        //        // Obtener datos de la API
        //        Nacional nacional = await _nacionalApi.ObtenerNacional(identificacion);

        //        // Verificar que se obtuvo un resultado
        //        if (nacional == null)
        //        {
        //            throw new Exception("No se encontró información para la identificación proporcionada");
        //        }

        //        // Procesar el nombre
        //        return SepararNombre(nacional.nombre);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Error en el proceso de obtención y separación del nombre: {ex.Message}", ex);
        //    }
        //}

        //// Método para separar el nombre
        //private NombreCompleto SepararNombre(string nombreCompleto)
        //{
        //    try
        //    {
        //        string[] partes = nombreCompleto.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        //        var resultado = new NombreCompleto();

        //        switch (partes.Length)
        //        {
        //            case 3:
        //                resultado.Nombres = partes[0];
        //                resultado.Apellidos = $"{partes[1]} {partes[2]}";
        //                break;

        //            case 4:
        //                resultado.Nombres = $"{partes[0]} {partes[1]}";
        //                resultado.Apellidos = $"{partes[2]} {partes[3]}";
        //                break;

        //            default:
        //                throw new ArgumentException("El formato del nombre no es válido. Debe tener 3 o 4 palabras.");
        //        }

        //        return resultado;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Error al procesar el nombre: {ex.Message}", ex);
        //    }
        //}
    }
}
