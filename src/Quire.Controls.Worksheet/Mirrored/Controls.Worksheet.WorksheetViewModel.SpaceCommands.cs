using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Quire.Controls.Core;
using Quire.Controls.Core.Whiteboard;
using Quire.Controls.Worksheet;
using Quire.Core;

namespace Quire.Controls.Worksheet;

internal partial class WorksheetViewModel
{
    internal partial class InsertSpaceCommand
    {
        public InsertSpaceCommand(IWorksheetViewModel viewModel, int numberOfLines, bool pushInsertionPoint)
            : this(viewModel, numberOfLines, pushInsertionPoint, new CreationInfo())
        {
        }

        [global::Quire.Mirror.MirrorStub]
        public InsertSpaceCommand(IWorksheetViewModel viewModel, int numberOfLines, bool pushInsertionPoint, CreationInfo creationInfo)
            : base(viewModel, "InsertSpaceCommand")
            => throw global::Quire.Mirror.MirrorStub.NotImplemented();
        public override bool Do()
        {
            ShowWaitCursor(() =>
            {
                BaseDo();
                InsertSpace();
            });
            if (_moveCommand == null)
            {
                return _passedPageBreak != null;
            }
            return true;
        }

        public override void Undo()
        {
            ShowWaitCursor(() =>
            {
                BaseUndo();
                if (_moveCommand != null)
                {
                    _moveCommand.Undo();
                }
                if (_moveItemsAfterPageBreakCommand != null)
                {
                    _moveItemsAfterPageBreakCommand.Undo();
                }
                if (_pushPageBreakPageCount > 0)
                {
                    MovePageBreakPositionsBackward(_passedPageBreak, includeStart: true, _pushPageBreakPageCount);
                }
                if (_pushInsertionPoint)
                {
                    _viewModel.InsertionPoint = _referencePoint;
                }
            });
        }

        public override void Redo()
        {
            ShowWaitCursor(() =>
            {
                BaseRedo();
                InsertSpace();
            });
        }

        private void InsertSpace()
        {
            if (_pushPageBreakPageCount > 0)
            {
                MovePageBreakPositionsForward(_passedPageBreak, includeStart: true, _pushPageBreakPageCount);
            }
            if (_moveItemsAfterPageBreakCommand != null)
            {
                _moveItemsAfterPageBreakCommand.Do();
            }
            if (_moveCommand != null)
            {
                _moveCommand.Do();
            }
            if (_pushInsertionPoint)
            {
                _viewModel.InsertionPoint = _referencePoint + _offset;
            }
        }

        private IWorksheetPageBreak GetPassedPageBreak()
        {
            IWorksheetPageBreak firstPageBreak = ViewModel.PageBreaks
                .OrderBy(pageBreak => _viewModel.WorksheetContent.GetItemLocation(pageBreak).Y)
                .FirstOrDefault(pageBreak => _viewModel.WorksheetContent.GetItemLocation(pageBreak).Y.IsGreaterThan(_referencePoint.Y));
            IEnumerable<IWhiteboardItem> items = _viewModel.WorksheetItems
                .Where(item => _viewModel.WorksheetContent.GetItemLocation(item).Y.IsGreaterThanOrEqual(_referencePoint.Y));

            if (firstPageBreak != null)
            {
                double nextPageBreakLocationY;
                nextPageBreakLocationY = _viewModel.WorksheetContent.GetItemLocation(firstPageBreak).Y;
                items = items.Where(item =>
                    _viewModel.WorksheetContent.GetItemLocation(item).Y.IsLessThan(nextPageBreakLocationY));

                if (!items.Any() && !_ignoreIfEncounteredPagBreakBeforeItem &&
                    (_referencePoint.Y + _offset.Y).IsGreaterThanOrEqual(nextPageBreakLocationY))
                {
                    return firstPageBreak;
                }
            }

            foreach (IWhiteboardItem item in items)
            {
                double startHeight = _viewModel.WorksheetContent.GetItemLocation(item).Y;
                double endHeight = startHeight + _offset.Y;
                IWorksheetPageBreak pageBreak = ViewModel.PageBreaks
                    .OrderBy(candidate => _viewModel.WorksheetContent.GetItemLocation(candidate).Y)
                    .FirstOrDefault(candidate =>
                    {
                        double candidateY = _viewModel.WorksheetContent.GetItemLocation(candidate).Y;
                        return startHeight.IsLessThan(candidateY) && candidateY.IsLessThanOrEqual(endHeight);
                    });
                if (pageBreak != null)
                {
                    return pageBreak;
                }
            }

            return null;
        }
        private bool BaseDo() => base.Do();
        private void BaseUndo() => base.Undo();
        private void BaseRedo() => base.Redo();
    }

