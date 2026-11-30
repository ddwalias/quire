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
field $$7u_8683e080
field $$7t_8683d481
field i4_in
field $$7r_8683bc82
field $$7s_8683c883
field lexmonad_alts
field $process_set_86792c84
field $$7p_86839e85
field $$7q_8683b086
field lexmonad_do
field $$7o_86838987
field $$7n_86837d88
field list
field $$7m_86836889
field $$7l_86835c810
field cond
field $$7k_86833b811
field $$7j_86832fc12
field mcase
field Format13
field int_to_str
field Concat14

static $$7u_8683e080 = delegate $$7u_8683e08
static $$7t_8683d481 = delegate $$7t_8683d48
static $$7r_8683bc82 : System.Delegate = delegate $$7r_8683bc8
static $$7s_8683c883 = delegate $$7s_8683c88
static $process_set_86792c84 : System.Delegate = delegate $process_set_86792c8
static $$7p_86839e85 : System.Delegate = delegate $$7p_86839e8
static $$7q_8683b086 = delegate $$7q_8683b08
static $$7o_86838987 = delegate $$7o_8683898
static $$7n_86837d88 = delegate $$7n_86837d8
static $$7m_86836889 = delegate $$7m_8683688
static $$7l_86835c810 = delegate $$7l_86835c8
static $$7k_86833b811 = delegate $$7k_86833b8
static $$7j_86832fc12 = delegate $$7j_86832fc
imported Format13 :: Mpl.String->Mpl.Object->Mpl.String @ "System.String::Format";
imported Concat14 :: Mpl.Object->Mpl.Object->Mpl.String @ "System.String::Concat";
static Format13 = delegate System.String.Format
static Concat14 = delegate System.String.Concat

update = i4_in := Mpl.Run.MplFunctionMacro.make "i4_in" $$7t_8683d481;
    lexmonad_alts := Mpl.Run.MplFunctionMacro.make "lexmonad_alts" $$7s_8683c883;
    lexmonad_do := Mpl.Run.MplFunctionMacro.make "lexmonad_do" $$7q_8683b086;
    list := Mpl.Run.MplFunctionMacro.make "list" $$7n_86837d88;
    cond := Mpl.Run.MplFunctionMacro.make "cond" $$7l_86835c810;
    mcase := Mpl.Run.MplFunctionMacro.make "mcase" $$7j_86832fc12;
    int_to_str := (Format13).Call_1 "{0:d}"

$$7t_8683d48 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$7u_8683e08 :: Mpl.Object->Mpl.Object->Mpl.Object;
process_alts :: Mpl.Object->Mpl.Object->Mpl.Object;
$$7r_8683bc8 :: Mpl.Object->Mpl.Object->Mpl.Object->Mpl.Object;
$$7s_8683c88 :: Mpl.Object->Mpl.Object->Mpl.Object;
nullp value = case value of Nul -> Mpl.Run.True.singleton | _ -> null
symbol_is value name = case value of Tok token -> case token of Sym symbol -> if (symbol as Object).Equals(name) then Mpl.Run.True.singleton else null | _ -> null | _ -> null
process_monadic :: Mpl.Object->Mpl.Object->Mpl.Object;
$process_set_86792c8 :: Mpl.Object->Mpl.Object->Mpl.Object->Mpl.Object;
$$7p_86839e8 :: Mpl.Object->Mpl.Object->Mpl.Object->Mpl.Object;
$$7q_8683b08 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$7n_86837d8 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$7o_8683898 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$7l_86835c8 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$7m_8683688 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$7j_86832fc :: Mpl.Object->Mpl.Object->Mpl.Object;
$$7k_86833b8 :: Mpl.Object->Mpl.Object;
using_labels_in_symbolics :: Mpl.I4->Mpl.Bool;
bool_from_registry :: Mpl.String->Mpl.Bool->Mpl.Bool;
strcat_l :: Mpl.Object->Mpl.String;

$$7t_8683d48 a b = case b of MplSexpr.Cons(_, rest1) -> case rest1 of MplSexpr.Cons(second, rest2) -> case rest2 of MplSexpr.Cons(third, rest3) -> case rest3 of MplSexpr.Nul -> tail MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (Mpl.Run.Keyword.key 7, 0), new Mpl.Run.Cons (MplMacro.slist (new Mpl.Run.Cons (MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (new MplSexpr.Sym("__v__"), 0), new Mpl.Run.Cons (second, null))), null)), new Mpl.Run.Cons (MplMacro.foldrs $$7u_8683e080 (new MplSexpr.Tok (new MplSexpr.Sym("False"), 0)) third, null)))) | _ -> match_failure | _ -> match_failure | _ -> match_failure | _ -> match_failure
$$7u_8683e08 a b = tail MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (new MplSexpr.Sym("||"), 0), new Mpl.Run.Cons (MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (new MplSexpr.Sym("ib"), 0), new Mpl.Run.Cons (MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (new MplSexpr.Sym("ceq_i4"), 0), new Mpl.Run.Cons (new MplSexpr.Tok (new MplSexpr.Sym("__v__"), 0), new Mpl.Run.Cons (a, null)))), null))), new Mpl.Run.Cons (b, null))))
process_alts alts environment = let saved_alts = alts in tail MplMacro.foldrs (Mpl.Run.Function.closure $$7r_8683bc82 saved_alts 3) Mpl.Run.Nul.singleton environment
$$7r_8683bc8 a b c = case c of MplSexpr.Nul -> b | _ -> tail MplMacro.slist (new Mpl.Run.Cons (a, new Mpl.Run.Cons (b, new Mpl.Run.Cons (c, null))))
$$7s_8683c88 unused alternatives = case alternatives of MplSexpr.Cons(_, rest) -> tail EfiSymbolicsMacros.process_alts (new MplSexpr.Tok (new MplSexpr.Sym("lAlt"), 0)) rest | _ -> match_failure
process_monadic expressions environment =
 let savedExpressions : object = expressions in
 let setClosure : object = Mpl.Run.Function.closure $process_set_86792c84 savedExpressions 3 in
 tail MplMacro.foldrs (Mpl.Run.Function.closure $$7p_86839e85 setClosure 3) Mpl.Run.Nul.singleton environment
