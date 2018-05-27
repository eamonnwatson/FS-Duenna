using CommonServiceLocator;
using System;
using System.Collections.Generic;
using Unity;

namespace Duenna.WPF.Services
{
    sealed class UnityServiceLocator : IServiceLocator
    {
        private readonly IUnityContainer unityContainer;
        public UnityServiceLocator(IUnityContainer unityContainer)
        {
            this.unityContainer = unityContainer;
        }

        public IEnumerable<object> GetAllInstances(Type serviceType)
            => unityContainer.ResolveAll(serviceType);

        public IEnumerable<TService> GetAllInstances<TService>()
            => unityContainer.ResolveAll<TService>();

        public object GetInstance(Type serviceType)
            => unityContainer.Resolve(serviceType);

        public object GetInstance(Type serviceType, string key)
            => unityContainer.Resolve(serviceType, key);

        public TService GetInstance<TService>()
            => unityContainer.Resolve<TService>();

        public TService GetInstance<TService>(string key)
            => unityContainer.Resolve<TService>(key);

        public object GetService(Type serviceType)
            => unityContainer.Resolve(serviceType);
    }
}
