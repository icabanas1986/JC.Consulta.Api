using JC.Consulta.Api.Models;
using System;
using System.Net.Http;
using System.Text.Json;

namespace JC.Consulta.Api.http
{
    public class Client
    {
        public async Task<List<Cedula>> GetHttpClient(string cedula)
        {
            var client = new HttpClient();
            var list = new List<Cedula>();
            client.BaseAddress = new Uri("https://www.cedulaprofesional.sep.gob.mx/cedula/buscaCedulaJson.action?json={'maxResult':'100','nombre':'','paterno':'','materno':'','idCedula':'"+cedula+"'}");
            var response = await client.GetAsync(client.BaseAddress);
            var json = await response.Content.ReadAsStringAsync();

            var res = JsonSerializer.Deserialize<Root>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true 
            }); 

            if (res != null && res.items != null && res.items.Count > 0)
            {
                foreach(var i in res.items)
                {
                    var item = i;

                    list.Add(new Cedula
                    {
                        cedula = int.Parse(item.idCedula),
                        titulo = item.titulo,
                        nombre = item.nombre,
                        materno = item.materno,
                        paterno = item.paterno
                    });
                }
                
            }
            return list;
        }
    }
}
