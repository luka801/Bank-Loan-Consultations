using LoanDesk.Data;

namespace LoanDesk.Features.Clients.DeleteClient;

public sealed class DeleteClientHandler(DBcontext context)
{
    public async Task<bool> HandleAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = await context.Clients.FindAsync([id], cancellationToken);
        if (client is null)
            return false;

        context.Clients.Remove(client);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}