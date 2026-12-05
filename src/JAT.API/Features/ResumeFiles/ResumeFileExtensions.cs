namespace JAT.API.Features.ResumeFiles;

public static class ResumeFileExtensions
{
    public static IServiceCollection AddResumeFileConfigs(this IServiceCollection services)
    {
        services.AddOptions<ResumeFileOptions>()
            .BindConfiguration(ResumeFileOptions.Section)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}
