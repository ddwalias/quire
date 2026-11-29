using System;
using System.Collections.Generic;
using System.Windows;
using Quire.Controls.Core;
using Quire.Controls.Whiteboard;
using Quire.Core;
using Quire.Undo;

using System.Windows.Input;
using Quire.Calculation.Core;
using Quire.Controls.ExcelComponent.Model;
using Quire.Controls.ExcelComponent.View;
using Quire.Controls.Mathboard;
using Quire.Wpf;
using Quire.Calculation;
using Quire;
using System.Linq;
using System.Windows.Documents;
using Quire.Controls.Core.Whiteboard;
namespace Quire.Controls.ExcelComponent.ViewModel;

public abstract partial class OleBaseComponentViewModel
{
    [global::Quire.Mirror.MirrorOf("Ptc.Controls.ExcelComponent.ViewModel.OleBaseComponentViewModel+DeleteSpaceCommandForOleComponent, Ptc.Controls.ExcelComponent")]
    public partial class DeleteSpaceCommandForOleComponent : global::Quire.Controls.Whiteboard.Commands.WhiteboardCommand
    {
        private readonly Direction _direction;
        private readonly MoveItemsCommand _moveCommand;
        private Point _insertionPoint;
        private readonly OleBaseComponentViewModel _oleBaseComponentViewModel;
        private readonly double _oldInputHeight;
        private readonly double _oldHeight;
        private bool _insertionPointPushedUp;
        private Vector _offset;

        public DeleteSpaceCommandForOleComponent(OleBaseComponentViewModel oleBaseComponentViewModel, int numberOfLines, Direction direction)
            : base(oleBaseComponentViewModel, "Delete Space")
        {
            _oleBaseComponentViewModel = (OleBaseComponentViewModel)_viewModel;
            _direction = direction;
            _insertionPoint = _viewModel.InsertionPoint;
            _oldHeight = _viewModel.ContentHeight;
            _oldInputHeight = _oleBaseComponentViewModel.InputSectionActualHeight;
            _insertionPointPushedUp = false;
            double height = _viewModel.Grid.GridCellSize.Height;
            WhiteboardItemsCollection whiteboardItems = _viewModel.WhiteboardItems;
            Func<double, double, bool> comparer = (double value, double value2) => (_direction == Direction.Down) ? value.IsGreaterThan(value2) : value.IsGreaterThanOrEqual(value2);
            IEnumerable<IWhiteboardItem> enumerable = whiteboardItems.Where((IWhiteboardItem item) => comparer(ViewModel.GetItemTop(item), _insertionPoint.Y));
            _offset = new Vector(0.0, -((double)numberOfLines * height));
            if (numberOfLines > 1)
            {
                double val = _viewModel.LimitOffsetBasedOnItemsToMove(enumerable, _offset.Y, _direction, _insertionPoint);
                _offset.Y = Math.Max(val, LimitOffsetBasedOnMinimumHeightAndCaretPosition());
            }
            if (enumerable.Count() > 0 && _offset.Y != 0.0)
            {
                _moveCommand = new MoveItemsCommand(_viewModel, _offset, allowGrowthDownOrRight: true, enumerable.ToArray());
            }
        }

        public override bool Do()
        {
            double inputSectionActualHeight = _oleBaseComponentViewModel.InputSectionActualHeight;
            double height = _viewModel.Grid.GridCellSize.Height;
            DoubleComparer defaultDoubleComparer = DoubleComparer.DefaultDoubleComparer;
            if (_direction == Direction.Up)
            {
                if (_insertionPoint.Y < inputSectionActualHeight && _insertionPoint.Y < height)
                {
                    return false;
                }
                double num = inputSectionActualHeight + _oleBaseComponentViewModel.OleContainerItemSize.Height;
                if (_insertionPoint.Y > num && defaultDoubleComparer.Compare(_insertionPoint.Y - height, num) <= 0)
                {
                    return false;
                }
            }
            if (_oleBaseComponentViewModel.InsertionPoint.Y < _oldInputHeight)
            {
                _oleBaseComponentViewModel.InputSectionActualHeight += _offset.Y;
            }
            if (_moveCommand != null && !_moveCommand.Execute())
            {
                return false;
            }
            inputSectionActualHeight = _oleBaseComponentViewModel.InputSectionActualHeight;
            if (_direction == Direction.Up)
            {
                _viewModel.InsertionPoint = new Point(_viewModel.InsertionPoint.X, _viewModel.InsertionPoint.Y + _offset.Y);
            }
            else if (defaultDoubleComparer.Compare(_insertionPoint.Y, inputSectionActualHeight) == 0)
            {
                _viewModel.InsertionPoint = new Point(_insertionPoint.X, _insertionPoint.Y - height);
                _insertionPointPushedUp = true;
            }
            _viewModel.ContentHeight += _offset.Y;
            _oleBaseComponentViewModel.UpdateSectionHeights();
            return true;
        }

