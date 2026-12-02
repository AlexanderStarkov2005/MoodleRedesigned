using Microsoft.Extensions.Logging;
using MoodleRedesigned.Application.User;

namespace MoodleRedesigned.Infrastructure;

internal sealed class DevelopmentEmailSender(ILogger<DevelopmentEmailSender> logger) : IEmailSender
{
    public Task SendPasswordResetAsync(string email, string resetLink, CancellationToken cancellationToken = default)
    {
        // Intentionally only logs in development; production must use a real IEmailSender implementation.
        logger.LogInformation("Password reset requested for {Email}; reset link: {ResetLink}", email, resetLink);
        return Task.CompletedTask;
    }
}
