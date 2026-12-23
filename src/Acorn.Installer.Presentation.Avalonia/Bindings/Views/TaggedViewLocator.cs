using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Acorn.Installer.Avalonia.Bindings.Views;

internal sealed class TaggedViewLocator(IServiceProvider provider) : IDataTemplate
{
    private readonly Dictionary<Type, Type> _views = 
        (from view in typeof(TaggedViewLocator).Assembly.GetTypes()
        where !view.IsAbstract && view.IsAssignableTo(typeof(Control))
        from contract in view.GetInterfaces()
        where contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IViewFor<>)
        select (ViewModel: contract.GetGenericArguments()[0], View: view)).ToDictionary(x => x.ViewModel, x => x.View);

    public bool Match(object? data) => data is not null && _views.ContainsKey(data.GetType());

    public Control? Build(object? param) => param is null ? null : (Control)ActivatorUtilities.CreateInstance(provider, _views[param.GetType()]);
}
