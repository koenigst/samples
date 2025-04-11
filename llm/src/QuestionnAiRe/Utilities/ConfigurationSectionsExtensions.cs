using Microsoft.Extensions.Configuration;

namespace QuestionnAiRe.Utilities;

public static class ConfigurationSectionsExtensions
{
    public static string GetMultilineString(this IConfigurationSection section, string separator = "\n")
    {
        return section switch
        {
            { Value: { } s, } => s,
            _ => string.Join(separator, section.Get<IEnumerable<string>>() ?? []),
        };
    }
}
