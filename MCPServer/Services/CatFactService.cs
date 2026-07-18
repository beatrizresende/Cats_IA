using System;
using System.Collections.Generic;
using System.Text;
using MCPServer.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace MCPServer.Services
{
    public class CatFactService
    {
        private HttpClient _httpClient;
        private string _randomFactEndpoint = "fact";
        private string _listOfFactsEndpoint = "facts";
        private string _listOfCatBreedsEndpoint = "breeds";

        public CatFactService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CatFact?> GetRandomFactAsync()
        {
            return await _httpClient.GetFromJsonAsync<CatFact>(_randomFactEndpoint);
        }
        
        public async Task<List<CatFact?>?> GetListOfFactsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<CatFact?>>(_listOfFactsEndpoint);
        }
        
        
        public async Task<List<CatBreed?>?> GetListOfBreedsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<CatBreed?>>(_listOfCatBreedsEndpoint);
        }
    }
}
