using System.Reflection;

namespace nShop.Infrastructure.KafkaPullService
{
    public interface IKafkaPullServiceOptionsBuilder
    {
        IKafkaPullServiceOptionsBuilder WithKafkaService(string servers, string groupId, string topic);
        IKafkaPullServiceOptionsBuilder WithEventAssembly(string assemblyName);
        IKafkaPullServiceOptionsBuilder WithEventAssembly(Assembly assembly);
        KafkaPullServiceWorkerOptions Build();
    }
}
