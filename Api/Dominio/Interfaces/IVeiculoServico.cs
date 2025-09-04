using MinimalApi.Dominio.Entidades;

namespace MinimalApi.Dominio.Interfaces;
public interface IVeiculoServico
{
    Veiculo? ObterPorId(int id);
    IEnumerable<Veiculo> ObterTodos(int pagina = 1, string? nome = null,  string? marca = null);
    void Adicionar(Veiculo veiculo);
    void Atualizar(Veiculo veiculo);
    void Remover(int id);
}