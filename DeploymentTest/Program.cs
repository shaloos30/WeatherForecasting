var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    // relative path so Swagger works under virtual dir
    c.SwaggerEndpoint("../swagger/v1/swagger.json", "My API V1");
    c.RoutePrefix = "swagger"; // UI at /myapi/swagger/index.html
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
