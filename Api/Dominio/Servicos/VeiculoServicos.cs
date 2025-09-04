using Microsoft.EntityFrameworkCore;
using MinimalApi.Dominio.Entidades;
using MinimalApi.Dominio.Interfaces;
using MinimalApi.DTOs;
using MinimalApi.Infraestrutura.Db;

namespace MinimalApi.Dominio.Servicos;

public class VeiculoServico : IVeiculoServico
{
    private readonly DbContexto _dbContexto;
    public VeiculoServico(DbContexto dbContexto)
    {
        _dbContexto = dbContexto;
    }

    public void Adicionar(Veiculo veiculo)
    {
        _dbContexto.Veiculos.Add(veiculo);
        _dbContexto.SaveChanges();
    }

    public void Atualizar(Veiculo veiculo)
    {
        _dbContexto.Veiculos.Update(veiculo);
        _dbContexto.SaveChanges();  
    }

    public Administrador? Login(LoginDto loginDto)
    {
        return _dbContexto.Administradores.FirstOrDefault(a => a.Email == loginDto.Email && a.Senha == loginDto.Senha);
    }

    public Veiculo? ObterPorId(int id)
    {
        return _dbContexto.Veiculos.Find(id);
    }

    public IEnumerable<Veiculo> ObterTodos(int pagina = 1, string? nome = null,  string? marca = null)
    {
        var query = _dbContexto.Veiculos.AsQueryable();

        if (!string.IsNullOrEmpty(nome))
        {
            query = query.Where(v => v.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(marca))
        {
            query = query.Where(v => v.Marca.Contains(marca, StringComparison.OrdinalIgnoreCase));
        }

        return query.Skip((pagina - 1) * 10).Take(10).ToList();
    }

    public void Remover(int id)
    {
        var veiculo = _dbContexto.Veiculos.Find(id);
        if (veiculo != null)
        {
            _dbContexto.Veiculos.Remove(veiculo);
        }
        _dbContexto.SaveChanges();
    }
}

