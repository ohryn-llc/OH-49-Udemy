using static RoyalVillaWeb.SD;
namespace RoyalVillaWeb.Models
{
    public class ApiRequest
    {
        public ApiType ApiType { get; set; } = ApiType.GET;

        public string? Url { get; set; }

        public object? Data { get; set; 
        } //to be populated

        public string? Token { get; set; } //save token with every request to authenticate
        public ApiRequest() { 
            


        }
    }
}
