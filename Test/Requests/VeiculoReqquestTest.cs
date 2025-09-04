using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using MinimalApi.Dominio.Entidades;
using MinimalApi.Dominio.ModelViews;
using MinimalApi.DTOs;
using Test.Helpers;

namespace Test.Requests;

[TestClass]
public class VeiculoRequestTest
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
        var token = await PegarToken();
        setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var veiculoDto = new VeiculoDto
        {
            Marca = "Toyota",
            Nome = "Corolla",
            Ano = 2020
        };

        var content = new StringContent(JsonSerializer.Serialize(veiculoDto), Encoding.UTF8, "Application/json");

        // Act
        var response = await setup.client.PostAsync("/veiculos", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
    }

    [TestMethod]
    public async Task TestarListarTodos()
    {
        // Arrange
        var token = await PegarToken();
        setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await setup.client.GetAsync("/veiculos");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var veiculos = JsonSerializer.Deserialize<List<VeiculoDto>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.IsNotNull(veiculos);
        Assert.AreEqual(3, veiculos?.Count);
    }

    [TestMethod]
    public async Task TestarListarPorId()
    {
        // Arrange
        var token = await PegarToken();
        setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await setup.client.GetAsync("/veiculos/1");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var veiculo = JsonSerializer.Deserialize<Veiculo>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.IsNotNull(veiculo);
        Assert.AreEqual(1, veiculo?.Id);
    }

    [TestMethod]
    public async Task TestarRemover()
    {
        // Arrange
        var token = await PegarToken();
        setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var responseRemover = await setup.client.DeleteAsync("/veiculos/1");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, responseRemover.StatusCode);

        var response = await setup.client.GetAsync("/veiculos");

        var content = await response.Content.ReadAsStringAsync();
        var veiculos = JsonSerializer.Deserialize<List<Veiculo>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.IsNotNull(veiculos);
        Assert.AreEqual(2, veiculos?.Count());
    }

    [TestMethod]
    public async Task TestarAtualizar()
    {
        // Arrange
        var ano = 2024;
        var token = await PegarToken();
        setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act/Assert
        var response = await setup.client.GetAsync("/veiculos/1");
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        var veiculo = JsonSerializer.Deserialize<Veiculo>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        Assert.AreNotEqual(ano, veiculo?.Ano);

        veiculo!.Ano = ano;
        var contentUpdate = new StringContent(JsonSerializer.Serialize(veiculo), Encoding.UTF8, "Application/json");
        var responseUpdate = await setup.client.PutAsync($"/veiculos/{veiculo.Id}", contentUpdate);
        Assert.AreEqual(HttpStatusCode.OK, responseUpdate.StatusCode);
        var responseGet = await setup.client.GetAsync($"/veiculos/{veiculo.Id}");
        var contentGet = await responseGet.Content.ReadAsStringAsync();
        var veiculoAtualizado = JsonSerializer.Deserialize<Veiculo>(contentGet, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }); 
        Assert.AreEqual(ano, veiculoAtualizado?.Ano);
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