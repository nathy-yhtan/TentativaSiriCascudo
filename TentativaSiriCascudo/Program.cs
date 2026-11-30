using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MySqlConnector;
using System.Text;
using TentativaSiriCascudo.Data;
using TentativaSiriCascudo.Repositories;
using TentativaSiriCascudo.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


//❗SWAGGER❗

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

//❗ENTITY❗

var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao");

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

//❗INJEÇÕES (uma p/ cada repository) DE DEPENDÊNCIA❗

builder.Services.AddScoped<IFornecedorRepository, FornecedorRepository>();
builder.Services.AddScoped<IInfonutriRepository, InfonutriRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IItenspedidoRepository, ItenspedidoRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();

//❗REGISTRO DOS SERVIÇOS❗

builder.Services.AddScoped<IInfonutriService, InfonutriService>();
builder.Services.AddScoped<IFornecedorService, FornecedorService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IItenspedidoService, ItenspedidoService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();

//❗CONFIGURAÇÃO DO JWT❗

var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true, //verifica se o token foi assinado corretamente
            IssuerSigningKey = new SymmetricSecurityKey(key), //usa a chave secreta para validar o token
            ValidateIssuer = true, //valida qm cirou o token
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true, //valida para qm o token foi criado
            ValidAudience = builder.Configuration["Jwt:Audience"]
        };
    });

//❗CONFIGURAÇÃO DO BOTÃO NO SWAGGER❗

builder.Services.AddSwaggerGen(c =>
{

    //criando botao uthorize no swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Bearer {seu token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {   
                Type = ReferenceType.SecurityScheme,
                Id="Bearer"
                } //define a chave do dicionario
            },
            new String[]{}
        }
    });
});



//❗TEM Q IMPORTAR ANTES DESSA VAR❗

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{


    //❗ADICIONANDO ❗
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//❗FRONT-END❗
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.UseAuthorization();

app.MapControllers();

app.Run();