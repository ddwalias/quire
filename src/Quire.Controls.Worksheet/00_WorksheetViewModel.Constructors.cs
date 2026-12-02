// Keep this prefix so the primary constructor's compiler-generated lambda keeps Mathcad ordinal 0.
using System.ComponentModel;
using Quire.Controls.Core;

namespace Quire.Controls.Worksheet;

internal partial class WorksheetViewModel
{
    [EditorBrowsable(EditorBrowsableState.Never)]
    public WorksheetViewModel(global::Quire.Controls.Worksheet.IWorksheetModel model, global::Quire.Controls.Core.IRestrictedAreaAlignmentGrid grid, global::Quire.Controls.Worksheet.IWorksheetContent content, global::Quire.Controls.Worksheet.IWorksheetPageManager pageManager, global::Quire.Controls.Worksheet.IWorksheetPasteHandler pasteHandler)
    {
        _worksheetMouseDownHandler = new WorksheetMouseDownHandler(this);
        _model = model;
        _worksheetGrid = grid;
        _pageManager = pageManager;
        _pasteHandler = pasteHandler;
        _textStylesManager = new TextStylesCollectionManager();
        WorksheetContent = content;
        Initialize();
    }
}
