var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

var app = builder.Build();
app.UseExceptionHandler();
app.MapGet("/", () => Results.Ok(new { application = "SmartSire.Api", status = "running", version = "0.1.0" }));
app.MapHealthChecks("/health");
app.MapGet("/api/v1", () => Results.Ok(new { name = "SmartSire API", version = "v1", status = "foundation" }));
app.Run();
