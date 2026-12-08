var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenAPISwagger();

var connectionString = DataUtility.GetConnectionString(builder.Configuration);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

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

