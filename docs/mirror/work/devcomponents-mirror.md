# DevComponents.WpfRibbon / WpfDock mirror

Owner: devcomponents-mirror worker. Branch: `feature/devcomponents-mirror-20261128`.

Batch 1 (MemberGen, D33): Dock 242 mechanical members, Ribbon 559. Release IL PASS
(Dock 350 checked, Ribbon 782 checked, 0 failures). MemberGen now resolves `source-layout.json`,
treats both projects as assigned assemblies, and leaves explicit-interface-implementation
stubs and incomplete types to manual work.

Batch 2 (hand-written): Dock interfaces (IDockWindowGroup, ITabManager, ITabSelector, IDockSiteLayoutSerializer, IDockOperations), WinApi, ColorBlendFactory, three skin InitializeComponent/Connect, DockHint.HitTest, DockWindowInfo.FromDockWindow, DockHintWindow.GetAdornerLayer: 44 members, Release IL PASS (394 checked). Skin XAML resources still to author.

Batch 3 (DockSite): 71 hand-written members exact (Release IL 465 checked). DockSite still stubbed (IL mismatch): MeasureArrange, StartDockWindowDrag, UpdateMouseOverDockHint, SaveCurrentDockInfo(3 args), GetDockPosition, DockWindowInternal, SetAutoHide, ExecuteDockAsDocumentWindow, OpenAutoHidePopup(dw, bool).

Batch 4 (Dock adorners, DockTabPanel, SnapshotImage, DockLocalization): 50 members exact (Release IL 515 checked).

Batch 5 (DockSite remaining 9, DockLocalization connectors, XAML helper, Resources.ResourceManager, IsStringTypeConverter.Convert): all Dock stubs implemented except those parked MirrorBlocked (DockWindow.OnMouseLeave/OnAutoHideOpenChanged, DockWindowGroup.ItemsTabSelector/SelectPreviousTab/SelectNextTab, FloatingWindow.OnSourceInitialized/UpdateCanClose, SplitPanel.MeasureArrange): Roslyn vs older-compiler IL shapes. Skin XAML resources still to author.

Batch 5 (Dock skins, localization, parked retries): skin and localization XAML authored (runtime-identical to the originals), DockLocalization ctor, DockWindow.OnMouseLeave and DockWindowGroup.ItemsTabSelector/SelectPreviousTab/SelectNextTab exact.
Still parked (MirrorBlocked): DockWindow.OnAutoHideOpenChanged (Mathcad keeps dead ldfld/ldc.i4.2/pop reads), FloatingWindow.OnSourceInitialized and UpdateCanClose (callvirt on `new WindowInteropHelper(this).Handle`; Roslyn emits call, `?? null` emits a dup/brtrue), SplitPanel.MeasureArrange (InternalChildren result left on the stack).

Batch 6 (Ribbon, 20 types): NavigationPane customize dialog/button/panel/splitter, QatCustomizeButton, SuperToolTip, ButtonDropDown command/extender/automation peer/auto-size bag, CollapsedRibbonBar button/panel/control, KeyTipsAdorner, CloningMachine, TitlePanel, BasePopupControl, HeaderedPopupControl, RoutedEventHandlerCloner, RibbonCommandManager exact. Ribbon window XAML (e.g. navigationpanecustomizedialog.xaml) is not authored.

Remaining:
RibbonBackgroundChrome, WinApi, RibbonWindow, ...); XAML InitializeComponent/Connect pending.
Consumer switch (Quire, Controls*, Plots) from install references to ProjectReference pending.
