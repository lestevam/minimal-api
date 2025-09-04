using MinimalApi.Dominio.Entidades;
using MinimalApi.DTOs;

namespace MinimalApi.Dominio.Interfaces;

public interface IAdministradorServico
{
    Administrador? Login(LoginDto loginDto);
    Administrador? Incluir(AdministradorDto administradorDto);
    List<Administrador> ObterTodos(int? pagina);
    Administrador? ObterPorId(int id);

}