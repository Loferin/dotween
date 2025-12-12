using System;
using System.Collections.Generic;

public class ServiceLocator : IService
{
    private Dictionary<Type, object> _services = new Dictionary<Type, object>();

    public void Register<T>(T service)
    {
        _services[typeof(T)] = service;
    }

    public T GetService<T>()
    {
        return (T)_services[typeof(T)];
    }
}
