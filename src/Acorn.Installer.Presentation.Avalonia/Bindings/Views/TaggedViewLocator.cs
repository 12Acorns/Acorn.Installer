using Acorn.Installer.Presentation.Avalonia.ViewModels;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using System;
using System.Diagnostics;
using System.Linq;

namespace Acorn.Installer.Presentation.Avalonia.Bindings.Views;

internal sealed class TaggedViewLocator : IDataTemplate
{
    public Control? Build(object? param)
    {
        if(param is null) return new TextBlock() { Text = "No data" };

        var bindTo = param.GetType().GetInterfaces().FirstOrDefault(g => g.IsGenericType && g.GetGenericTypeDefinition() == typeof(IBindTo<>));
        if(bindTo?.GetGenericArguments() is not [Type binder] || binder.IsAbstract || binder.IsInterface)
        {
            return new TextBlock() { Text = "No view found for view model IBindTo<TView>" };
        }
        return (Control)Activator.CreateInstance(binder)!;
    }
    public bool Match(object? data) => 
        data is ViewModelBase && 
        data.GetType().GetInterfaces().Any(g => g.IsGenericType && g.GetGenericTypeDefinition() == typeof(IBindTo<>));
}
