using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using MinimalApi.Dominio.Entidades;
using MinimalApi.Dominio.ModelViews;
using MinimalApi.DTOs;
using Test.Helpers;

namespace Test.Requests;

[TestClass]
public class AdministradorRequestTest
{
    private Setup setup = default!;

    [TestInitialize]
    public void Initialize()
    {
        setup = new Setup();
    }

    [TestCleanup]
    public void Cleanup()
    {
        setup.Dispose();
    }

    [TestMethod]
    public async Task TestarGetSetPropriedades()
    {
        // Arrange
        var loginDTO = new LoginDto
        {
            Email = "adm@teste.com",
            Senha = "123456"
        };

        var content = new StringContent(JsonSerializer.Serialize(loginDTO), Encoding.UTF8, "Application/json");

        // Act
        var response = await setup.client.PostAsync("/login", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadAsStringAsync();
        var admLogado = JsonSerializer.Deserialize<AdministradorLogado>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.IsNotNull(admLogado?.Email ?? "");
        Assert.IsNotNull(admLogado?.Perfil ?? "");
        Assert.IsNotNull(admLogado?.Token ?? "");
    }

    [TestMethod]
    public async Task TestarListarTodos()
    {
        // Arrange
        var token = await PegarToken();
        setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await setup.client.GetAsync("/administradores");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadAsStringAsync();
        var adms = JsonSerializer.Deserialize<List<Administrador>>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        });

        Assert.HasCount(2, adms!);
    }

    [TestMethod]
    public async Task TestarListarPorId()
    {
        // Arrange
        var token = await PegarToken();
        setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await setup.client.GetAsync("/administradores/1");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadAsStringAsync();
        var adm = JsonSerializer.Deserialize<Administrador>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        });

        Assert.IsNotNull(adm);
        Assert.AreEqual(1, adm?.Id);
        Assert.IsInstanceOfType(adm, typeof(Administrador));
    }

    [TestMethod]
    public async Task TestarCadastrar()
    {
        // Arrange
        var token = await PegarToken();
        var loginDTO = new LoginDto
        {
            Email = "teste@teste.com",
            Senha = "111111"
        };
        var content = new StringContent(JsonSerializer.Serialize(loginDTO), Encoding.UTF8, "Application/json");
        setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await setup.client.PostAsync("/administradores", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

        var responseListar = await setup.client.GetAsync("/administradores");
        var result = await responseListar.Content.ReadAsStringAsync();
        var adms = JsonSerializer.Deserialize<List<Administrador>>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        });

        Assert.HasCount(3, adms!);
    }

    private async Task<string?> PegarToken()
    {
        var loginDTO = new LoginDto
        {
            Email = "adm@teste.com",
            Senha = "123456"
        };

        var content = new StringContent(JsonSerializer.Serialize(loginDTO), Encoding.UTF8, "Application/json");
        var responseLogin = await setup.client.PostAsync("/login", content);
        var resultLogin = await responseLogin.Content.ReadAsStringAsync();
        var admLogado = JsonSerializer.Deserialize<AdministradorLogado>(resultLogin, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        return admLogado?.Token;
    }
}