    internal partial class RemoveSpaceCommand
    {
        [global::Quire.Mirror.MirrorStub]
        public RemoveSpaceCommand(IWorksheetViewModel viewModel, int numberOfLines, Direction direction, Point? referencePoint = null)
            : base(viewModel, "RemoveSpaceCommand")
            => throw global::Quire.Mirror.MirrorStub.NotImplemented();
        public override bool Do()
        {
            base.Do();
            return RemoveSpace();
        }

        public override void Undo()
        {
            base.Undo();
            if (_nextPageBreak != null && _pullPageBreakPageCount > 0)
            {
                MovePageBreakPositionsForward(_nextPageBreak, includeStart: true, _pullPageBreakPageCount);
            }
            ViewModel.PageBreaks.AddRange(_pageBreaksToRemove);
            if (_moveItemsAfterPageBreakCommand != null)
            {
                _moveItemsAfterPageBreakCommand.Undo();
            }
            if (_moveCommand != null)
            {
                _moveCommand.Undo();
            }
            if (_useInsertionPoint)
            {
                _viewModel.InsertionPoint = _referencePoint;
            }
        }

        public override void Redo()
        {
            base.Redo();
            RemoveSpace();
        }

        private bool RemoveSpace()
        {
            if (_moveCommand != null)
            {
                _moveCommand.Do();
            }
            if (_moveItemsAfterPageBreakCommand != null)
            {
                _moveItemsAfterPageBreakCommand.Do();
            }
            ViewModel.PageBreaks.RemoveRange(_pageBreaksToRemove);
            if (_nextPageBreak != null && _pullPageBreakPageCount > 0)
            {
                MovePageBreakPositionsBackward(_nextPageBreak, includeStart: true, _pullPageBreakPageCount);
            }
            if (_useInsertionPoint)
            {
                if (_referencePointOffset.IsLessThan(0.0))
                {
                    _viewModel.InsertionPoint = _referencePoint + new Vector(0.0, _referencePointOffset);
                }
                else
                {
                    _viewModel.InsertionPoint = _referencePoint;
                    IWhiteboardItem item = GetItemAtLocation(_viewModel.InsertionPoint);
                    if (item != null && DebugTools.DevAssert(ItemManager.GetCanActivate(item), null).Passed)
                    {
                        item.NavigateIntoItem(Direction.Down);
                    }
                }
            }
            _viewModel.PageManager.RemoveEmptyPagesAfterLocation(
                _referencePoint + new Vector(0.0, _referencePointOffset));
            if (_moveCommand == null && !_pageBreaksToRemove.Any())
            {
                return _pullPageBreakPageCount > 0;
            }
            return true;
        }

