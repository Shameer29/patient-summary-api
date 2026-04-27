using PatientSummaryApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<PatientRepository>();

var app = builder.Build();

app.MapGet("/", () => "Patient Summary API is running. Try /api/patients/1");

app.MapControllers();

app.Run();