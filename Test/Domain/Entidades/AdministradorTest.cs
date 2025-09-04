using MinimalApi.Dominio.Entidades;

namespace Test.Domain.Entidades;

[TestClass]
public sealed class AdministradorTest
{
    [TestMethod]
    public void TestarGetSetPropriedades()
    {
        // Arrange
        var administrador = new Administrador();

        //Act
        administrador.Email = "teste@exemplo.com";
        administrador.Perfil = MinimalApi.Dominio.Enums.Perfil.Adm; 
        administrador.Senha = "senhaSegura123";

        //Assert
        Assert.AreEqual(MinimalApi.Dominio.Enums.Perfil.Adm, administrador.Perfil);
        Assert.AreEqual("teste@exemplo.com", administrador.Email);
        Assert.AreEqual("senhaSegura123", administrador.Senha);
    }
}