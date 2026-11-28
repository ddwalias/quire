using System.Windows;
using System.Windows.Input;

namespace Quire.DevComponents.WpfRibbon;

internal static partial class CommandHelpers
{
    internal static void ExecuteCommand(ICommand command, object parameter, IInputElement target)
    {
        if (command is RoutedCommand routedCommand)
        {
            if (routedCommand.CanExecute(parameter, target))
            {
                routedCommand.Execute(parameter, target);
            }
        }
        else if (command.CanExecute(parameter))
        {
            command.Execute(parameter);
        }
    }
}
