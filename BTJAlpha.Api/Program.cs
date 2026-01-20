using BTJAlpha.Api.Extensions;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Invoices;
using BTJAlpha.Infrastructure.Extensions;
using BTJAlpha.Persistance.Extensions;
using Microsoft.AspNetCore.Http.Features;
using QuestPDF.Infrastructure;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
            builder => builder
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .WithOrigins("http://localhost:4200")
            );
});
//builder.Services.AddDistributedMemoryCache();
builder.Services.AddHttpClient();
builder.Services.AddApplicationLayer();
builder.Services.AddHttpContextAccessor();
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddSharedInfrastructure();
builder.Services.AddInfrastructureServices();
builder.Services.AddScoped<IInvoicePdfService, InvoicePdfService>();
//builder.Services.AddPolicies();


builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = int.MaxValue;
});

builder.Services.Configure<FormOptions>(o =>
{
    o.ValueLengthLimit = int.MaxValue;
    o.MultipartBodyLengthLimit = int.MaxValue;
    o.MemoryBufferThreshold = int.MaxValue;
});

builder.Services.AddJwtAuthentication(builder.Services.GetApplicationSettings(builder.Configuration));

builder.Services.AddControllersWithViews()
               .AddJsonOptions(x =>
               x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles).AddValidators();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.RegisterSwagger();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});



var app = builder.Build();

QuestPDF.Settings.License = LicenseType.Community;

app.MigrateDatabase();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseSwagger();
//app.UseSwaggerUI(options =>
//    options.DisplayRequestDuration()
//);

//app.UseSerilogRequestLogging();

//app.UseCors(MyAllowSpecificOrigins);
app.UseCors("AllowAll");

app.UseRouting();

app.UseHttpsRedirection();

//app.UseMiddleware<CustomHeadersMiddleware>();

app.UseAuthentication();

//app.UseMiddleware<PermissionsMiddleware>();
//app.UseMiddleware<TimeZoneMiddleware>();
//app.UseMiddleware<TenantIdMiddleware>();
//app.UseMiddleware<InjectPermissionMiddleware>();

app.UseAuthorization();

app.UseStaticFiles();

//app.UseMiddleware<ErrorHandlerMiddleware>();



app.UseEndpoints();

await app.Initialize();

app.Run();