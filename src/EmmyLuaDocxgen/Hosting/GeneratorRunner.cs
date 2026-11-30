using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Generation;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.Hosting;

internal sealed class GeneratorRunner(GenerationPipeline pipeline, ILogger<GeneratorRunner> logger)
{
    private const int SuccessExitCode = 0;
    private const int ErrorExitCode = 1;

    public int Run(string configPath, string? profileName, string? outputOverride)
    {
        string fullConfigPath = Path.GetFullPath(configPath);

        try
        {
            ConfigurationDocument document = ConfigurationLoader.Load(fullConfigPath);

            if (!string.IsNullOrWhiteSpace(profileName) && profileName == "*")
            {
                foreach (string name in ConfigurationLoader.ListProfiles(document))
                {
                    logger.LogInformation("{ProfileName}", name);
                }

                return SuccessExitCode;
            }

            GenerationPlan plan = ConfigurationLoader.Resolve(document, profileName, outputOverride);
            string baseDirectory = Path.GetDirectoryName(fullConfigPath)!;

            logger.LogInformation(
                "Profile {ProfileName}: {AssemblyCount} assemblies, output {OutputDir}",
                plan.ProfileName,
                plan.Assemblies.Count,
                Path.GetFullPath(plan.OutputDir));

            GenerationReport report = pipeline.Run(plan, baseDirectory);

            logger.LogInformation(
                "Documentation generated: {FileCount} files, {TypeCount} types, {MemberCount} members",
                report.Files.Count,
                report.TypeCount,
                report.MemberCount);

            return SuccessExitCode;
        }
        catch (ConfigurationException exception)
        {
            logger.LogError("{Message}", exception.Message);

            return ErrorExitCode;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Documentation generation failed.");

            return ErrorExitCode;
        }
    }
}
