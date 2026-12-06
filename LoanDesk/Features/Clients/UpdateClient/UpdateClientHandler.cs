using AutoMapper;
using LoanDesk.Data;

namespace LoanDesk.Features.Clients.UpdateClient;


public sealed class UpdateClientHandler(DBcontext context, IMapper mapper)
{
    public async Task<bool> HandleAsync(int id, UpdateClientRequest request, CancellationToken cancellationToken = default)
    {
        var client = await context.Clients.FindAsync([id], cancellationToken);
        if (client is null)
            return false;

        mapper.Map(request, client);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}