namespace EcommerceConsole;

public static class ApiClient
{
    public static readonly HttpClient client = new HttpClient
    {
        BaseAddress = new Uri("http://localhost:5292/")
    };
}