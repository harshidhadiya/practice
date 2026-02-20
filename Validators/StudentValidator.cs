using System.Data;
using FluentValidation;
using WEBAPPLICATION2.Model.Repository;

namespace WEBAPPLICATION2.Validators
{
    public class StudentValidator : AbstractValidator<Student>
    {
        public StudentValidator()
        {
            RuleFor(s=>s.Name).Must(x=>x.StartsWith("h")).WithMessage("Name must start with letter 'h'");;
            RuleFor(s => s.Email).Custom((value, context) =>
            {
                if (value=="ahir")
                {
                    context.AddFailure("sorrry but you are not elible to entered here okay");
                }
            });
        }
    }
}