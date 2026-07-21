using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Core
{
    public abstract class MonoInstaller : MonoBehaviour, IInstaller
    {
        public abstract void Install(IContainerBuilder builder);
    }
}
