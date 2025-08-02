using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TravelXperience.Layers.BLL;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.DAL.Apis
{
    public class ProvinciaApi
    {
        private HttpClient Cliente = new HttpClient();

        public async Task<List<Provincia>> ObtenerTodasLasProvincias()
        {
            try
            {
                BLLProvincia provincias = new BLLProvincia();
                HttpResponseMessage respuesta = await Cliente.GetAsync("https://raw.githubusercontent.com/lateraluz/Datos/master/provincias.json");
                respuesta.EnsureSuccessStatusCode();
                string respuestaJson = await respuesta.Content.ReadAsStringAsync();
                provincias.Provincias = JsonSerializer.Deserialize<List<Provincia>>(respuestaJson);
                return provincias.Provincias;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener las provincias", ex);
            }
        }

    }
}
