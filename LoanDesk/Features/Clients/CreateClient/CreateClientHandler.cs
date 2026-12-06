using AutoMapper;
using LoanDesk.Data;
using LoanDesk.Entities;

namespace LoanDesk.Features.Clients.CreateClient;

public sealed class CreateClientHandler(DBcontext context, IMapper mapper)
{
    public async Task<int> HandleAsync(CreateClientRequest request, CancellationToken cancellationToken = default)
    {
        var client = mapper.Map<Client>(request);

        context.Clients.Add(client);
        await context.SaveChangesAsync(cancellationToken);

        return client.Id;
    }
}
