namespace MinimalApi.DTOs
{
    public record VeiculoDto
    {
        public string? Nome { get; init; }
        public string? Marca { get; init; }
        public int Ano { get; init; }
    }
}