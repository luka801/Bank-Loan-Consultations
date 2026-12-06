using AutoMapper;
using LoanDesk.DTOs.ClientDTOs;
using LoanDesk.DTOs.LoanOfficerDTOs;
using LoanDesk.DTOs.LoanProductDTOs;
using LoanDesk.Entities;

namespace LoanDesk.Mapping;

public class LoanDeskProfile : Profile
{
    public LoanDeskProfile()
    {
        CreateMap<Client, ClientResponseDto>();
        CreateMap<CreateClientDto, Client>();
        CreateMap<UpdateClientDto, Client>();

        CreateMap<LoanOfficer, LoanOfficerResponseDto>();
        CreateMap<CreateLoanOfficerDto, LoanOfficer>();
        CreateMap<UpdateLoanOfficerDto, LoanOfficer>();

        CreateMap<LoanProduct, LoanProductResponseDto>();
        CreateMap<CreateLoanProductDto, LoanProduct>();
        CreateMap<UpdateLoanProductDto, LoanProduct>();
    }
}
