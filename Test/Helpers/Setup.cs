using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using MinimalApi.Dominio.Interfaces;
using Test.Mocks;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi;
using System.Text.Json.Serialization;

namespace Test.Helpers;

public class Setup : IDisposable
{
    private const string PORT = "5001";
    private WebApplicationFactory<Startup> http = default!;
    public HttpClient client = default!;

    public Setup()
    {
        http = new WebApplicationFactory<Startup>();

        http = http.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("https_port", PORT).UseEnvironment("Testing");
            
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<IAdministradorServico, AdministradorServicoMock>();
                services.AddSingleton<IVeiculoServico, VeiculoServicoMock>();
                services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
                {
                    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });
            });

        });

        client = http.CreateClient();
    }

    public void Dispose()
    {
        client.Dispose();
        http.Dispose();
    }
}