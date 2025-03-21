using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;
using QuestionnAiRe.Tools;

namespace QuestionnAiRe.Interaction;

public readonly record struct ToolRegistration(ToolDescription Description, Type Type);

[OptionsValidator]
public sealed partial class AgentOptions : IValidateOptions<AgentOptions>
{
    [Required]
    public required string Instructions { get; set; }

    public IList<ToolRegistration> Tools { get; } = [];
}

public sealed class AgentOptionsValidator(IServiceProviderIsService? services = null) : IValidateOptions<AgentOptions>
{
    public ValidateOptionsResult Validate(string? name, AgentOptions options)
    {
        if (services is null)
        {
            return ValidateOptionsResult.Skip;
        }

        var missing = options.Tools
            .Where(r => !services.IsService(r.Type))
            .Select(r => $"No service is available for {r.Type}.")
            .ToList();

        return missing.Count > 0
            ? ValidateOptionsResult.Fail(missing)
            : ValidateOptionsResult.Success;
    }
}
