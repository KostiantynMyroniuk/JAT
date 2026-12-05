using Notifications.Worker.Common.Email;
using Notifications.Worker.Infrastructure.Email.Smtp;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notifications.Worker.Infrastructure.Email
{
    public static class EmailExtensions
    {
        public static IServiceCollection AddEmailConfigurations(this IServiceCollection services)
        {
            services.AddOptions<SmtpOptions>()
                .BindConfiguration(SmtpOptions.Section)
                .ValidateOnStart();

            services.AddSingleton<IEmailSender, SmtpEmailSender>();

            return services;
        }
    }
}
