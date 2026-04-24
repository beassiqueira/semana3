using cadastro.Models;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:8000");

var app = builder.Build();

// Vetor e varivel auxiliar de controle
Funcionario[] funcionarios = new Funcionario[100];
int contador = 0;

app.MapGet("/", () => "API de funcionários da SkyMoon S.A. em execução.");

app.MapGet("/vetor", () =>
{
    int[] numeros = new int[3];

    numeros[0] = 10;
    numeros[1] = 55;
    numeros[2] = 77;

    Console.WriteLine("Valor: " + numeros[0]);
    Console.WriteLine("Valor: " + numeros[1]);
    Console.WriteLine("Valor: " + numeros[2]);

    return Results.Ok(new
    {
        numeros
    });

});

app.MapGet("/vetor/funcionario/{nome}", (string nome) =>
{
    Funcionario funcionario = new Funcionario();

    funcionario.Nome = nome;

    funcionarios[contador] = funcionario;
    contador++;

    return Results.Ok(new
{
    funcionarios
});
});

app.MapGet ("/vetor/funcionario", ()=> {
    for(int i = 0; i < contador; i++){
        Console.WriteLine ("Funcionario: " + funcionarios [i].Nome);
    }
});

app.Run();