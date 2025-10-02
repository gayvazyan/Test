using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ValidationTest
{
    public static class ValidationExtensions
    {
        public static IValidator<TModel>? GetValidatorFor<TModel>(this IServiceProvider serviceProvider) =>
            serviceProvider.GetService<IValidator<TModel>>();

        public static async Task ThrowIfInvalid<T>(this IValidator<T> validator, T model)
        {
            var result = await validator.ValidateAsync(model);
            if (result.IsValid)
                throw new ValidationException(result.Errors);
        }
    }
}
