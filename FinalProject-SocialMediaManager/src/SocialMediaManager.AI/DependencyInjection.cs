using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using SocialMediaManager.AI.Configuration;
using SocialMediaManager.AI.Plugins;
using SocialMediaManager.AI.Services;
using SocialMediaManager.Application.Interfaces;

namespace SocialMediaManager.AI;

public static class DependencyInjection
{
    public static IServiceCollection AddAIServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(GroqAISettings.SectionName);
        services.Configure<GroqAISettings>(section);

        var settings = section.Get<GroqAISettings>() ?? new GroqAISettings();

        if (settings.UseMock || string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            services.AddScoped<IAIService, MockAIService>();
            return services;
        }

#pragma warning disable SKEXP0010
        services.AddOpenAIChatCompletion(
            modelId: settings.ModelId,
            apiKey: settings.ApiKey,
            endpoint: new Uri(settings.Endpoint));
#pragma warning restore SKEXP0010

        services.AddScoped<ContentGenerationPlugin>();
        services.AddScoped<HashtagPlugin>();
        services.AddScoped<SchedulingInsightPlugin>();
        services.AddScoped<PerformanceAnalysisPlugin>();

        services.AddScoped<Kernel>(sp =>
        {
            var kernel = new Kernel(sp);
            kernel.Plugins.AddFromObject(sp.GetRequiredService<ContentGenerationPlugin>(), "ContentGeneration");
            kernel.Plugins.AddFromObject(sp.GetRequiredService<HashtagPlugin>(), "HashtagSuggestion");
            kernel.Plugins.AddFromObject(sp.GetRequiredService<SchedulingInsightPlugin>(), "SchedulingInsight");
            kernel.Plugins.AddFromObject(sp.GetRequiredService<PerformanceAnalysisPlugin>(), "PerformanceAnalysis");
            return kernel;
        });

        services.AddScoped<IAIService, SemanticKernelAIService>();
        return services;
    }
}