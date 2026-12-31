using System.Linq.Expressions;
using Backend.Shared.Common.Utilities;
using FluentValidation;

namespace Backend.Shared.Extensions
{
    public static class ValidatorExtensions
    {
        public static IRuleBuilderOptions<T, Guid> RequiredId<T>(
            this IRuleBuilder<T, Guid> ruleBuilder,
            string property = "Id"
        )
            where T : notnull
        {
            return ruleBuilder.NotEmpty().WithMessage(Message.NotEmpty(property));
        }

        public static IRuleBuilderOptions<T, string> RequiredString<T>(
            this IRuleBuilder<T, string> ruleBuilder,
            string property,
            int? minLength = null,
            int? maxLength = null
        )
            where T : notnull
        {
            var builder = ruleBuilder.NotEmpty().WithMessage(Message.NotEmpty(property));

            if (maxLength.HasValue)
            {
                builder = builder
                    .MaximumLength(maxLength.Value)
                    .WithMessage(Message.InvalidMaxLength(property, maxLength.Value));
            }

            if (minLength.HasValue)
            {
                builder = builder
                    .MinimumLength(minLength.Value)
                    .WithMessage(Message.InvalidMinLength(property, minLength.Value));
            }

            return builder;
        }

        public static IRuleBuilderOptions<T, string?> StringMinMax<T>(
            this IRuleBuilder<T, string?> ruleBuilder,
            string property,
            int? minLength = null,
            int? maxLength = null
        )
            where T : notnull
        {
            var builder = ruleBuilder;

            if (maxLength.HasValue)
            {
                builder = builder
                    .MaximumLength(maxLength.Value)
                    .WithMessage(Message.InvalidMaxLength(property, maxLength.Value));
            }

            if (minLength.HasValue)
            {
                builder = builder
                    .MinimumLength(minLength.Value)
                    .WithMessage(Message.InvalidMinLength(property, minLength.Value));
            }

            return (IRuleBuilderOptions<T, string>)builder;
        }

        public static IRuleBuilderOptions<T, E> InEnum<T, E>(this IRuleBuilder<T, E> ruleBuilder)
            where E : struct, Enum
        {
            return ruleBuilder
                .IsInEnum()
                .WithMessage(Message.InvalidEnum(typeof(E).Name, Enum.GetValues(typeof(E))));
        }

        // For Date Ranges
        public static IRuleBuilderOptions<T, DateOnly> MustPresentDate<T>(
            this IRuleBuilder<T, DateOnly> ruleBuilder,
            string property
        )
            where T : notnull
        {
            return ruleBuilder
                .Must(d => d == DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage(Message.MustPresentDate(property));
        }

        public static IRuleBuilderOptions<T, DateOnly> MustPastOrPresentDate<T>(
            this IRuleBuilder<T, DateOnly> ruleBuilder,
            string property
        )
            where T : notnull
        {
            return ruleBuilder
                .Must(d => d <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage(Message.MustPastOrPresentDate(property));
        }

        public static IRuleBuilderOptions<T, DateOnly> MustPresentOrFutureDate<T>(
            this IRuleBuilder<T, DateOnly> ruleBuilder,
            string property
        )
            where T : notnull
        {
            return ruleBuilder
                .Must(d => d >= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage(Message.MustPresentOrFutureDate(property));
        }

        // From <= Now && To <= Now -----> Checks past date range inclusive manner
        public static void NullablePastOrPresentDateRange<T>(
            this AbstractValidator<T> validator,
            Expression<Func<T, DateOnly?>> fromDate,
            Expression<Func<T, DateOnly?>> toDate,
            string property
        )
        {
            // From Date
            validator
                .RuleFor(fromDate)
                .LessThanOrEqualTo(DateTime.UtcNow.ToDateOnly())
                .WithMessage(Message.MustPastOrPresentDate($"From {property}"));

            // To Date
            validator
                .RuleFor(toDate)
                .LessThanOrEqualTo(DateTime.UtcNow.ToDateOnly())
                .WithMessage(Message.MustPastOrPresentDate($"To {property}"));

            // Range of these dates
            validator
                .RuleFor(toDate)
                .GreaterThanOrEqualTo(i => fromDate.Compile()(i))
                .WithMessage(Message.ProperRangeInclusive(property))
                .When(i =>
                {
                    var from = fromDate.Compile()(i);
                    var to = toDate.Compile()(i);

                    return from.HasValue && to.HasValue;
                });
        }

        // For Integer Ranges
        public static void NullablePositiveInclusiveRange<T>(
            this AbstractValidator<T> validator,
            Expression<Func<T, int?>> minValue,
            Expression<Func<T, int?>> maxValue,
            string property
        )
        {
            // Min
            validator
                .RuleFor(minValue)
                .GreaterThan(0)
                .WithMessage(Message.ZeroOrLess($"Min {property}"));

            // Max
            validator
                .RuleFor(maxValue)
                .GreaterThan(0)
                .WithMessage(Message.ZeroOrLess($"Max {property}"));

            // Range of these values
            validator
                .RuleFor(maxValue)
                .GreaterThanOrEqualTo(i => minValue.Compile()(i))
                .WithMessage(Message.ProperRangeInclusive(property))
                .When(i =>
                {
                    var min = minValue.Compile()(i);
                    var max = maxValue.Compile()(i);

                    return min.HasValue && max.HasValue;
                });
        }
    }
}
