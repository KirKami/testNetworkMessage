using System.Collections.Generic;
using VContainer;
using VContainer.Unity;

namespace Core
{
    public class ProjectScope : LifetimeScope
    {
        public List<MonoInstaller> monoInstallers = new List<MonoInstaller>();

        protected override void Configure(IContainerBuilder builder)
        {
            foreach (var monoInstaller in monoInstallers)
            {
                monoInstaller.Install(builder);
            }
        }
    }
}