        public override void Undo()
        {
            _viewModel.ContentHeight = _oldHeight;
            if (_moveCommand != null)
            {
                _moveCommand.Undo();
            }
            if (_direction == Direction.Up)
            {
                _viewModel.InsertionPoint = _insertionPoint;
            }
            else if (_insertionPointPushedUp)
            {
                _viewModel.InsertionPoint = new Point(_insertionPoint.X, _insertionPoint.Y);
            }
            _oleBaseComponentViewModel.UpdateSectionHeights();
        }

        public override void Redo()
        {
            Do();
        }

        private double LimitOffsetBasedOnMinimumHeightAndCaretPosition()
        {
            double height = _viewModel.Grid.GridCellSize.Height;
            double oleContainerItemTop = _oleBaseComponentViewModel.OleContainerItemTop;
            double sectionsMinimumHeight = _oleBaseComponentViewModel.SectionsMinimumHeight;
            double availableOffset;
            double caretOffset;
            if (_insertionPoint.Y <= oleContainerItemTop)
            {
                availableOffset = oleContainerItemTop - sectionsMinimumHeight;
                caretOffset = oleContainerItemTop - _insertionPoint.Y;
            }
            else
            {
                availableOffset = _viewModel.ContentHeight - oleContainerItemTop - _oleBaseComponentViewModel.OleContainerItemSize.Height - sectionsMinimumHeight;
                caretOffset = _viewModel.ContentHeight - _insertionPoint.Y;
            }
            return -(Math.Round(Math.Min(availableOffset, caretOffset) / height) * height);
        }
    }

    [global::Quire.Mirror.MirrorOf("Ptc.Controls.ExcelComponent.ViewModel.OleBaseComponentViewModel+ToggleSectionVisibilityCommand, Ptc.Controls.ExcelComponent")]
    public partial class ToggleSectionVisibilityCommand : IUndoableCommand
    {
        private readonly OleBaseComponentViewModel _oleBaseComponentViewModel;
        private readonly Action<bool> _setVisibility;
        private readonly bool _originalVisibility;
        private readonly string _name;

        public ToggleSectionVisibilityCommand(OleBaseComponentViewModel oleBaseComponentViewModel, bool isInputSection)
        {
            _oleBaseComponentViewModel = oleBaseComponentViewModel;
            _name = string.Format("Toggle {0} Section State", isInputSection ? "Input" : "Output");
            _originalVisibility = isInputSection ? _oleBaseComponentViewModel.IsInputSectionVisible : _oleBaseComponentViewModel.IsOutputSectionVisible;
            _setVisibility = isInputSection
                ? visibility => _oleBaseComponentViewModel.IsInputSectionVisible = visibility
                : visibility => _oleBaseComponentViewModel.IsOutputSectionVisible = visibility;
        }

        public string Name => _name;

        public bool Do()
        {
            _setVisibility(!_originalVisibility);
            return true;
        }

        public void Undo()
        {
            _setVisibility(_originalVisibility);
        }

        public void Redo()
        {
            Do();
        }
    }

    [global::Quire.Mirror.MirrorOf("Ptc.Controls.ExcelComponent.ViewModel.OleBaseComponentViewModel+PasteOleComponentItemsCommand, Ptc.Controls.ExcelComponent")]
    public partial class PasteOleComponentItemsCommand : PasteMathboardItemsCommand
    {
        public PasteOleComponentItemsCommand(IOleBaseComponentViewModel viewModel, string commandName, IDictionary<IWhiteboardItem, Point> pasteItemsAtLocation)
            : base(viewModel, commandName, pasteItemsAtLocation)
        {
        }

        private OleBaseComponentViewModel OleBaseComponentViewModel => _viewModel as OleBaseComponentViewModel;

        protected override bool DoWithResize()
        {
            double inputsHeight;
            Point insertionPoint = OleBaseComponentViewModel.InsertionPoint;
            if (insertionPoint.Y < OleBaseComponentViewModel.OleContainerItemTop)
            {
                inputsHeight = OleBaseComponentViewModel.InputSectionActualHeight;
                _itemsAtLocation.Values.Each(itemLocation =>
                {
                    inputsHeight = Math.Max(inputsHeight, itemLocation.Y + 1 + OleBaseComponentViewModel.Grid.GridCellSize.Height / 2);
                });
                if (inputsHeight > OleBaseComponentViewModel.InputSectionActualHeight)
                {
                    OleBaseComponentViewModel.OleContainerItemTop = inputsHeight;
                    inputsHeight = OleBaseComponentViewModel.OleContainerItemTop;
                    double inputsHeightDelta = inputsHeight - OleBaseComponentViewModel.InputSectionActualHeight;
                    OleBaseComponentViewModel.InputSectionActualHeight = inputsHeight;
                    Size newSize = new Size(OleBaseComponentViewModel.ContentWidth, OleBaseComponentViewModel.ContentHeight + inputsHeightDelta);
                    OleBaseComponentViewModel.FireChildCausedResize(OleBaseComponentViewModel.ContentSize, newSize);
                    CommandBuffer.ExecuteAndAttach(new WhiteboardViewModel.MoveItemsCommand(ViewModel, new Vector(0.0, inputsHeightDelta), true, OleBaseComponentViewModel.OutputItems));
                }
            }
            return base.DoWithResize();
        }
    }
}
