#nullable disable
#pragma warning disable

using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Quire.LicenseWizard.Model;

namespace Quire.LicenseWizard;

public partial class BasePage
{
    public static readonly DependencyProperty PageActionHeaderProperty = DependencyProperty.Register("PageActionHeader", typeof(string), typeof(BasePage));

    public BasePage()
    {
        Loaded += OnLoaded;
        Unloaded += OnUnLoaded;
        KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Local);
        KeepAlive = true;
    }

    public string PageActionHeader
    {
        get
        {
            return (string)((DependencyObject)this).GetValue(PageActionHeaderProperty);
        }
        set
        {
            ((DependencyObject)this).SetValue(PageActionHeaderProperty, (object)value);
        }
    }

    public Page NextPage { get; set; }

    public bool IsCompleted
    {
        get
        {
            if (DataContext is PageModel pageModel)
            {
                return pageModel.IsComplete;
            }

            return false;
        }
    }

    protected CollectedData UserData => (DataContext as PageModel).UserData;

    public event PropertyChangedEventHandler PropertyChanged;

    internal virtual void NextPageExecuted(object target, ExecutedRoutedEventArgs e)
    {
        if (NextPage != null)
        {
            (DataContext as PageModel).IsComplete = true;
            FirePropertyChanged("IsCompleted");
            if (NavigationService != null)
            {
                NavigationService.Navigate(NextPage);
            }
        }
    }

    internal virtual void NextPageCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = NextPage != null;
    }

    internal virtual void OnNavigated()
    {
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        FirePropertyChanged("IsLoaded");
    }

    private void OnUnLoaded(object sender, RoutedEventArgs e)
    {
        FirePropertyChanged("IsLoaded");
    }

    protected void FirePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
