using RoyalVilla.DTO;
using RoyalVillaWeb.Models;
using RoyalVillaWeb.Services.IServices;
using System.Text.Json;
using System.Net.Http.Headers;

namespace RoyalVillaWeb.Services
{
    public class BaseService : IBaseServices
    {
        public IHttpClientFactory _httpClient { get; set; }
        private readonly IHttpContextAccessor _httpContextAccessor;

        public static readonly JsonSerializerOptions JsonOptions = new()
        {

            PropertyNameCaseInsensitive = true
        };

        public ApiResponse<object> ResponseModel { get; set; }

        public BaseService(IHttpClientFactory httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            this.ResponseModel = new();
            _httpContextAccessor = httpContextAccessor;
        }

        //sends request to our API project and returns the response
        //sets up base service that will be responsible for sending get, put, post, or delete endpoint
        public async Task<T?> SendAsync<T>(ApiRequest apiRequest)
        {

            try
            {
                var client = _httpClient.CreateClient("RoyalVillaAPI"); //see vodep 77 in section 8
                var message = new HttpRequestMessage
                {
                    RequestUri = new Uri(apiRequest.Url, uriKind:UriKind.Relative),
                    Method = GetHttpMethod(apiRequest.ApiType),

                };

                var token = _httpContextAccessor.HttpContext?.Session?.GetString(SD.SessionToken);
                if(!string.IsNullOrEmpty(token))
                {
                    message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }

                //will apend data here if present
                if (apiRequest.Data != null)
                {
                    message.Content = JsonContent.Create(apiRequest.Data, options: JsonOptions);
                }

                var apiResponse = await client.SendAsync(message);

                return await apiResponse.Content.ReadFromJsonAsync<T>(JsonOptions);
            }
            catch (Exception ex) {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                return default;
            }
        }
        

        private static HttpMethod GetHttpMethod(SD.ApiType apiType) {

            return apiType switch
            {
                SD.ApiType.POST => HttpMethod.Post,
                SD.ApiType.PUT => HttpMethod.Put,
                SD.ApiType.DELETE => HttpMethod.Delete,
                _ => HttpMethod.Get
            };
        }

    }
}
