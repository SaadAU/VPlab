using StudentApi.DL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Swagger: a test page for the API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<DbHelper>();
builder.Services.AddScoped<StudentDL>();
builder.Services.AddScoped<DepartmentDL>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
