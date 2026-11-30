-- Authored Mpl source for EfiSymbolicsLabels.
module EfiSymbolicsLabels (EfiSymbolicsLabels.label_vector,EfiSymbolicsLabels.label_list,EfiSymbolicsLabels.Label(FUNCTION),EfiSymbolicsLabels.Label(VARIABLE),EfiSymbolicsLabels.Label(CONSTANT),EfiSymbolicsLabels.Label(UNIT),EfiSymbolicsLabels.Label(Label),EfiSymbolicsLabels.Label(..),EfiSymbolicsLabels.LabelSet(..),EfiSymbolicsLabels.mangle_labeled_for_mupad,EfiSymbolicsLabels.unmangle_labeled_from_mupad,EfiSymbolicsLabels.mangle_labeled_for_axiom,EfiSymbolicsLabels.unmangle_labeled_from_axiom,EfiSymbolicsLabels.xml_labels_attribute_value,EfiSymbolicsLabels.rl_labels_value,EfiSymbolicsLabels.get_numeric_labels,EfiSymbolicsLabels.ltostr,EfiSymbolicsLabels.intern_labels,EfiSymbolicsLabels.make_labels,EfiSymbolicsLabels.unify_labels,EfiSymbolicsLabels.has_label,EfiSymbolicsLabels.lset_empty,EfiSymbolicsLabels.lset_wild,EfiSymbolicsLabels.is_unit_symbol,EfiSymbolicsLabels.labels_in_symbolics,EfiSymbolicsLabels.units_in_symbolics,EfiSymbolicsLabels.constants_in_symbolics,EfiSymbolicsLabels.mangle_units_for_mupad) where
{
 label_vector :: EfiSymbolicsLabels.LabelSet->Mpl.Vector Mpl.String @ "instance[utl-mgd]utl_mgd.LabelSet::ToVector()";
 label_list :: EfiSymbolicsLabels.LabelSet->[Mpl.String] @ "EfiSymbolicsLabels.label_list";
 data Label = FUNCTION | VARIABLE | CONSTANT | UNIT | Label Mpl.String;
 data LabelSet;
 mangle_labeled_for_mupad :: Mpl.String->Mpl.String @ "[efisymbolics_]Efi.LabelUtils::MangleLabeledForMupad";
 unmangle_labeled_from_mupad :: Mpl.String->Mpl.String @ "[efisymbolics_]Efi.LabelUtils::UnmangleLabeledFromMupad";
 mangle_labeled_for_axiom :: Mpl.String->Mpl.String @ "[efisymbolics_]Efi.LabelUtils::MangleLabeledForAxiom";
 unmangle_labeled_from_axiom :: Mpl.String->Mpl.String @ "[efisymbolics_]Efi.LabelUtils::UnmangleLabeledFromAxiom";
 xml_labels_attribute_value :: EfiSymbolicsLabels.LabelSet->Mpl.String @ "[efisymbolics_]Efi.LabelUtils::XmlLabelsAttributeValue";
 rl_labels_value :: EfiSymbolicsLabels.LabelSet->Mpl.String @ "[efisymbolics_]Efi.LabelUtils::RLLabelsValue";
 get_numeric_labels :: Mpl.String->Mpl.NullOr EfiSymbolicsLabels.LabelSet @ "[efisymbolics_]Efi.LabelUtils::GetNumericLabels";
 ltostr :: EfiSymbolicsLabels.Label->Mpl.String @ "EfiSymbolicsLabels.ltostr";
 intern_labels :: Mpl.Vector Mpl.String->Mpl.Bool->EfiSymbolicsLabels.LabelSet @ "EfiSymbolicsLabels.intern_labels";
 make_labels :: [EfiSymbolicsLabels.Label]->Mpl.Bool->EfiSymbolicsLabels.LabelSet @ "EfiSymbolicsLabels.make_labels";
 unify_labels :: EfiSymbolicsLabels.LabelSet->EfiSymbolicsLabels.LabelSet->Mpl.Bool @ "EfiSymbolicsLabels.unify_labels";
 has_label :: Mpl.String->EfiSymbolicsLabels.LabelSet->Mpl.Bool @ "EfiSymbolicsLabels.has_label";
 lset_empty :: EfiSymbolicsLabels.LabelSet->Mpl.Bool @ "EfiSymbolicsLabels.lset_empty";
 lset_wild :: EfiSymbolicsLabels.LabelSet->Mpl.Bool @ "EfiSymbolicsLabels.lset_wild";
 is_unit_symbol :: Mpl.String->Mpl.Bool @ "EfiSymbolicsLabels.is_unit_symbol";
 labels_in_symbolics :: ()->Mpl.Bool @ "EfiSymbolicsLabels.labels_in_symbolics";
 units_in_symbolics :: ()->Mpl.Bool @ "EfiSymbolicsLabels.units_in_symbolics";
 constants_in_symbolics :: ()->Mpl.Bool @ "EfiSymbolicsLabels.constants_in_symbolics";
 mangle_units_for_mupad :: ()->Mpl.Bool @ "EfiSymbolicsLabels.mangle_units_for_mupad";
 import McdRun;
 import MplPrelude;
 import Mpl;
 import MplPrimitives;
}
-- implementation
field $$2p_64afe080
field label_list
field ltostr1
$$2p_64afe08 :: EfiSymbolicsLabels.LabelSet->Mpl.Vector Mpl.String;
static $$2p_64afe080 = delegate $$2p_64afe08
static ltostr1 = delegate ltostr
label_list = $$2p_64afe080
mangle_units_for_mupad unused = if Efi.Symbolics.GetMangleUnitsForMupad 0 then Mpl.Run.True.singleton else null
constants_in_symbolics unused = if Efi.LabelUtils.GetConstantsInSymbolics 0 then Mpl.Run.True.singleton else null
units_in_symbolics unused = if Efi.LabelUtils.GetUnitsInSymbolics 0 then Mpl.Run.True.singleton else null
labels_in_symbolics unused = if Efi.LabelUtils.GetLabelsInSymbolics 0 then Mpl.Run.True.singleton else null
is_unit_symbol value = if Efi.LabelUtils.IsUnitSymbol value then Mpl.Run.True.singleton else null
lset_wild set = if set.Wild() then Mpl.Run.True.singleton else null
lset_empty set = if set.Empty() then Mpl.Run.True.singleton else null
has_label name set = if Efi.LabelUtils.HasLabel name set then Mpl.Run.True.singleton else null
unify_labels left right = if LabelSet._unifies left right then Mpl.Run.True.singleton else null
$$2p_64afe08 set = tail MplPrelude.vfrom (set.ToVector())
intern_labels strings wild = tail LabelTrie.InternLabels strings (McdRun.bi wild)
ltostr label = case label of VARIABLE -> "VARIABLE" | CONSTANT -> "CONSTANT" | UNIT -> "UNIT" | Label name -> name.Field1 | _ -> "FUNCTION"
make_labels labels wild = tail intern_labels (MplPrelude.vector(MplPrelude.map(ltostr1, labels)), wild)
