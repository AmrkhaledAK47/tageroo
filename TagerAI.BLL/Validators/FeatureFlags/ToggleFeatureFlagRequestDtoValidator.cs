using FluentValidation;
using TagerAI.BLL.DTOs.FeatureFlags;
using TagerAI.Common.Constants;
using System.Linq;

namespace TagerAI.BLL.Validators.FeatureFlags;

public class ToggleFeatureFlagRequestDtoValidator : AbstractValidator<ToggleFeatureFlagRequestDto>
{
    public ToggleFeatureFlagRequestDtoValidator()
    {
        RuleFor(x => x.FeatureKey)
            .NotEmpty()
            .Must(key => FeatureKeys.All.Contains(key))
            .WithMessage("Invalid feature key provided.");
    }
}
