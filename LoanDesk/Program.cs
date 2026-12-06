using LoanDesk.Data;
using LoanDesk.Features.Clients.CreateClient;
using LoanDesk.Features.Clients.DeleteClient;
using LoanDesk.Features.Clients.GetClientById;
using LoanDesk.Features.Clients.GetClients;
using LoanDesk.Features.Clients.UpdateClient;
using LoanDesk.Features.LoanOfficers.CreateLoanOfficer;
using LoanDesk.Features.LoanOfficers.DeleteLoanOfficer;
using LoanDesk.Features.LoanOfficers.GetLoanOfficerById;
using LoanDesk.Features.LoanOfficers.GetLoanOfficers;
using LoanDesk.Features.LoanOfficers.UpdateLoanOfficer;
using LoanDesk.Features.LoanProducts.CreateLoanProduct;
using LoanDesk.Features.LoanProducts.DeleteLoanProduct;
using LoanDesk.Features.LoanProducts.GetLoanProductById;
using LoanDesk.Features.LoanProducts.GetLoanProducts;
using LoanDesk.Features.LoanProducts.UpdateLoanProduct;
using LoanDesk.Mapping;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DBcontext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DataContext")));

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<LoanDeskProfile>());

builder.Services.AddScoped<CreateClientHandler>();
builder.Services.AddScoped<DeleteClientHandler>();
builder.Services.AddScoped<GetClientByIdHandler>();
builder.Services.AddScoped<GetClientsHandler>();
builder.Services.AddScoped<UpdateClientHandler>();

builder.Services.AddScoped<CreateLoanOfficerHandler>();
builder.Services.AddScoped<DeleteLoanOfficerHandler>();
builder.Services.AddScoped<GetLoanOfficerByIdHandler>();
builder.Services.AddScoped<GetLoanOfficersHandler>();
builder.Services.AddScoped<UpdateLoanOfficerHandler>();

builder.Services.AddScoped<CreateLoanProductHandler>();
builder.Services.AddScoped<DeleteLoanProductHandler>();
builder.Services.AddScoped<GetLoanProductByIdHandler>();
builder.Services.AddScoped<GetLoanProductsHandler>();
builder.Services.AddScoped<UpdateLoanProductHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapCreateClientEndpoint();
app.MapDeleteClientEndpoint();
app.MapGetClientByIdEndpoint();
app.MapGetClientsEndpoint();
app.MapUpdateClientEndpoint();

app.MapCreateLoanOfficerEndpoint();
app.MapDeleteLoanOfficerEndpoint();
app.MapGetLoanOfficerByIdEndpoint();
app.MapGetLoanOfficersEndpoint();
app.MapUpdateLoanOfficerEndpoint();

app.MapCreateLoanProductEndpoint();
app.MapDeleteLoanProductEndpoint();
app.MapGetLoanProductByIdEndpoint();
app.MapGetLoanProductsEndpoint();
app.MapUpdateLoanProductEndpoint();

app.Run();