        private IList<IWorksheetPageBreak> GetPageBreaksToRemove()
        {
            double upperBoundary = _direction == Direction.Up
                ? _referencePoint.Y + _offset.Y
                : _referencePoint.Y;
            double lowerBoundary = _direction == Direction.Up
                ? _referencePoint.Y
                : _referencePoint.Y + -_offset.Y;

            IWhiteboardItem item = ViewModel._model.FirstItemInDirection(
                _viewModel.WorksheetItems,
                _direction == Direction.Down ? Direction.Right : Direction.Left,
                _referencePoint);
            if (item != null)
            {
                if (_direction == Direction.Down)
                {
                    lowerBoundary = Math.Min(lowerBoundary, _viewModel.WorksheetContent.GetItemLocation(item).Y);
                }
                else
                {
                    upperBoundary = Math.Max(upperBoundary, _viewModel.WorksheetContent.GetItemLocation(item).Y);
                }
            }

            return ViewModel.PageBreaks.Where(pageBreak =>
            {
                Point itemLocation = _viewModel.WorksheetContent.GetItemLocation(pageBreak);
                return itemLocation.Y.IsGreaterThan(upperBoundary) && itemLocation.Y.IsLessThanOrEqual(lowerBoundary);
            }).ToList();
        }
        private double GetOffsetForPageBreakRemoval()
        {
            Func<IWhiteboardItem, double> itemBottom = item =>
            {
                Point itemLocation = _viewModel.WorksheetContent.GetItemLocation(item);
                double alignedTop = itemLocation.Y + item.VerticalAlignmentOffset;
                Size renderSize = ItemManager.GetRenderSize(item);
                return alignedTop + renderSize.Height;
            };
            IEnumerable<IWhiteboardItem> itemsBeforeReference = _viewModel.WorksheetItems.Where(item =>
            {
                Point itemLocation = _viewModel.WorksheetContent.GetItemLocation(item);
                double itemY = itemLocation.Y;
                itemLocation = _referencePoint;
                return itemY.IsLessThan(itemLocation.Y);
            });
            double pageBodyHeight = _viewModel.PageLayout.PageBodyHeight;
            if (itemsBeforeReference.Any())
            {
                IWhiteboardItem lastItem = itemsBeforeReference.OrderBy(item => itemBottom).Last();
                return Math.Max(-pageBodyHeight, itemBottom(lastItem) - _referencePoint.Y);
            }
            return -pageBodyHeight;
        }
        private double LimitOffsetBasedOnItems()
        {
            double limitedOffset;
            double movedItemBoundary;
            double unmovedItemBoundary;
            IEnumerable<IWhiteboardItem> items;
            IEnumerable<IWhiteboardItem> itemsInDirection;
            double height;
            Vector offset;
            Direction direction;
            Point referencePoint;

            offset = _offset;
            limitedOffset = -offset.Y;
            movedItemBoundary = 0.0;
            unmovedItemBoundary = 0.0;
            items = _viewModel.WorksheetItems.Except(_movedItems);
            Func<IWhiteboardItem, Direction, double> getItemEdge = (item, direction) =>
            {
                double itemEdge = direction == Direction.Up
                    ? ItemManager.GetItemTop(item)
                    : ItemManager.GetItemBottom(item);
                if (ItemManager.GetCanActivate(item))
                {
                    return itemEdge;
                }

                Point nearestIntersection = _viewModel.WorksheetGrid.GetNearestIntersectionInDirectionIgnoringRestrictedAreas(
                    new Point(0.0, itemEdge), direction);
                return nearestIntersection.Y;
            };

            direction = _direction;
            switch (direction)
            {
                case Direction.Down:
                {
                    movedItemBoundary = _movedItems.Any()
                        ? _movedItems.Min(item => getItemEdge(item, Direction.Up))
                        : (referencePoint = _referencePoint).Y + limitedOffset;

                    itemsInDirection = items.Where(item =>
                    {
                        double itemY = _viewModel.WorksheetContent.GetItemLocation(item).Y;
                        return itemY.IsLessThanOrEqual(_referencePoint.Y);
                    });
                    unmovedItemBoundary = itemsInDirection.Any()
                        ? Math.Max(
                            (referencePoint = _referencePoint).Y,
                            itemsInDirection.Max(item => getItemEdge(item, Direction.Down)))
                        : (referencePoint = _referencePoint).Y;

                    break;
                }
                case Direction.Up:
                {
                    movedItemBoundary = _movedItems.Any()
                        ? Math.Min(
                            (referencePoint = _referencePoint).Y,
                            _movedItems.Min(item => getItemEdge(item, Direction.Up)))
                        : (referencePoint = _referencePoint).Y;

                    itemsInDirection = items.Where(item =>
                    {
                        double itemY = _viewModel.WorksheetContent.GetItemLocation(item).Y;
                        return itemY.IsLessThan(_referencePoint.Y);
                    });
                    unmovedItemBoundary = itemsInDirection.Any()
                        ? itemsInDirection.Max(item => getItemEdge(item, Direction.Down))
                        : 0.0;
                    break;
                }
            }

            limitedOffset = Math.Min(limitedOffset, movedItemBoundary - unmovedItemBoundary);
            if (limitedOffset.IsLessThan(0.0))
            {
                limitedOffset = 0.0;
            }

            height = _viewModel.PageLayout.GridCellSize.Height;
            return -((limitedOffset / height).Floor() * height);
        }
        private IWhiteboardItem GetItemAtLocation(Point location)
        {
            return _viewModel.WorksheetItems.FirstOrDefault(item =>
            {
                Point itemLocation = _viewModel.WorksheetContent.GetItemLocation(item);
                itemLocation.Offset(0.0, item.VerticalAlignmentOffset);
                Size renderSize = ItemManager.GetRenderSize(item);
                return new Rect(itemLocation, renderSize).Contains(location);
            });
        }
    }
}
