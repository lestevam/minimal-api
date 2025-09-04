using MinimalApi.Dominio.Entidades;
using MinimalApi.Dominio.Interfaces;

namespace Test.Mocks;

public class VeiculoServicoMock : IVeiculoServico
{
    List<Veiculo> veiculos = new List<Veiculo>()
    {
        new Veiculo
        {
            Id = 1,
            Nome = "Carro A",
            Marca = "Marca A",
            Ano = 2020
        },
        new Veiculo
        {
            Id = 2,
            Nome = "Carro B",
            Marca = "Marca B",
            Ano = 2021
        },
        new Veiculo
        {
            Id = 3,
            Nome = "Carro C",
            Marca = "Marca C",
            Ano = 2022
        }
    };

    public void Adicionar(Veiculo veiculo)
    {
        veiculos.Add(veiculo);
    }

    public void Atualizar(Veiculo veiculo)
    {
        var index = veiculos.FindIndex(v => v.Id == veiculo.Id);
        if (index != -1)
        {
            veiculos[index] = veiculo;
        }
    }

    public Veiculo? ObterPorId(int id)
    {
        return veiculos.Find(v => v.Id == id);
    }

    public IEnumerable<Veiculo> ObterTodos(int pagina = 1, string? nome = null, string? marca = null)
    {
        return veiculos;
    }

    public void Remover(int id)
    {
        var veiculo = ObterPorId(id);
        if (veiculo != null)
        {
            veiculos.Remove(veiculo);
        }
    }
}