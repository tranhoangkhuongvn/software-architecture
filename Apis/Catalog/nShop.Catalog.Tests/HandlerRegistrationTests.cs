//using FluentAssertions;
//using FluentValidation;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Moq;
//using nShop.Catalog.Aggregates;
//using nShop.Catalog.Validators;
//using nShop.Core.IntegrationEvent;
//using nShop.Core.SeedWork;
//using nShop.TestCore.EventStore;
//using System.Diagnostics;
//using System.Reflection;

//namespace nShop.Catalog.Tests
//{
//    public class HandlerRegistrationTests
//    {
//        [Fact]
//        public void AllCommands_ShouldHaveRegisteredHandlers()
//        {
//            // Arrange
//            var services = new ServiceCollection();
//            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreateCategoryCommand>());

//            services.AddValidatorsFromAssemblyContaining<CreateCategoryRequestValidator>();
            
//            services.AddSingleton(Mock.Of<IEventBus>());
//            services.AddSingleton<IEventRepository, InMemoryEventRepository>();
//            services.AddAutoMapper(Assembly.GetAssembly(typeof(HandlerRegistrationTests)));
//            services.AddLogging();

//            var serviceProvider = services.BuildServiceProvider();
//            var mediator = serviceProvider.GetService<IMediator>();

//            var commandTypes = Assembly.GetAssembly(typeof(CreateCategoryCommand))!
//                                       .GetTypes()
//                                       .Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>)))
//                                       .ToList();

//            // Act & Assert
//            foreach (var commandType in commandTypes)
//            {
//                var handlerType = typeof(IRequestHandler<,>).MakeGenericType(commandType, commandType.GetInterfaces().First(i => i.IsGenericType).GetGenericArguments().First());
//                var handler = serviceProvider.GetService(handlerType);

//                if (handler == null)
//                {
//                    handlerType = typeof(IRequestHandler<,>).MakeGenericType(commandType, typeof(Result));
//                    handler = serviceProvider.GetService(handlerType);
//                }

//                handler.Should().NotBeNull("Command {0} has no handler", commandType.FullName);
//            }
//        }
//    }
//}
