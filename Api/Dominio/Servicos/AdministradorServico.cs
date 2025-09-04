using Microsoft.EntityFrameworkCore;
using MinimalApi.Dominio.Entidades;
using MinimalApi.Dominio.Interfaces;
using MinimalApi.DTOs;
using MinimalApi.Infraestrutura.Db;

namespace MinimalApi.Dominio.Servicos;

public class AdministradorServico : IAdministradorServico
{

    private readonly DbContexto _dbContexto;
    public AdministradorServico(DbContexto dbContexto)
    {
        _dbContexto = dbContexto;
    }

    public Administrador? Incluir(AdministradorDto administradorDto)
    {
        var adm = new Administrador
        {
            Email = administradorDto.Email,
            Senha = administradorDto.Senha,
            Perfil = administradorDto.Perfil
        };
        _dbContexto.Administradores.Add(adm);
        _dbContexto.SaveChanges();
        return adm;
    }

    public Administrador? Login(LoginDto loginDto)
    {
        return _dbContexto.Administradores.FirstOrDefault(a => a.Email == loginDto.Email && a.Senha == loginDto.Senha);
    }

    public Administrador? ObterPorId(int id)
    {
        return _dbContexto.Administradores.Find(id);
    }

    public List<Administrador> ObterTodos(int? pagina)
    {
        var query = _dbContexto.Administradores.AsQueryable();
        return query.Skip(((pagina ?? 1) - 1) * 10).Take(10).ToList();
    }
}