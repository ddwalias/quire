-- Authored Mpl source for EfiSymbolicsMacros; unfinished macro bodies are recorded in the lane checkpoint.
module EfiSymbolicsMacros (EfiSymbolicsMacros.cond,EfiSymbolicsMacros.symbol_is,EfiSymbolicsMacros.nullp,EfiSymbolicsMacros.mcase,EfiSymbolicsMacros.list,EfiSymbolicsMacros.process_alts,EfiSymbolicsMacros.lexmonad_alts,EfiSymbolicsMacros.i4_in,EfiSymbolicsMacros.process_monadic,EfiSymbolicsMacros.lexmonad_do,EfiSymbolicsMacros.int_to_str,EfiSymbolicsMacros.get_char,EfiSymbolicsMacros.get_length,EfiSymbolicsMacros.to_string,EfiSymbolicsMacros.strcat,EfiSymbolicsMacros.strcat_l,EfiSymbolicsMacros.bool_from_registry,EfiSymbolicsMacros.using_labels_in_symbolics) where
{
 cond :: Mpl.Macro @ "EfiSymbolicsMacros.cond";
 symbol_is :: MplSexpr.Sexpr->Mpl.String->Mpl.Bool @ "EfiSymbolicsMacros.symbol_is";
 nullp :: MplSexpr.Sexpr->Mpl.Bool @ "EfiSymbolicsMacros.nullp";
 mcase :: Mpl.Macro @ "EfiSymbolicsMacros.mcase";
 list :: Mpl.Macro @ "EfiSymbolicsMacros.list";
 process_alts :: MplSexpr.Sexpr->MplSexpr.Sexpr->MplSexpr.Sexpr @ "EfiSymbolicsMacros.process_alts";
 lexmonad_alts :: Mpl.Macro @ "EfiSymbolicsMacros.lexmonad_alts";
 i4_in :: Mpl.Macro @ "EfiSymbolicsMacros.i4_in";
 process_monadic :: MplSexpr.Sexpr->MplSexpr.Sexpr->MplSexpr.Sexpr @ "EfiSymbolicsMacros.process_monadic";
 lexmonad_do :: Mpl.Macro @ "EfiSymbolicsMacros.lexmonad_do";
 int_to_str :: Mpl.Int->Mpl.String @ "EfiSymbolicsMacros.int_to_str";
 get_char :: Mpl.String->Mpl.I4->Mpl.I4 @ "instance[mscorlib]System.String::get_Chars(System.Int32)";
 get_length :: Mpl.String->Mpl.I4 @ "instance[mscorlib]System.String::get_Length()";
 to_string :: a->Mpl.String @ "virtual System.Object::ToString()";
 strcat :: Mpl.String->Mpl.String->Mpl.String @ "[mscorlib]System.String::Concat(System.Object,System.Object)";
 strcat_l :: [Mpl.String]->Mpl.String @ "EfiSymbolicsMacros.strcat_l";
 bool_from_registry :: Mpl.String->Mpl.Bool->Mpl.Bool @ "EfiSymbolicsMacros.bool_from_registry";
 using_labels_in_symbolics :: Mpl.Int->Mpl.Bool @ "EfiSymbolicsMacros.using_labels_in_symbolics";
 import MplPrelude;
 import MplPrimitives;
 import MplMacro;
 import MplSexpr;
 import McdRun;
 import Mpl;
}
-- implementation
-- [MirrorBlocked] Remaining exports need the original macro expansions and generated closure declarations.
nullp value = case value of Nul -> Mpl.Run.True.singleton | _ -> null
symbol_is value name = case value of Tok token -> case token of Sym symbol -> if (symbol as Object).Equals(name) then Mpl.Run.True.singleton else null | _ -> null | _ -> null
