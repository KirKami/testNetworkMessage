using VContainer;
using VContainer.Unity;

namespace Core.Networking
{
    public class MessagingScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            //Register both services regardless for Host-mode support
            builder.Register<MessageServerService>(Lifetime.Singleton);
            builder.Register<MessageClientService>(Lifetime.Singleton);
        }
    }
}
