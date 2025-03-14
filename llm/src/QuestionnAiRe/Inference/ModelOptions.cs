using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace QuestionnAiRe.Inference;

[OptionsValidator]
public sealed partial class ModelOptions : IValidateOptions<ModelOptions>
{
    [Required]
    public required string ModelName { get; set; }

    public int? GpuLayerCount { get; set; }
}
