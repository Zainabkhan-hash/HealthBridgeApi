using API_DAL.Repository;
using API_Model.Interfaces;
using BAL;
using HealthBridgeApi;
using Microsoft.EntityFrameworkCore;
using Models.Interfaces;
using Models.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAll",
		builder => builder.AllowAnyOrigin()
						  .AllowAnyMethod()
						  .AllowAnyHeader());
});
builder.Services.AddControllers().AddJsonOptions(options =>
{
	options.JsonSerializerOptions.Converters.Add(new DateTimeConverterUsingDateTimeParse());
});
builder.Services.AddHttpContextAccessor();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


//builder.Services.AddDbContext<ComprehensiveHospitalManagementContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDbContext<ComprehensiveHospitalManagementContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
		sqlOptions => sqlOptions.EnableRetryOnFailure(
			maxRetryCount: 5,        // Number of retries before failing
			maxRetryDelay: TimeSpan.FromSeconds(10), // Wait time between retries
			errorNumbersToAdd: null  // Retry for common transient errors
		)));

builder.Services.AddScoped<IAuthentication, AuthenticationBAL>();
builder.Services.AddScoped<IPatient, PatientRepository>();
builder.Services.AddScoped<IFileStorageRepository, FileStorageRepository>();

// Registering MainRepository and IMain for handling departments, hospitals, etc.
builder.Services.AddScoped<IMain, MainRepository>();
builder.Services.AddScoped<IDoctorLabStaff, DoctorLabStaffRepository>();
builder.Services.AddScoped<IVisit, VisitRepository>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.Run();
