using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Wiki.Models;

namespace Wiki.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl = "https://localhost:7164/api/";

        public ApiService()
        {
            var handler = new HttpClientHandler();

            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            _http = new HttpClient(handler);
        }

        public async Task<Usuario> LoginAsync(string user, string pass)
        {
            try
            {
                var response = await _http.PostAsJsonAsync(_baseUrl + "Auth/login", new { Username = user, Password = pass });
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Usuario>();
                }
            }
            catch (Exception) { /* Log error */ }
            return null;
        }

        public async Task<bool> RegisterAsync(string user, string pass)
        {
            try
            {
                var response = await _http.PostAsJsonAsync(_baseUrl + "Auth/register", new { Username = user, Password = pass });

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<List<Enemy>> GetBestiarioAsync()
        {
            try { return await _http.GetFromJsonAsync<List<Enemy>>(_baseUrl + "Bestiario"); }
            catch { return new List<Enemy>(); }
        }

        public async Task<List<Habilidades>> GetHabilidadesSujetoAsync(int userId)
        {
            try { return await _http.GetFromJsonAsync<List<Habilidades>>(_baseUrl + "Habilidades/" + userId); }
            catch { return new List<Habilidades>(); }
        }
    }
}