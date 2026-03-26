using MvcCoreApiCrudDepartamentos.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MvcCoreApiCrudDepartamentos.Services
{
    public class ServiceDepartamento
    {
        private string ApiUrl;
        private MediaTypeWithQualityHeaderValue header;

        public ServiceDepartamento(IConfiguration configuration)
        {
            this.ApiUrl = configuration.GetValue<string>("ApiUrls:ApiCrudDepartamentos");
            this.header = new MediaTypeWithQualityHeaderValue("application/json");
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            string request = "api/departamentos";
            List<Departamento> departamentos =
                await this.CallApiAsync<List<Departamento>>(request);
            return departamentos;
        }

        public async Task<Departamento> FindDepartamentoAsync(int id)
        {
            string request = "api/departamentos/" + id;
            Departamento departamento =
                await this.CallApiAsync<Departamento>(request);
            return departamento;
        }

        private async Task<T> CallApiAsync<T>(string request)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                HttpResponseMessage response =
                    await client.GetAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    T data = await response.Content.ReadAsAsync<T>();
                    return data;
                }
                else
                {
                    return default(T);
                }
            }
        }

        //LOS METODOS DE ACCION (POST, PUT, O DELETE) TAMBIEN PUEDEN SER
        //GENERICOS RECIBIENDO T
        //NORMALMENTE, SI SON PETICIONES POR URL NO SE SULE HACER GENERICO
        public async Task CreateDepartamentoAsync(int id, string nombre, string localidad)
        {
            using(HttpClient client = new HttpClient())
            {
                string request = "api/departamentos";
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                Departamento departamento = new Departamento
                {
                    IdDepartamento = id,
                    Nombre = nombre,
                    Localidad = localidad
                };
                string json = JsonConvert.SerializeObject(departamento);

                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage reponse = await client.PostAsync(request, content);
            }
        }

        public async Task UpdateDepartamentoAsync(int id, string nombre, string localidad)
        {
            using (HttpClient client = new HttpClient())
            {
                string request = "api/departamentos";
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                Departamento departamento = new Departamento
                {
                    IdDepartamento = id,
                    Nombre = nombre,
                    Localidad = localidad
                };
                string json = JsonConvert.SerializeObject(departamento);

                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage reponse = await client.PutAsync(request, content);
            }
        }

        public async Task DeleteDepartamentoAsync(int id)
        {
            using(HttpClient client = new HttpClient())
            {
                string request = "api/departamentos/" + id;
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                HttpResponseMessage response =
                    await client.DeleteAsync(request);
            }
        }

    }
}
