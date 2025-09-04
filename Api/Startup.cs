using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MinimalApi.Dominio.Entidades;
using MinimalApi.Dominio.Interfaces;
using MinimalApi.Dominio.ModelViews;
using MinimalApi.Dominio.Servicos;
using MinimalApi.DTOs;
using MinimalApi.Infraestrutura.Db;

namespace MinimalApi;

public class Startup
{
    private readonly IConfiguration configuration;

    public Startup(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<IAdministradorServico, AdministradorServico>();
        services.AddScoped<IVeiculoServico, VeiculoServico>();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Name = "Authorization",
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Insira seu token JWT"

            });
            options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
        });

        services.AddDbContext<DbContexto>(options =>
        {
            options.UseMySql(configuration.GetConnectionString("mysql"), ServerVersion.AutoDetect(configuration.GetConnectionString("mysql")));
        });

        services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
        {
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    //ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    //ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                };
            });

        services.AddCors(options => {
            options.AddDefaultPolicy(builder =>
            {
                builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
            });
        });

        services.AddAuthorization();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            #region Home
            endpoints.MapGet("/", () => Results.Json(new Home())).WithTags("Home");
            #endregion

            #region Administradores

            endpoints.MapPost("/login", ([FromBody] LoginDto loginDto, IAdministradorServico administradorServico) =>
            {
                var adm = administradorServico.Login(loginDto);
                if (adm != null)
                {
                    var token = GerarTokenJwt(adm);
                    return Results.Ok(new { Email = adm.Email, Perfil = adm.Perfil.ToString(), Token = token });
                }

                return Results.Unauthorized();
            })
            .AllowAnonymous()
            .WithTags("Administradores");

            endpoints.MapGet("/administradores", ([FromQuery] int? pagina, IAdministradorServico administradorServico) =>
            {
                var administradores = administradorServico.ObterTodos(pagina);
                List<AdministradorModelView> adminsView = new();
                foreach (var adm in administradores)
                {
                    adminsView.Add(new AdministradorModelView
                    {
                        Id = adm.Id,
                        Email = adm.Email,
                        Perfil = adm.Perfil.ToString()
                    });
                }
                return Results.Ok(adminsView);
            })
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Administradores");

            endpoints.MapPost("/administradores", ([FromBody] AdministradorDto administradorDto, IAdministradorServico administradorServico) =>
            {
                var adm = administradorServico.Incluir(administradorDto);
                return Results.Created($"/administradores/{adm?.Id}", "Administrador adicionado com sucesso.");
            })
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Administradores");

            endpoints.MapGet("/administradores/{id}", ([FromRoute] int id, IAdministradorServico administradorServico) =>
            {
                var adm = administradorServico.ObterPorId(id);
                if (adm == null)
                    return Results.NotFound();

                var adminView = new AdministradorModelView
                {
                    Id = adm.Id,
                    Email = adm.Email,
                    Perfil = adm.Perfil.ToString()
                };
                return Results.Ok(adminView);
            })
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Administradores");

            #endregion

            #region Veiculos

            ErrosValidacao validarDto(VeiculoDto veiculoDto)
            {
                var erros = new ErrosValidacao();

                if (string.IsNullOrEmpty(veiculoDto.Nome))
                    erros.Mensagens.Add("O nome do veículo é obrigatório.");

                if (string.IsNullOrEmpty(veiculoDto.Marca))
                    erros.Mensagens.Add("A marca do veículo é obrigatória.");

                if (veiculoDto.Ano < 1950 || veiculoDto.Ano > DateTime.Now.Year)
                    erros.Mensagens.Add("Veículo muito antigo ou muito recente.");

                return erros;
            }

            endpoints.MapPost("/veiculos", ([FromBody] VeiculoDto veiculoDto, IVeiculoServico veiculoServico) =>
            {
                var erros = validarDto(veiculoDto);
                if (erros.Mensagens.Any())
                    return Results.BadRequest(erros);

                var veiculo = new Veiculo()
                {
                    Nome = veiculoDto.Nome!,
                    Marca = veiculoDto.Marca!,
                    Ano = veiculoDto.Ano
                };
                veiculoServico.Adicionar(veiculo);
                return Results.Created($"/veiculos/{veiculo.Id}", "Veículo adicionado com sucesso.");
            })
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm, Editor" })
            .WithTags("Veiculos");

            endpoints.MapGet("/veiculos", ([FromQuery] int? pagina, IVeiculoServico veiculoServico) =>
            {
                var veiculos = veiculoServico.ObterTodos(pagina ?? 1);
                return Results.Ok(veiculos);
            })
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm, Editor" })
            .WithTags("Veiculos");

            endpoints.MapGet("/veiculos/{id}", ([FromRoute] int id, IVeiculoServico veiculoServico) =>
            {
                var veiculo = veiculoServico.ObterPorId(id);
                if (veiculo == null)
                    return Results.NotFound();

                return Results.Ok(veiculo);
            })
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm, Editor" })
            .WithTags("Veiculos");

            endpoints.MapPut("/veiculos/{id}", ([FromRoute] int id, [FromBody] VeiculoDto veiculoDto, IVeiculoServico veiculoServico) =>
            {
                var erros = validarDto(veiculoDto);
                if (erros.Mensagens.Any())
                    return Results.BadRequest(erros);

                var veiculo = veiculoServico.ObterPorId(id);
                if (veiculo == null)
                    return Results.NotFound();

                veiculo.Nome = veiculoDto.Nome!;
                veiculo.Marca = veiculoDto.Marca!;
                veiculo.Ano = veiculoDto.Ano;

                veiculoServico.Atualizar(veiculo);
                return Results.Ok("Veículo atualizado com sucesso.");
            })
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Veiculos");

            endpoints.MapDelete("/veiculos/{id}", ([FromRoute] int id, IVeiculoServico veiculoServico) =>
            {
                var veiculo = veiculoServico.ObterPorId(id);
                if (veiculo == null)
                    return Results.NotFound();

                veiculoServico.Remover(id);
                return Results.Ok("Veículo removido com sucesso.");
            })
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Veiculos");

            #endregion
        });
    }
    
    private string GerarTokenJwt(Administrador administrador)
    {
        var key = configuration["Jwt:Key"]!;
        var securityKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Email, administrador.Email),
            new Claim(ClaimTypes.Role, administrador.Perfil.ToString()),
            new Claim("Perfil", administrador.Perfil.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            //audience: builder.Configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}