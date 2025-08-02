using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.DAL.Apis
{
    public class NacionalApi
    {
        private HttpClient Cliente = new HttpClient();

        public async Task<Nacional> ObtenerNacional(string Identificacion)
        {
            try
            {
                HttpResponseMessage respuesta = await Cliente.GetAsync($"https://api.hacienda.go.cr/fe/ae?identificacion={Identificacion}");
                respuesta.EnsureSuccessStatusCode();
                string respuestaJson = await respuesta.Content.ReadAsStringAsync();
                Nacional application = JsonSerializer.Deserialize<Nacional>(respuestaJson);
                return application;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener la aplicación", ex);
            }
        }
    }
}
