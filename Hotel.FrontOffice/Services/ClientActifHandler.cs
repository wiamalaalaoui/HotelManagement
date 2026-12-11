using System.Security.Claims;
using System.Threading.Tasks;
using Hotel.FrontOffice.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Hotel.FrontOffice.Services
{
    public class ClientActifRequirement
        : IAuthorizationRequirement
    {
    }

    public class ClientActifHandler
        : AuthorizationHandler<ClientActifRequirement>
    {
        private readonly ApplicationDbContext _context;

        public ClientActifHandler(
            ApplicationDbContext context)
        {
            _context = context;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            ClientActifRequirement requirement)
        {
            if (context.User.Identity?.IsAuthenticated != true)
            {
                return;
            }

            if (!context.User.IsInRole("Client")
                || context.User.IsInRole("Administrateur"))
            {
                return;
            }

            string? utilisateurId =
                context.User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(utilisateurId))
            {
                return;
            }

            bool clientActif =
                await _context.Clients
                    .AsNoTracking()
                    .AnyAsync(c =>
                        c.UtilisateurId == utilisateurId
                        && c.EstActif);

            if (clientActif)
            {
                context.Succeed(requirement);
            }
        }
    }
}