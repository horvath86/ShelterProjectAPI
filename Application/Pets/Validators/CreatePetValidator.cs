using Application.Pets.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Pets.Validators
{
    public class CreatePetValidator : AbstractValidator<CreatePet.Command>
    {
        public CreatePetValidator() 
        {
            RuleFor(x => x.PetDto.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.PetDto.Species).Must(s => s == "Dog" || s == "Cat")
                .WithMessage("Species must be either 'Dog' or 'Cat'.");
            RuleFor(x => x.PetDto.Breed).NotEmpty().MaximumLength(100);
            RuleFor(x => x.PetDto.AgeInMonths).GreaterThanOrEqualTo(0);
            RuleFor(x => x.PetDto.Gender).Must(g => g == "Male" || g == "Female")
                .WithMessage("Gender must be either 'Male' or 'Female'.");
            RuleFor(x=>x.PetDto.City).NotEmpty().MaximumLength(100);
            RuleFor(x=>x.PetDto.Description).NotEmpty().MaximumLength(1000);

        }
    }
}
