var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IBookService, BookService>();

var app = builder.Build();
app.UseMiddleware<RequestLoggingMiddleware>();
// Swagger

    app.UseSwagger();
    app.UseSwaggerUI();

// app.UseHttpsRedirection();

app.MapControllers();

app.Run();