using AutoMapper;
using LoanDesk.Entities;
using LoanDesk.Features.Clients.CreateClient;
using LoanDesk.Features.Clients.GetClientById;
using LoanDesk.Features.Clients.GetClients;
using LoanDesk.Features.Clients.UpdateClient;
using LoanDesk.Features.LoanOfficers.CreateLoanOfficer;
using LoanDesk.Features.LoanOfficers.GetLoanOfficerById;
using LoanDesk.Features.LoanOfficers.GetLoanOfficers;
using LoanDesk.Features.LoanOfficers.UpdateLoanOfficer;
using LoanDesk.Features.LoanProducts.CreateLoanProduct;
using LoanDesk.Features.LoanProducts.GetLoanProductById;
using LoanDesk.Features.LoanProducts.GetLoanProducts;
using LoanDesk.Features.LoanProducts.UpdateLoanProduct;

namespace LoanDesk.Mapping;

public class LoanDeskProfile : Profile
{
    public LoanDeskProfile()
    {
        CreateMap<Client, GetClientByIdResponse>();
        CreateMap<Client, GetClientsResponse>();
        CreateMap<CreateClientRequest, Client>();
        CreateMap<UpdateClientRequest, Client>();

        CreateMap<LoanOfficer, GetLoanOfficerByIdResponse>();
        CreateMap<LoanOfficer, GetLoanOfficersResponse>();
        CreateMap<CreateLoanOfficerRequest, LoanOfficer>();
        CreateMap<UpdateLoanOfficerRequest, LoanOfficer>();

        CreateMap<LoanProduct, GetLoanProductByIdResponse>();
        CreateMap<LoanProduct, GetLoanProductsResponse>();
        CreateMap<CreateLoanProductRequest, LoanProduct>();
        CreateMap<UpdateLoanProductRequest, LoanProduct>();
    }
}
