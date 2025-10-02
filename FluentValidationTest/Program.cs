using ValidationTest;

//var serviceProvider = new ServiceCollection()
//       .AddSingleton<ValidationService>()
//       .AddTransient<UserValidator>() // Регистрируем валидатор
//       .BuildServiceProvider();

//var user = new User
//               {
//                   Name = "",
//                   Age = 200,
//                   Email = "invalid-email"
//               };


//var model = new UserValidator();

//var validationService = new ValidationService(serviceProvider);

//await validationService.CheckUserValidation(model);

//var result = model.Validate(user);


var threadId = TestClass.Run();

Console.WriteLine();

