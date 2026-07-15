using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.Common.DTOs.Customer;

namespace TagerAI.BLL.Validators.Customer
{
    public class UpdateCustomerProfileDtoValidator : AbstractValidator<UpdateCustomerProfileDto>
    {
        public UpdateCustomerProfileDtoValidator()
        {
            RuleFor(x => x.Name)
                .MaximumLength(255)
                .When(x => x.Name is not null);

            RuleFor(x => x.Phone)
                .MaximumLength(50)
                .When(x => x.Phone is not null);

            RuleFor(x => x.Email)
                .EmailAddress()
                .MaximumLength(255)
                .When(x => x.Email is not null && x.Email.Trim() != string.Empty);

            RuleFor(x => x.City)
                .MaximumLength(100)
                .When(x => x.City is not null);

        }
    }
}
