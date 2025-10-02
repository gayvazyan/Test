

namespace ValidationTest
{
    public class ValidationService
    {
        private readonly IServiceProvider _serviceProvider;

        public ValidationService(IServiceProvider serviceProvider)
        {
            ArgumentNullException.ThrowIfNull(serviceProvider);

            _serviceProvider = serviceProvider;
        }

        public async Task CheckUserValidation(UserValidator input)
        {
            await ValidateAndThrow(input);
        }

        protected Task ValidateAndThrow<T>(T model) =>
           _serviceProvider.GetValidatorFor<T>()!.ThrowIfInvalid(model);

    }
}
