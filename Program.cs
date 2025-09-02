var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost("/login", (LoginDto loginDto) =>
{
    if (loginDto.Email == "adm@teste.com" && loginDto.Senha == "123456")
        return Results.Ok("Login com sucesso.");

    return Results.Unauthorized();
});

app.Run();


public class LoginDto()
{
    public string Email { get; set; } = default!;
    public string Senha { get; set; } = default!;
}
