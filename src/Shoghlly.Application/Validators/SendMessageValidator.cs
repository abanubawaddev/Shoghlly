using FluentValidation;
using Shoghlly.Application.DTOs.Chat;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.Validators;

public class SendMessageValidator : AbstractValidator<SendMessageDto>
{
    public SendMessageValidator()
    {
        RuleFor(x => x.Type).IsInEnum().NotEqual(MessageType.Offer);
        RuleFor(x => x.Body).MaximumLength(2000);
        RuleFor(x => x.Body).NotEmpty().When(x => x.Type == MessageType.Text);
        When(x => x.Type == MessageType.Location, () =>
        {
            RuleFor(x => x.Latitude).NotNull().InclusiveBetween(-90, 90);
            RuleFor(x => x.Longitude).NotNull().InclusiveBetween(-180, 180);
        });
    }
}