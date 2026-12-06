using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Quire.Controls.Core;
using Quire.Controls.Core.Whiteboard;
using Quire.Controls.Worksheet;
using Quire.Undo;

namespace Quire.Controls.Worksheet;

internal partial class WorksheetViewModel
{
    internal partial interface IAffectsPagebreaksCommand
    {
        void MovePageBreakPositionsForward(IWorksheetPageBreak pageBreak, bool includeStart, int pageCount);

        void MovePageBreakPositionsBackward(IWorksheetPageBreak pageBreak, bool includeStart, int pageCount);

        IEnumerable<IWhiteboardItem> GetItemsBeforePageBreak(Point? referencePoint);
    }

    internal partial class MoveItemsCommand
    {
        private readonly WorksheetControlContent.MoveItemsCommand _contentMoveCommand;
        private readonly ICollection<IWhiteboardItem> _itemsToMove;
        private Vector _offset;
        private readonly PageLayoutMode _layout;
        private readonly bool _bringItemsIntoView;

        public bool AssertOnRestrictedItemLocations
        {
            get => _contentMoveCommand.AssertOnRestrictedItemLocations;
            set => _contentMoveCommand.AssertOnRestrictedItemLocations = value;
        }

        public MoveItemsCommand(IWorksheetViewModel viewModel, Vector offset, IEnumerable<IWhiteboardItem> itemsToMove)
            : this(viewModel, offset, itemsToMove, bringItemsIntoView: false)
        {
        }

        public MoveItemsCommand(IWorksheetViewModel viewModel, Vector offset, IEnumerable<IWhiteboardItem> itemsToMove, bool bringItemsIntoView)
            : base(viewModel, "WorksheetMoveItemsCommand")
        {
            _itemsToMove = itemsToMove as ICollection<IWhiteboardItem> ?? itemsToMove.ToList();
            _offset = offset;
            _layout = _viewModel.WorksheetPageLayoutMode;
            _bringItemsIntoView = bringItemsIntoView;
            _contentMoveCommand = new WorksheetControlContent.MoveItemsCommand(ViewModel.WorksheetContent, _offset, _itemsToMove);
        }

        public MoveItemsCommand(IWorksheetViewModel viewModel, IDictionary<IWhiteboardItem, Vector> itemOffsetMap)
            : this(viewModel, itemOffsetMap, bringItemsIntoView: false)
        {
        }

        public MoveItemsCommand(IWorksheetViewModel viewModel, IDictionary<IWhiteboardItem, Vector> itemOffsetMap, bool bringItemsIntoView)
            : base(viewModel, "WorksheetMoveItemsCommand")
        {
            _itemsToMove = itemOffsetMap.Keys;
            _layout = _viewModel.WorksheetPageLayoutMode;
            _bringItemsIntoView = bringItemsIntoView;
            _contentMoveCommand = new WorksheetControlContent.MoveItemsCommand(ViewModel.WorksheetContent, itemOffsetMap);
        }

        public override bool Do()
        {
            base.Do();
            return MoveItems();
        }

        public override void Undo()
        {
            base.Undo();
            _viewModel.WorksheetPageLayoutMode = _layout;
            _itemsToMove.Each(ViewModel.RemoveGridRestrictedAreaForItem);
            _contentMoveCommand.Undo();
            _itemsToMove.Each(ViewModel.UpdateGridRestrictedAreaForItem);
            if (_bringItemsIntoView)
            {
                ViewModel.VisualHelper.BringItemsBoundingBoxIntoView(_itemsToMove, _viewModel.WorksheetPageLayoutMode);
                ViewModel.ActivePage = ViewModel._pageManager.GetItemPage(_itemsToMove.First());
            }
        }

        public override void Redo()
        {
            base.Redo();
            MoveItems();
        }

        private bool MoveItems()
        {
            _itemsToMove.Each(ViewModel.RemoveGridRestrictedAreaForItem);
            bool result = _contentMoveCommand.Do();
            _itemsToMove.Each(ViewModel.UpdateGridRestrictedAreaForItem);
            IEnumerable<IWhiteboardItem> nonPageWideItems = _itemsToMove.Where(item => !(item is IPageWideSizable));
            if (_viewModel.WorksheetPageLayoutMode == PageLayoutMode.PageMode && nonPageWideItems.Count() > 0)
            {
                double leftmostX = nonPageWideItems.Min(item => _viewModel.WorksheetContent.GetItemLocation(item).X);
                if (DoubleComparer.DefaultDoubleComparer.Compare(leftmostX, _viewModel.PageLayout.PageBodyWidth) > 0 && _bringItemsIntoView)
                {
                    _viewModel.WorksheetPageLayoutMode = PageLayoutMode.DraftMode;
                    ItemManager.BlockUntilLoaded();
                }
            }
            if (_bringItemsIntoView)
            {
                ViewModel.VisualHelper.BringItemsBoundingBoxIntoView(_itemsToMove, _viewModel.WorksheetPageLayoutMode);
                List<IWhiteboardItem> selectedItems = new List<IWhiteboardItem>(ViewModel.SelectedItems);
                ViewModel.ActivePage = ViewModel._pageManager.GetItemPage(_itemsToMove.First());
                IList<IWhiteboardItem> itemsToAdd = new List<IWhiteboardItem>();
                selectedItems.Each(item =>
                {
                    if (ViewModel.SelectedItems.Contains(item))
                    {
                        ItemManager.SelectItem(item);
                    }
                    else
                    {
                        itemsToAdd.Add(item);
                    }
                });
                ViewModel.SelectItems(itemsToAdd);
            }
            return result;
        }
    }

