using Microsoft.EntityFrameworkCore;
using MinimalApi.Dominio.Servicos;
using MinimalApi.DTOs;
using MinimalApi.Infraestrutura.Db;

namespace Test.Domain.Servicos;

[TestClass]
public sealed class AdministradorServicoTest
{
    private DbContexto _dbContext = default!;

    [TestInitialize]
    public void Initialize()
    {
        var options = new DbContextOptionsBuilder<DbContexto>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;
        _dbContext = new DbContexto(options, null!);
    }

    [TestCleanup]
    public void Dispose()
    {
        while(!_dbContext.Database.EnsureDeleted());
        _dbContext.Dispose();
    }

    [TestMethod]
    public void TestandoSalvarAdministrador()
    {
        // Arrange
        var admDto = new AdministradorDto()
        {
            Email = "teste@exemplo.com",
            Perfil = MinimalApi.Dominio.Enums.Perfil.Adm,
            Senha = "senhaSegura123"
        };

        // Act
        var resultado = new AdministradorServico(_dbContext).Incluir(admDto);

        // Assert
        Assert.AreEqual(admDto.Email, resultado!.Email);
    }

    [TestMethod]
    public void TestandoBuscarAdministradorPorId()
    {
        // Arrange
        var admDto = new AdministradorDto()
        {
            Email = "teste2@exemplo.com",
            Perfil = MinimalApi.Dominio.Enums.Perfil.Adm,
            Senha = "senhaSegura123"
        };
        var servico = new AdministradorServico(_dbContext);
        var adms = servico.ObterTodos(1);
        servico.Incluir(admDto);

        // Act
        var resultado = servico.ObterPorId(1);

        // Assert
        Assert.AreEqual(admDto.Email, resultado!.Email);
    }
}