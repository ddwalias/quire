-- Authored Mpl source for EfiCore.
module EfiCore (EfiCore.op_element_of_C,EfiCore.op_element_of_Q,EfiCore.op_element_of_R,EfiCore.op_element_of_Z,EfiCore.op_element_of,EfiCore.never,EfiCore.mc_IsArray,EfiCore.mc_IsScalar,EfiCore.mc_IsString,EfiCore.mc_IsRange,EfiCore.mc_error,EfiCore.op_lt,EfiCore.op_leq,EfiCore.op_gt,EfiCore.op_geq,EfiCore.op_not,EfiCore.op_xor,EfiCore.op_or,EfiCore.op_and,EfiCore.mc_IsNaN,EfiCore.mc_log,EfiCore.mc_round,EfiCore.mc_strlen,EfiCore.mc_concat,EfiCore.mc_search,EfiCore.mc_signum,EfiCore.mc_substr,EfiCore.mc_num2str,EfiCore.op_conjugate,EfiCore.op_factorial,EfiCore.op_sqrt,EfiCore.op_rootn,EfiCore.op_nthroot,EfiCore.op_add,EfiCore.op_sub,EfiCore.op_negate,EfiCore.mc_angle,EfiCore.mc_arg,EfiCore.mc_asec,EfiCore.mc_asech,EfiCore.mc_ceil,EfiCore.mc_Ceil,EfiCore.mc_ceilMc11,EfiCore.mc_CeilMc11,EfiCore.mc_csc,EfiCore.mc_csch,EfiCore.mc_csgn,EfiCore.mc_erf,EfiCore.mc_erfc,EfiCore.mc_exp,EfiCore.mc_acos,EfiCore.mc_acosh,EfiCore.mc_acot,EfiCore.mc_acoth,EfiCore.mc_acsc,EfiCore.mc_acsch,EfiCore.mc_asin,EfiCore.mc_asinh,EfiCore.mc_atan,EfiCore.mc_atan2,EfiCore.mc_atanh,EfiCore.mc_cnorm,EfiCore.mc_cos,EfiCore.mc_cosh,EfiCore.mc_cot,EfiCore.mc_coth,EfiCore.mc_sin,EfiCore.mc_sinc,EfiCore.mc_sinh,EfiCore.mc_tan,EfiCore.mc_Re,EfiCore.mc_Round,EfiCore.mc_sec,EfiCore.mc_sech,EfiCore.mc_sign,EfiCore.mc_floor,EfiCore.mc_Floor,EfiCore.mc_floorMc11,EfiCore.mc_FloorMc11,EfiCore.mc_Im,EfiCore.mc_ln0,EfiCore.mc_ln,EfiCore.mc_mod,EfiCore.mc_tanh,EfiCore.mc_trunc,EfiCore.mc_Trunc,EfiCore.mc_truncMc11,EfiCore.mc_TruncMc11,EfiCore.mc_sleep,EfiCore.mc_δ,EfiCore.mc_Φ,EfiCore.mc_vec2str,EfiCore.mc_str2vec,EfiCore.mc_str2num,EfiCore.parse_number,EfiCore.set_C,EfiCore.set_Q,EfiCore.set_R,EfiCore.set_Z,EfiCore.zero,EfiCore.op_element_table,EfiCore.mc_ℂ,EfiCore.mc_ℚ,EfiCore.mc_ℝ,EfiCore.mc_ℤ,EfiCore.mc_e,EfiCore.mc_π,EfiCore.mc_∞,EfiCore.mc__25_,EfiCore.mc_γ,EfiCore.mc_NaN,EfiCore.mc_undefined,EfiCore.mc_IEEE754Infinity) where
{
 op_element_of_C :: McdRun.V {}->McdRun.V {} @ "EfiCore.op_element_of_C";
 op_element_of_Q :: McdRun.V {}->McdRun.V {} @ "EfiCore.op_element_of_Q";
 op_element_of_R :: McdRun.V {}->McdRun.V {} @ "EfiCore.op_element_of_R";
 op_element_of_Z :: McdRun.V {}->McdRun.V {} @ "EfiCore.op_element_of_Z";
 op_element_of :: McdRun.V {}->McdRun.V {}->McdRun.V {} @ "EfiCore.op_element_of";
 never :: a->b @ "EfiCore.never";
 mc_IsArray :: McdRun.V {a}->McdRun.V {} @ "EfiCore.mc_IsArray";
 mc_IsScalar :: McdRun.V {a}->McdRun.V {} @ "EfiCore.mc_IsScalar";
 mc_IsString :: McdRun.V {a}->McdRun.V {} @ "EfiCore.mc_IsString";
 mc_IsRange :: McdRun.V {a}->McdRun.V {} @ "EfiCore.mc_IsRange";
 mc_error :: McdRun.V {a}->b @ "EfiCore.mc_error";
 op_lt :: McdRun.V {a}->McdRun.V {a}->McdRun.V {} @ "EfiCore.op_lt";
 op_leq :: McdRun.V {a}->McdRun.V {a}->McdRun.V {} @ "EfiCore.op_leq";
 op_gt :: McdRun.V {a}->McdRun.V {a}->McdRun.V {} @ "EfiCore.op_gt";
 op_geq :: McdRun.V {a}->McdRun.V {a}->McdRun.V {} @ "EfiCore.op_geq";
 op_not :: McdRun.V {a}->McdRun.V {} @ "EfiCore.op_not";
 op_xor :: McdRun.V {a}->McdRun.V {b}->McdRun.V {} @ "EfiCore.op_xor";
 op_or :: McdRun.V {a}->McdRun.V {b}->McdRun.V {} @ "EfiCore.op_or";
 op_and :: McdRun.V {a}->McdRun.V {b}->McdRun.V {} @ "EfiCore.op_and";
 mc_IsNaN :: McdRun.V {a}->McdRun.V {} @ "EfiCore.mc_IsNaN";
 mc_log :: McdRun.V {}->McdRun.D {}->McdRun.V {} @ "EfiCore.mc_log";
 mc_round :: McdRun.V {}->McdRun.D {}->McdRun.V {} @ "EfiCore.mc_round";
 mc_strlen :: McdRun.V {a}->McdRun.V {} @ "EfiCore.mc_strlen";
 mc_concat :: McdRun.N (McdRun.V {a})->McdRun.V {b} @ "EfiCore.mc_concat";
 mc_search :: McdRun.O->McdRun.V {a}->McdRun.V {b}->McdRun.V {}->McdRun.V {} @ "EfiCore.mc_search";
 mc_signum :: McdRun.V {a}->McdRun.D {}->McdRun.V {} @ "EfiCore.mc_signum";
 mc_substr :: McdRun.O->McdRun.V {a}->McdRun.V {}->McdRun.V {}->McdRun.V {b} @ "EfiCore.mc_substr";
 mc_num2str :: McdRun.V {}->McdRun.V {a} @ "EfiCore.mc_num2str";
 op_conjugate :: McdRun.V {a}->McdRun.V {a} @ "[eficore_]Efi.Core::conjugate";
 op_factorial :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::fact";
 op_sqrt :: McdRun.V {a 2}->McdRun.V {a} @ "[eficore_]Efi.Core::sqrt";
 op_rootn :: McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::rootn";
 op_nthroot :: McdRun.V {}->McdRun.V {}->McdRun.V {} @ 64;
 op_add :: McdRun.V {a}->McdRun.V {a}->McdRun.V {a} @ 65;
 op_sub :: McdRun.V {a}->McdRun.V {a}->McdRun.V {a} @ 66;
 op_negate :: McdRun.V {a}->McdRun.V {a} @ 69;
 mc_angle :: McdRun.V {a}->McdRun.V {a}->McdRun.V {} @ "[eficore_]Efi.Core::angle";
 mc_arg :: McdRun.V {a}->McdRun.V {} @ "[eficore_]Efi.Core::arg";
 mc_asec :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::asec";
 mc_asech :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::asech";
 mc_ceil :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::ceil";
 mc_Ceil :: McdRun.V {a}->McdRun.V {a}->McdRun.V {a} @ "[eficore_]Efi.Core::Ceil";
 mc_ceilMc11 :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::ceilFuzzy";
 mc_CeilMc11 :: McdRun.V {a}->McdRun.V {a}->McdRun.V {a} @ "[eficore_]Efi.Core::CeilFuzzy";
 mc_csc :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::csc";
 mc_csch :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::csch";
 mc_csgn :: McdRun.V {a}->McdRun.V {} @ "[eficore_]Efi.Core::csign";
 mc_erf :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::erf";
 mc_erfc :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::erfc";
 mc_exp :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::exp";
 mc_acos :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::acos";
 mc_acosh :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::acosh";
 mc_acot :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::acot";
 mc_acoth :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::acoth";
 mc_acsc :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::acsc";
 mc_acsch :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::acsch";
 mc_asin :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::asin";
 mc_asinh :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::asinh";
 mc_atan :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::atan";
 mc_atan2 :: McdRun.V {a}->McdRun.V {a}->McdRun.V {} @ "[eficore_]Efi.Core::atan2";
 mc_atanh :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::atanh";
 mc_cnorm :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::cnorm";
 mc_cos :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::cos";
 mc_cosh :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::cosh";
 mc_cot :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::cot";
 mc_coth :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::coth";
 mc_sin :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::sin";
 mc_sinc :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::sinc";
 mc_sinh :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::sinh";
 mc_tan :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::tan";
 mc_Re :: McdRun.V {a}->McdRun.V {a} @ "[eficore_]Efi.Core::re";
 mc_Round :: McdRun.V {a}->McdRun.V {a}->McdRun.V {a} @ "[eficore_]Efi.Core::Round";
 mc_sec :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::sec";
 mc_sech :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::sech";
 mc_sign :: McdRun.V {a}->McdRun.V {} @ "[eficore_]Efi.Core::sign";
 mc_floor :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::floor";
 mc_Floor :: McdRun.V {a}->McdRun.V {a}->McdRun.V {a} @ "[eficore_]Efi.Core::Floor";
 mc_floorMc11 :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::floorFuzzy";
 mc_FloorMc11 :: McdRun.V {a}->McdRun.V {a}->McdRun.V {a} @ "[eficore_]Efi.Core::FloorFuzzy";
 mc_Im :: McdRun.V {a}->McdRun.V {a} @ "[eficore_]Efi.Core::im";
 mc_ln0 :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::log0";
 mc_ln :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::log";
 mc_mod :: McdRun.V {a}->McdRun.V {a}->McdRun.V {a} @ "[eficore_]Efi.Core::mod";
 mc_tanh :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::tanh";
 mc_trunc :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::trunc";
 mc_Trunc :: McdRun.V {a}->McdRun.V {a}->McdRun.V {a} @ "[eficore_]Efi.Core::Trunc";
 mc_truncMc11 :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::truncFuzzy";
 mc_TruncMc11 :: McdRun.V {a}->McdRun.V {a}->McdRun.V {a} @ "[eficore_]Efi.Core::TruncFuzzy";
 mc_sleep :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::sleep";
 mc_δ :: McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::delta";
 mc_Φ :: McdRun.V {a}->McdRun.V {} @ "[eficore_]Efi.Core::heaviside";
 mc_vec2str :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::vec2str";
 mc_str2vec :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::str2vec";
 mc_str2num :: McdRun.V {}->McdRun.V {} @ "[eficore_]Efi.Core::str2num";
 parse_number :: Mpl.String->Mpl.F8 {} @ "[eficore_]Efi.Core::parse_number";
 set_C :: Mpl.String @ "EfiCore.set_C";
 set_Q :: Mpl.String @ "EfiCore.set_Q";
 set_R :: Mpl.String @ "EfiCore.set_R";
 set_Z :: Mpl.String @ "EfiCore.set_Z";
 zero :: McdRun.Dyn @ "[mplrun]Mcd.NumVal::Zero";
 op_element_table :: Hashtable.Hashtable Mpl.String (McdRun.V {}->McdRun.V {}) @ "EfiCore.op_element_table";
 mc_ℂ :: Mpl.Value {a} @ "EfiCore.mc_ℂ";
 mc_ℚ :: Mpl.Value {a} @ "EfiCore.mc_ℚ";
 mc_ℝ :: Mpl.Value {a} @ "EfiCore.mc_ℝ";
 mc_ℤ :: Mpl.Value {a} @ "EfiCore.mc_ℤ";
 inline 1 mc_e;
 mc_e :: Mpl.Value {} @ "EfiCore.mc_e" = (rrv' 2.7182818284590451$ 0$);
 inline 1 mc_π;
 mc_π :: Mpl.Value {} @ "EfiCore.mc_π" = (rrv' 3.1415926535897931$ 0$);
 inline 1 mc_∞;
 mc_∞ :: Mpl.Value {} @ "EfiCore.mc_∞" = (rrv' 9.9999999999999999E+306$ 0$);
 inline 1 mc__25_;
 mc__25_ :: Mpl.Value {} @ "EfiCore.mc__25_" = (rrv' 0.01$ 0$);
 inline 1 mc_γ;
 mc_γ :: Mpl.Value {} @ "EfiCore.mc_γ" = (rrv' 0.57721566490153287$ 0$);
 mc_NaN :: McdRun.V {a} @ "EfiCore.mc_NaN";
 mc_undefined :: McdRun.V {a} @ "EfiCore.mc_undefined";
 mc_IEEE754Infinity :: Mpl.Value {} @ "EfiCore.mc_IEEE754Infinity";
 import McdRun;
 import Hashtable;
 import MplPrelude;
 import MplPrimitives;
 import Mpl;
}
-- implementation
field mc_IEEE754Infinity
field mc_NaN
field mc_undefined
field mc_γ
field mc__25_
field mc_∞
field mc_π
field mc_e
field mc_ℤ
field mc_ℝ
field mc_ℚ
field mc_ℂ
field set_Z
field set_R
field set_Q
field set_C
field as_string3
field op_element_of_C4
field op_element_of_Q5
field op_element_of_R6
field op_element_of_Z7
field op_element_table
field never8
field geq9
field leq10
field gt11
field lt12
-- The EfiCore value module: text helpers, predicates, and numeric set operators.
cctor-before-functions
static Complex(0.5772156649015329,0) : Mcd.NumVal = Mcd.NumVal.NumDv 0.5772156649015329 0.0
static Complex(0.01,0) : Mcd.NumVal = Mcd.NumVal.NumDv 0.01 0.0
static Complex(1E+307,0) : Mcd.NumVal = Mcd.NumVal.NumDv 1E+307 0.0
static Complex(3.141592653589793,0) : Mcd.NumVal = Mcd.NumVal.NumDv 3.141592653589793 0.0
static Complex(2.718281828459045,0) : Mcd.NumVal = Mcd.NumVal.NumDv 2.718281828459045 0.0
static Complex(10,0) : Mcd.NumVal = Mcd.NumVal.NumDv 10.0 0.0
static as_string3 = delegate McdRun.as_string
static op_element_of_C4 = delegate op_element_of_C
static op_element_of_Q5 = delegate op_element_of_Q
static op_element_of_R6 = delegate op_element_of_R
static op_element_of_Z7 = delegate op_element_of_Z
static never8 = delegate never
static geq9 = delegate McdRun.geq
static leq10 = delegate McdRun.leq
static gt11 = delegate McdRun.gt
static lt12 = delegate McdRun.lt
update = mc_IEEE754Infinity := Mcd.NumVal.RealDv Mcd.NumVal.Inf;
        mc_NaN := Mcd.NumVal.mcNaN;
        mc_undefined := mc_NaN;
        mc_γ := Complex(0.5772156649015329,0);
        mc__25_ := Complex(0.01,0);
        mc_∞ := Complex(1E+307,0);
        mc_π := Complex(3.141592653589793,0);
        mc_e := Complex(2.718281828459045,0);
        mc_ℤ := new StrVal("the integers");
        mc_ℝ := new StrVal("the real numbers");
        mc_ℚ := new StrVal("the rational numbers");
        mc_ℂ := new StrVal("the complex numbers");
        set_Z := "the integers";
        set_R := "the real numbers";
        set_Q := "the rational numbers";
        set_C := "the complex numbers";
        op_element_table := Hashtable.make_hash_map (new Cons(["the complex numbers",op_element_of_C4],new Cons(["the rational numbers",op_element_of_Q5],new Cons(["the real numbers",op_element_of_R6],new Cons(["the integers",op_element_of_Z7],null)))))
$g_651832c :: Mpl.I4->Mpl.Object->Mpl.I4;
mc_num2str value = new StrVal (System.Object.ToString(McdRun.as_number_a 1 value))
mc_substr origin text start length = let count = McdRun.as_i4_a 3 length in let offset = McdRun.as_string_index_a 2 origin start in let value : Mpl.Object = McdRun.as_string_a 1 text in if count <. 0 then tail AppException.Raise "must be non-negative" 3u else try new StrVal ((value as System.String).Substring(offset, System.Math.Min((((value as System.String).Length -. offset) as Mpl.I4), count))) catch Exception error -> tail AppException.Raise "index out of bounds" 2u
mc_search origin text fragment start = let offset = McdRun.as_string_index_a 3 origin start in let value : Mpl.Object = McdRun.as_string_a 2 fragment in let source : Mpl.Object = McdRun.as_string_a 1 text in try let found = System.String.IndexOf((source as System.String), (value as System.String), offset) in let result : Mpl.I4 = if RuntimeOptions.strings_indexed_from_origin then found +. origin else found in Mcd.NumVal.IntDv result catch Exception error -> tail AppException.Raise "index out of bounds" 3u
mc_concat values = try new StrVal (System.String.Concat (MplPrelude.vector(MplPrelude.map(as_string3, MplPrelude.vfrom(values))) as System.String[])) catch Exception error -> tail AppException.Raise "must be string" ($g_651832c(1, MplPrelude.vfrom(values)))
$g_651832c index values = case values of Cons pair -> if McdRun.is_string pair.Field1 then tail $g_651832c((index +. 1), pair.Field2) else index | null -> index
mc_strlen value = tail Mcd.NumVal.IntDv (System.String.get_Length(McdRun.as_string_a 1 value))
mc_round value digits = let effective = if digits != null then digits else Mcd.NumVal.Zero in tail Efi.Core.round value effective
mc_log value base = let effective = if base != null then base else Complex(10,0) in tail Efi.Core.logb value effective
mc_error value = tail AppException.Raise (System.String.Format("user_error\t{0}", McdRun.as_string_a(1, value)))
mc_IsRange value = tail Mcd.NumVal.McdBool (value is RngVal)
mc_IsString value = tail Mcd.NumVal.McdBool (Mcd.DimVal.get_IsString value)
mc_IsArray value = tail Mcd.NumVal.McdBool (value is MatVal)
mc_IsNaN value = case value of NumVal number -> tail Mcd.NumVal.ibv (Efi.Core.isnan(number.Real) +. Efi.Core.isnan(number.Imag)) | _ -> Mcd.NumVal.Zero
never value = tail AppException.Raise "invalid argument"
op_element_of_Z value = if McdRun.dimless value then tail Mcd.NumVal.ibv (McdRun.is_i4 value) else Mcd.NumVal.Zero
op_element_of_R value = if McdRun.dimless value then tail Mcd.NumVal.ibv (McdRun.is_f8 value) else Mcd.NumVal.Zero
op_element_of_Q value = tail AppException.Raise "symbolic operator only"
mc_IsScalar value = tail Mcd.NumVal.McdBool (value is NumVal)
op_element_of_C value = if McdRun.dimless value then tail mc_IsScalar value else Mcd.NumVal.Zero
op_element_of value set = let fn = if Mcd.DimVal.get_IsString set != null then case Hashtable.hlookup(op_element_table, McdRun.as_string set) of Just function -> function | null -> never8 else never8 in let callable = fn in tail callable.Call_1 value
mc_signum value scale = let effective = if scale != null then scale else Mcd.NumVal.One in tail Efi.Core.signum value effective
op_xor left right = tail Mcd.NumVal.McdBool (MplPrelude.xor(Mpl.Run.Primitive.with_bool(left), Mpl.Run.Primitive.with_bool(right)))
op_geq left right = tail McdRun.vectorize_2' geq9 left right
op_leq left right = tail McdRun.vectorize_2' leq10 left right
op_gt left right = tail McdRun.vectorize_2' gt11 left right
op_lt left right = tail McdRun.vectorize_2' lt12 left right
op_and left right = let result : Mpl.I4 = if Mpl.Run.Primitive.with_bool left then if Mpl.Run.Primitive.with_bool right then 1 else 0 else 0 in tail Mcd.NumVal.ibv result
op_or left right = let result : Mpl.I4 = if Mpl.Run.Primitive.with_bool left then 1 else if Mpl.Run.Primitive.with_bool right then 1 else 0 in tail Mcd.NumVal.ibv result
op_not value = tail Mcd.NumVal.McdBool (MplPrelude.not (Mpl.Run.Primitive.with_bool value))
