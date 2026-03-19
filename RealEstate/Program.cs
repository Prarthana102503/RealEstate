using RealEstate.Models;
// 1. ADD THESE NEW USINGS AT THE TOP
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using RealEstate.Services.Amenity;
using RealEstate.Services.Auth;
using RealEstate.Services.Contract;
using RealEstate.Services.Deal;
using RealEstate.Services.Lead;
using RealEstate.Services.Property;
using RealEstate.Services.Renewal;
using RealEstate.Services.Unit;
using RealEstate.Services.MaintenanceRequest;
using RealEstate.Services.VendorAssignment;
using RealEstate.Services.Invoice;
using RealEstate.Services.RevenueReport;
using RealEstate.Services.Notification;
using RealEstate.Services.Document;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSqlServer<RealEstateContext>("Data Source=.\\sqlexpress;Initial Catalog=PropManageX;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPropertyService, PropertyService>();
builder.Services.AddScoped<IUnitService, UnitService>();
builder.Services.AddScoped<IAmenityService, AmenityService>();
builder.Services.AddScoped<ILeadService, LeadService>();
builder.Services.AddScoped<IDealService, DealService>();
builder.Services.AddScoped<IContractService, ContractService>();
builder.Services.AddScoped<IRenewalService, RenewalService>();
builder.Services.AddScoped<IMaintenanceRequestService, MaintenanceRequestService>();
builder.Services.AddScoped<IVendorAssignmentService, VendorAssignmentService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IRevenueReportService, RevenueReportService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<INotificationService, NotificationService>();


// 3. CONFIGURE JWT AUTHENTICATION
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options => {
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = builder.Configuration["Jwt:Issuer"],
			ValidAudience = builder.Configuration["Jwt:Audience"],
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
			ClockSkew = TimeSpan.Zero
		};
	});


builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
