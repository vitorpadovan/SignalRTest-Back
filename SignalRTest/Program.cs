using SignalRTest.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();

// ✅ CORS CORRIGIDO - SEM AllowCredentials se não usar autenticação
builder.Services.AddCors(options =>
{
    options.AddPolicy("Dev", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });

    options.AddPolicy("Prod", policy =>
    {
        policy
            .WithOrigins("https://seudominio.com")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

// ✅ ORDEM CORRETA DOS MIDDLEWARES
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection(); // ✅ ANTES do CORS

app.UseCors("Dev"); // ✅ CORS depois do HTTPS redirect

app.MapControllers();
app.MapHub<ProgressHub>("/progressHub");

app.Run();