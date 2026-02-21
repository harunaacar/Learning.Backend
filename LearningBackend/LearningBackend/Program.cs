using LearningBackend.Service;
using LearningBackend.Services;
using static LearningBackend.Services.DBOTestService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ITestService, TestService>();
builder.Services.AddScoped<IListCarService, ListCarService>();
builder.Services.AddScoped<IListStudentService, ListStudentService>();
builder.Services.AddScoped<IDBOTestService, DBOTestService>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "LearningBackend API");

    });

    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
