var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Define a simple endpoint to return a welcome message
app.MapGet("/api/Welcome", () =>
{
    var response = new
    {
        Message = "Welcome to AeonRegistry API",
        Version = "1.0.0",
        TimeOnly = DateTime.Now.ToString("HH:mm:ss - dd/MM/yyyy"),
    };
    return Results.Ok(response);
})
.WithName("WelcomeMessage");

app.Run();

