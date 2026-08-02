using RoyalVilla.DTO;
using RoyalVillaWeb.Models;
using RoyalVillaWeb.Services.IServices;

namespace RoyalVillaWeb.Services
{
    public class VillaService : BaseService, IVillaService
    {

        //private readonly IHttpClientFactory _clientfactory;
        //private readonly string _villaUrl;
        private const string apiEndpoint = "/api/villa";

        public VillaService(IHttpClientFactory httpClient, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(httpClient, httpContextAccessor) 
        {
            //_clientfactory = httpClient;
            //_villaUrl = configuration.GetValue<string>("ServiceUrls:VillaAPI");
        }
        public Task<T?> GetAllAsync<T>()
        {
            return SendAsync<T>(new ApiRequest
            {

                ApiType = SD.ApiType.GET,
                Url = apiEndpoint
            });
        }

        public Task<T?> GetAsync<T>(int id)
        {
            return SendAsync<T>(new ApiRequest
            {

                ApiType = SD.ApiType.GET,
                Url = $"{apiEndpoint}/{id}"
            });
        }

        public Task<T?> CreateAsync<T>(VillaCreateDTO villaDto)
        {
            return SendAsync<T>(new ApiRequest
            {

                ApiType = SD.ApiType.POST,
                Data = villaDto,
                Url = apiEndpoint
            });
        }

        public Task<T?> UpdateAsync<T>(VillaUpdateDTO villaDto)
        {
            return SendAsync<T>(new ApiRequest
            {

                ApiType = SD.ApiType.PUT,
                Data = villaDto,
                Url = $"{apiEndpoint}/{villaDto.Id}"
            });
        }

        public Task<T?> DeleteAsync<T>(int id)
        {
            return SendAsync<T>(new ApiRequest
            {

                ApiType = SD.ApiType.DELETE,
                Url = $"{apiEndpoint}/{id}"
            });
        }
    }
}
