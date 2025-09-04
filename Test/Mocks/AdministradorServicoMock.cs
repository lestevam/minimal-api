using MinimalApi.Dominio.Entidades;
using MinimalApi.Dominio.Enums;
using MinimalApi.Dominio.Interfaces;
using MinimalApi.DTOs;

namespace Test.Mocks;

public class AdministradorServicoMock : IAdministradorServico
{
    private List<Administrador> administradores = new List<Administrador>();

    public AdministradorServicoMock()
    {
        initialize();
    }

    private void initialize()
    {
        administradores = new List<Administrador>(){
            new Administrador{
                Id = 1,
                Email = "adm@teste.com",
                Senha = "123456",
                Perfil = Perfil.Adm
            },
            new Administrador{
                Id = 2,
                Email = "editor@teste.com",
                Senha = "123456",
                Perfil = Perfil.Editor
            }
        };
    }
 
    public Administrador? Incluir(AdministradorDto administradorDto)
    {
        var adm = new Administrador()
        {
            Email = administradorDto.Email,
            Senha = administradorDto.Senha,
            Perfil = administradorDto.Perfil
        };
        administradores.Add(adm);
        return adm;
    }

    public Administrador? Login(LoginDto loginDTO)
    {
        return administradores.Find(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha);
    }

    public Administrador? ObterPorId(int id)
    {
        return administradores.Find(a => a.Id == id);
    }

    public List<Administrador> ObterTodos(int? pagina)
    {
        return administradores;
    }
}