    internal partial class WorksheetCommandThatAffectsPageBreaks
    {
        protected const double CustomEpsilon = 0.0001d;

        public WorksheetCommandThatAffectsPageBreaks(IWorksheetViewModel viewModel, string name)
            : base(viewModel, name)
        {
        }

        public void MovePageBreakPositionsForward(IWorksheetPageBreak pageBreak, bool includeStart, int pageCount = 1)
        {
            if (pageCount == 0)
            {
                return;
            }

            Point itemLocation = _viewModel.WorksheetContent.GetItemLocation(pageBreak);
            double offset = _viewModel.PageLayout.PageBodyHeight * pageCount;
            foreach (IWorksheetPageBreak currentPageBreak in ViewModel.PageBreaks)
            {
                if (currentPageBreak == pageBreak && !includeStart)
                {
                    continue;
                }

                Point currentLocation = _viewModel.WorksheetContent.GetItemLocation(currentPageBreak);
                if (currentLocation.Y.IsGreaterThanOrEqual(itemLocation.Y))
                {
                    _viewModel.WorksheetContent.SetItemLocation(currentPageBreak, new Point(currentLocation.X, currentLocation.Y + offset));
                    currentPageBreak.NextPage += pageCount;
                    _viewModel.Pages.Count.UpTo(currentPageBreak.NextPage, _ => _viewModel.PageManager.AppendNewPage());
                    ViewModel.SetPagebreakVisualOffset(currentPageBreak);
                }
            }
        }

        public void MovePageBreakPositionsBackward(IWorksheetPageBreak pageBreak, bool includeStart, int pageCount = 1)
        {
            if (pageCount == 0)
            {
                return;
            }

            Point itemLocation = _viewModel.WorksheetContent.GetItemLocation(pageBreak);
            double offset = _viewModel.PageLayout.PageBodyHeight * pageCount;
            foreach (IWorksheetPageBreak currentPageBreak in ViewModel.PageBreaks)
            {
                if (currentPageBreak == pageBreak && !includeStart)
                {
                    continue;
                }

                Point currentLocation = _viewModel.WorksheetContent.GetItemLocation(currentPageBreak);
                if (currentLocation.Y.IsGreaterThanOrEqual(itemLocation.Y))
                {
                    _viewModel.WorksheetContent.SetItemLocation(currentPageBreak, new Point(currentLocation.X, currentLocation.Y - offset));
                    currentPageBreak.NextPage -= pageCount;
                    ViewModel.SetPagebreakVisualOffset(currentPageBreak);
                }
            }
        }

        public IEnumerable<IWhiteboardItem> GetItemsBeforePageBreak(Point? referencePoint = null)
        {
            if (ViewModel.PageBreaks.IsEmpty())
            {
                return _viewModel.WorksheetItems;
            }
            Point reference = referencePoint ?? _viewModel.InsertionPoint;
            IEnumerable<IWorksheetPageBreak> laterPageBreaks = ViewModel.PageBreaks
                .OrderBy(pageBreak => _viewModel.WorksheetContent.GetItemLocation(pageBreak).Y)
                .Where(pageBreak => _viewModel.WorksheetContent.GetItemLocation(pageBreak).Y.IsGreaterThan(reference.Y));
            if (!laterPageBreaks.Any())
            {
                return _viewModel.WorksheetItems
                    .Where(item => _viewModel.WorksheetContent.GetItemLocation(item).Y.IsGreaterThanOrEqual(reference.Y));
            }
            double nextPageBreakHeight = laterPageBreaks.Min(pageBreak => _viewModel.WorksheetContent.GetItemLocation(pageBreak).Y);
            return _viewModel.WorksheetItems
                .Where(item => _viewModel.WorksheetContent.GetItemLocation(item).Y.IsLessThan(nextPageBreakHeight, CustomEpsilon));
        }
    }

    internal partial class PageBreakCommand
    {
        private readonly Point _startLocation;

        private readonly Point _newInsertionPoint;

        private IWorksheetPage _createdPage;

        private readonly IWorksheetPageBreak _pageBreak;

        private readonly MoveItemsCommand _moveItemsBeforeNextPageBreakCommand;

        private readonly MoveItemsCommand _moveItemsAfterNextPageBreakCommand;

        public PageBreakCommand(IWorksheetViewModel viewModel)
            : this(viewModel, viewModel.InsertionPoint)
        {
        }

        [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Three measured shapes for the Point overload (this round). Natural conditional Where: first difference at #34 (the if (whiteboardItem != null) block loads the Point twice where Mathcad loads it once). Explicit if/else for enumerable2: same. Reading _startLocation.X in that block: field accesses differ at #6, first difference at #34.")]
        public PageBreakCommand(IWorksheetViewModel viewModel, Point location)
            : base(viewModel, "WorksheetPageBreakCommand")
        {
            throw global::Quire.Mirror.MirrorStub.NotImplemented();
        }

        public override bool Do()
        {
            base.Do();
            InsertThePageBreak();
            return true;
        }

        public override void Undo()
        {
            base.Undo();
            if (_moveItemsBeforeNextPageBreakCommand != null)
            {
                _moveItemsBeforeNextPageBreakCommand.Undo();
            }
            if (_moveItemsAfterNextPageBreakCommand != null)
            {
                _moveItemsAfterNextPageBreakCommand.Undo();
            }
            ViewModel.PageBreaks.Remove(_pageBreak);
            _viewModel.InsertionPoint = _startLocation;
            MovePageBreakPositionsBackward(_pageBreak, includeStart: false);
        }

        public override void Redo()
        {
            base.Redo();
            InsertThePageBreak();
        }

    }

}
