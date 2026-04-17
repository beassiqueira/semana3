var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

    app.MapGet("/", () => {
        return Results.Ok ("API funcionando com APS.NET");
});

    app.MapGet("/for", () => {
      for (int i = 0, i < 5; i++);{
        Console.WriteLine(i);
    }
});

    app.MapGet("/while", () => {
     int i = 0;

     while (i < 5) {
        Console.WriteLine(i);
        i++;
     }
});

    app.MapGet("/for", () => {
      Funcionario funcionario = new ();
});
    



