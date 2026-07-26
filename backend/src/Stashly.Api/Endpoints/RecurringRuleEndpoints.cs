using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Stashly.Api.Auth;
using Stashly.Infrastructure.Data;

namespace Stashly.Api.Endpoints;

public static class RecurringRuleEndpoints
{
    public static void MapRecurringRuleEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/recurring-rules").RequireAuthorization();

        // "Stop repeating" — deletes the rule; the transactions it already generated
        // keep existing via the SetNull FK behavior on Transaction.RecurringRuleId.
        group.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal principal, AppDbContext db) =>
        {
            var userId = principal.GetUserId();
            var rule = await db.RecurringRules.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
            if (rule is null) return Results.NotFound();

            db.RecurringRules.Remove(rule);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}
