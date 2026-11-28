using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Navigation;
using Quire.Controls.Core;
using Quire.Controls.Text;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

public static partial class WorksheetBehavior
{
    public static readonly DependencyProperty UIEventsHandlerProperty = DependencyProperty.RegisterAttached("UIEventsHandler", typeof(IWorksheetViewModel), typeof(WorksheetBehavior), new PropertyMetadata(null, OnUIEventsHandlerChanged));

    public static void SetUIEventsHandler(UIElement element, IWorksheetViewModel viewModel)
    {
        if (element != null && viewModel != null)
        {
            element.SetValue(UIEventsHandlerProperty, viewModel);
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public static IWorksheetViewModel GetUIEventsHandler(UIElement element)
    {
        if (element != null)
        {
            return (IWorksheetViewModel)element.GetValue(UIEventsHandlerProperty);
        }
        return null;
    }

    private static void OnUIEventsHandlerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        FrameworkElement frameworkElement = d as FrameworkElement;
        if (frameworkElement == null)
        {
            return;
        }
        IWorksheetViewModel viewModel = e.NewValue as IWorksheetViewModel;
        if (viewModel == null)
        {
            return;
        }
        HookupBuiltinCommands(frameworkElement);
        HookupMouseEvents(frameworkElement, viewModel);
        frameworkElement.TextInput += (object sender, TextCompositionEventArgs args) =>
        {
            args.Handled = viewModel.HandleTextInput(args.Text);
        };
        frameworkElement.KeyDown += (object sender, KeyEventArgs args) =>
        {
            args.Handled = viewModel.HandleKeyDown(args);
        };
        frameworkElement.AddHandler(RegionBorder.RequestMoveAndResizeEvent, (RegionBorder.RequestMoveAndResizeHandler)((object sender, ResizeEventMouseArgs eventArgs) =>
        {
            viewModel.OnRequestMoveAndResize(sender as WorksheetControl, eventArgs);
        }));
        frameworkElement.AddHandler(RichTextBase.CaretLeavesTextAreaEvent, (CommonRoutedEvents.CaretLeavesTextRegionEventHandler)((object sender, CommonRoutedEvents.CaretLeavesTextRegionEventArgs eventArgs) =>
        {
            viewModel.HandleCaretLeavesTextArea(sender as WorksheetControl, eventArgs);
        }));
        frameworkElement.AddHandler(RichTextWithEmbeddedItem.TabOutOfTextEvent, (CustomRoutedEventHandler<FocusNavigationDirection>)((object sender, CustomRoutedEventArgs<FocusNavigationDirection> eventArgs) =>
        {
            viewModel.HandleTabOutOfText(eventArgs);
        }));
        frameworkElement.AddHandler(Hyperlink.RequestNavigateEvent, (RequestNavigateEventHandler)((object sender, RequestNavigateEventArgs eventArgs) =>
        {
            viewModel.RequestNavigateHandler(sender as WorksheetControl, eventArgs);
        }));
        frameworkElement.AddHandler(CommonRoutedEvents.RequestRestoreInsertionPointEvent, (RoutedEventHandler)((object sender, RoutedEventArgs eventArgs) =>
        {
            viewModel.OnRequestRestoreInsertionPoint(sender as WorksheetControl, eventArgs);
        }));
        frameworkElement.RequestBringIntoView += (object sender, RequestBringIntoViewEventArgs args) =>
        {
            if (!LetParentHandleRequest(args.OriginalSource as DependencyObject))
            {
                args.Handled = viewModel.HandleRequestBringIntoView(args.TargetObject, args.TargetRect);
            }
        };
    }

    private static bool LetParentHandleRequest(DependencyObject originalSource)
    {
        return originalSource.TryFindAncestorIncludingSelf<IHeaderFooter>() != null;
    }

    private static void HookupMouseEvents(UIElement element, IWorksheetViewModel viewModel)
    {
        element.PreviewMouseDown += (object sender, MouseButtonEventArgs args) =>
        {
            PreviewMouseDownHandler(args, viewModel);
        };
        element.PreviewMouseUp += (object sender, MouseButtonEventArgs args) =>
        {
            args.Handled = viewModel.HandlePreviewMouseUp(args.OriginalSource);
        };
        element.AddHandler(CommonRoutedEvents.BlockedPreviewMouseDownEvent, new CustomRoutedEventHandler<MouseButtonEventArgs>(OnBlockedPreviewMouseDownEvent));
        element.AddHandler(UIElement.MouseDownEvent, new MouseButtonEventHandler(OnMouseDown), handledEventsToo: true);
        // The local functions precede the MouseUp lambda so their closure ordinals match Mathcad.
        void OnBlockedPreviewMouseDownEvent(object sender, CustomRoutedEventArgs<MouseButtonEventArgs> args)
        {
            viewModel.HandleBlockedPreviewMouseButton(args.Parameter.OriginalSource);
        }
        void OnMouseDown(object sender, MouseButtonEventArgs args)
        {
            args.Handled = viewModel.HandleMouseDown(args.OriginalSource, args.Handled);
        }
        element.MouseUp += (object sender, MouseButtonEventArgs args) =>
        {
            MouseUpHandler(args, viewModel);
        };
    }

    private static void PreviewMouseDownHandler(MouseButtonEventArgs args, IWorksheetViewModel viewModel)
    {
        IInputElement inputElement = (IInputElement)args.OriginalSource;
        Exception ex = null;
        try
        {
            Point position = args.GetPosition(inputElement);
            bool activateSection = args.ClickCount == 2 && args.ChangedButton != MouseButton.Right;
            bool rightButton = args.ChangedButton == MouseButton.Right;
            args.Handled = viewModel.HandlePreviewMouseDown(inputElement, position, activateSection, rightButton);
        }
        catch (Exception ex2)
        {
            ex = ex2;
            DebugTools.FailAssertionDoNotThrow(ex2);
        }
        finally
        {
            if (args.Handled || ex != null)
            {
                inputElement.RaiseEvent(new CustomRoutedEventArgs<MouseButtonEventArgs>(CommonRoutedEvents.BlockedPreviewMouseDownEvent, args));
            }
        }
    }

    private static void MouseUpHandler(MouseButtonEventArgs args, IWorksheetViewModel viewModel)
    {
        IInputElement inputElement = (IInputElement)args.OriginalSource;
        Point position = args.GetPosition(inputElement);
        bool rightButton = args.ChangedButton == MouseButton.Right;
        args.Handled = viewModel.HandleMouseUp(inputElement, position, rightButton);
    }

    private static void HookupBuiltinCommands(UIElement element)
    {
        WpfUtils.AddPreemptiveCommandBinding(element, ApplicationCommands.Undo, UndoRedoHelper.HandleUndoCommand, UndoRedoHelper.CanExecuteUndoCommandPreview, bindingMarksEventAsHandled: true);
        WpfUtils.AddPreemptiveCommandBinding(element, ApplicationCommands.Redo, UndoRedoHelper.HandleRedoCommand, UndoRedoHelper.CanExecuteRedoCommandPreview, bindingMarksEventAsHandled: true);
        element.CommandBindings.Add(new CommandBinding(ApplicationCommands.Undo, UndoRedoHelper.HandleUndoCommand, UndoRedoHelper.CanExecuteUndoCommand));
        element.CommandBindings.Add(new CommandBinding(ApplicationCommands.Redo, UndoRedoHelper.HandleRedoCommand, UndoRedoHelper.CanExecuteRedoCommand));
    }

    static WorksheetBehavior()
    {
    }
}