$process_set_86792c8 function expression value = case expression of
 MplSexpr.Cons(head, rest1) -> case rest1 of
  MplSexpr.Cons(target, rest2) -> case rest2 of
   MplSexpr.Nul -> if EfiSymbolicsMacros.nullp value then target else tail MplMacro.slist (new Mpl.Run.Cons (function, new Mpl.Run.Cons (target, new Mpl.Run.Cons (MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (Mpl.Run.Keyword.key 6, 0), new Mpl.Run.Cons (MplMacro.slist (new Mpl.Run.Cons (head, null)), new Mpl.Run.Cons (value, null)))), null))))
   | _ -> match_failure
  | _ -> match_failure
 | _ -> match_failure
$$7p_86839e8 function expression value = case expression of
 MplSexpr.Cons(head, rest) -> if EfiSymbolicsMacros.symbol_is head "set" then tail function.Call_2 rest value else tail function.Call_2 (MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (new MplSexpr.Sym("__v__"), 0), new Mpl.Run.Cons (new MplSexpr.Cons (head, rest), null)))) value
 | _ -> tail function.Call_2 (MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (new MplSexpr.Sym("__v__"), 0), new Mpl.Run.Cons (expression, null)))) value
$$7q_8683b08 unused expressions = case expressions of MplSexpr.Cons(_, rest) -> tail EfiSymbolicsMacros.process_monadic (new MplSexpr.Tok (new MplSexpr.Sym("lBind"), 0)) rest | _ -> match_failure
$$7n_86837d8 unused expressions = case expressions of MplSexpr.Cons(_, rest) -> tail MplMacro.foldrs $$7o_86838987 (new MplSexpr.Tok (new MplSexpr.Sym("Nil"), 0)) rest | _ -> match_failure
$$7o_8683898 first second = tail MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (new MplSexpr.Sym(":"), 0), new Mpl.Run.Cons (first, new Mpl.Run.Cons (second, null))))
$$7l_86835c8 unused alternatives = case alternatives of MplSexpr.Cons(_, rest) -> tail MplMacro.foldrs $$7m_86836889 (new MplSexpr.Cons (new MplSexpr.Tok (new MplSexpr.Sym("error"), 0), new MplSexpr.Cons (new MplSexpr.Tok (new MplSexpr.StrCon("no match"), 0), Mpl.Run.Nul.singleton))) rest | _ -> match_failure
$$7m_8683688 input value = case input of MplSexpr.Cons(first, rest1) -> case rest1 of MplSexpr.Cons(second, rest2) -> case rest2 of MplSexpr.Nul -> tail MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (Mpl.Run.Keyword.key 9, 0), new Mpl.Run.Cons (first, new Mpl.Run.Cons (second, new Mpl.Run.Cons (value, null))))) | _ -> match_failure | _ -> match_failure | _ -> match_failure
$$7j_86832fc unused alternatives = case alternatives of MplSexpr.Cons(_, rest1) -> case rest1 of MplSexpr.Cons(head, rest2) -> tail MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (Mpl.Run.Keyword.key 8, 0), new Mpl.Run.Cons (MplMacro.maps $$7k_86833b811 rest2, new Mpl.Run.Cons (MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (new MplSexpr.Sym("match"), 0), new Mpl.Run.Cons (head, null))), null)))) | _ -> match_failure | _ -> match_failure
$$7k_86833b8 pattern = case pattern of MplSexpr.Cons(head, rest1) -> case rest1 of MplSexpr.Cons(second, rest2) -> case rest2 of MplSexpr.Nul -> tail MplMacro.slist (new Mpl.Run.Cons (new MplSexpr.Tok (Mpl.Run.Keyword.key 0, 0), new Mpl.Run.Cons (new MplSexpr.Tok (new MplSexpr.Sym("match"), 0), new Mpl.Run.Cons (MplMacro.slist (new Mpl.Run.Cons (head, null)), new Mpl.Run.Cons (second, null))))) | _ -> match_failure | _ -> match_failure | _ -> match_failure
using_labels_in_symbolics a = null
bool_from_registry name enabled = if Efi.Symbolics.bool_from_registry name (McdRun.bi enabled) then Mpl.Run.True.singleton else null
strcat_l strings = tail MplPrelude.foldl Concat14 "" strings
