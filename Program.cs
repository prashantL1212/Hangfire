using Hangfire;
using Hangfire.SqlServer;
using Hangfire.AspNetCore;
using fireApp.Services;
using Hangfire.Storage.SQLite;
using HangfireBasicAuthenticationFilter;

var builder = WebApplication.CreateBuilder(args);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddHangfire(config => 
config.UseSimpleAssemblyNameTypeSerializer()
      .UseRecommendedSerializerSettings() 
      .UseSQLiteStorage(builder.Configuration.GetConnectionString("DefaultConnection"))
    //   .UseSQLiteStorage(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddHangfireServer();

builder.Services.AddTransient<IServiceManagement,ServiceManagement>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseCors("AllowAll");    
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    DashboardTitle="Drivers Hangfire Dashboard",
    Authorization = new[] { 
        new HangfireCustomBasicAuthenticationFilter{
            User = "admin",
            Pass = "password"  
        }
    }
});
app.MapHangfireDashboard();

RecurringJob.AddOrUpdate<IServiceManagement>("sync-data", 
    service => service.syncData(), "0 * * ? * *");

app.Run();


