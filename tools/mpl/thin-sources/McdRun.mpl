-- Authored Mpl module source for the McdRun runtime wrappers.
module McdRun (Mpl.div_i4,Mpl.rem_i4,Mpl.cge_i4,Mpl.neg_f8,Mpl.Value(Mat),Mpl.Range(..),(Mpl.||),Mpl.IoVoid(..),Mpl.NumVal(..),Mpl.Void(Void),Mpl.Void(..),Mpl.MatVal(..),Mpl.Matrix(..),Mpl.cne_i4,Mpl.Io(Io),Mpl.Io(..),Mpl.IoVoid(IoVoid),Mpl.Value(Str),Mpl.Value(..),Mpl.Value(Num),Mpl.clt_i4,Mpl.cle_i4,Mpl.Range(Range),Mpl.ceq_i4,Mpl.cgt_i4,Mpl.C2(..),Mpl.I4(..),Mpl.F8(..),Mpl.String(..),Mpl.Object(..),Mpl.Vector(..),Mpl.VecBuilder(..),Mpl.Exception(..),Mpl.Macro(..),Mpl.Dup(..),Mpl.Int(I),Mpl.Int(..),Mpl.Char(C),Mpl.Char(..),Mpl.Real(R),Mpl.Real(..),Mpl.Bool(False),Mpl.Bool(..),Mpl.Bool(True),Mpl.List(Nil),Mpl.List(..),Mpl.List((:)),Mpl.NullOr(Really),Mpl.NullOr(..),Mpl.NullOr(Null),MplPrelude.array,MplPrelude.vector_i4,MplPrelude.update,MplPrelude.clr_vec,MplPrelude.Assign(..),MplPrelude.Assign((:=)),(MplPrelude..),MplPrelude.curry,MplPrelude.swap,MplPrelude.flip,MplPrelude.snd,(MplPrelude.+),(MplPrelude.-),McdRun.default_matrix',McdRun.as_range,McdRun.get_1_na,McdRun.upd_1',McdRun.upd_1,McdRun.getm_1,McdRun.symgetm_1,McdRun.vec',McdRun.mat',McdRun.get_1',McdRun.get_2_na,McdRun.get_2_na',McdRun.get_2',McdRun.getm_2,McdRun.symgetm_2,McdRun.set_1',McdRun.setm_1,McdRun.getm_col,McdRun.getrow',McdRun.getcol',McdRun.getsym_m_col,McdRun.setm_2,McdRun.upd_2',McdRun.upd_2,McdRun.set_2',McdRun.coerce_string,McdRun.coerce_number,McdRun.getsym_m_row,McdRun.getm_row,McdRun.coerce_matrix,McdRun.coerce_string',McdRun.coerce_number',McdRun.coerce_matrix',McdRun.vectorize_5,McdRun.vectorize_6,McdRun.vectorize_4,McdRun.vectorize_7,McdRun.vectorize_8,McdRun.vectorize_9,McdRun.push',McdRun.push_raw',McdRun.push_raw'',McdRun.push_raw_index',McdRun.fill_vector',McdRun.reshape',McdRun.replicateM',McdRun.fix',McdRun.reserve',McdRun.realloc2,McdRun.realloc3,McdRun.inspect,McdRun.range2,McdRun.mkRange3,McdRun.mkRange2,McdRun.Unit(..),McdRun.Units(..),McdRun.UnitSystem(..),McdRun.UnitSystemGroup(..),McdRun.UnitSystemCode(..),McdRun.GUID(..),McdRun.Signature(..),McdRun.multiply_by_float,McdRun.reset_unit_system_details_old,McdRun.reset_unit_system_details,McdRun.divide_by_float,McdRun.ri_next,McdRun.val_first,McdRun.val_next,McdRun.val_more,McdRun.forRangeVar',McdRun.forRangeVar,McdRun.forRange2',McdRun.forRange3,McdRun.forValue,McdRun.forValues,McdRun.ri_first,McdRun.menufunc,McdRun.userfunc,McdRun.make_vfunction,McdRun.make_function,McdRun.stdfunc,McdRun.varfunc,McdRun.dyn_optfunc,McdRun.op_apply0,McdRun.declare_inverse,McdRun.op_inverse_function,McdRun.op_declare_inverse,McdRun.srrv',McdRun.srrv,McdRun.srv',McdRun.srv,McdRun.strfmt,McdRun.arg_error,McdRun.real',McdRun.imag',McdRun.Arg(..),McdRun.Handle(..),McdRun.Msg(..),McdRun.strcmp,McdRun.strlen,McdRun.rows',McdRun.cols',McdRun.null_or_number,McdRun.null_or_string,McdRun.null_or_matrix,McdRun.null_or_range,McdRun.null_or_function,McdRun.null_or_funval,McdRun.as_object,McdRun.as_function,McdRun.as_i4,McdRun.as_matrix_value,McdRun.as_tuple,(MplPrelude.==),MplPrelude.MplVec(MplVec),MplPrelude.as_type_of,MplPrelude.maybe,MplPrelude.either,(MplPrelude.*),(MplPrelude.!=),MplPrelude.vector_f8,MplPrelude.vfrom,MplPrelude.replicateV,MplPrelude.Either(..),(MplPrelude.-.),MplPrelude.MplVec(..),MplPrelude.uncurry,MplPrelude.xor,(MplPrelude.%),MplPrelude.loop_1,MplPrelude.until,MplPrelude.not,MplPrelude.Maybe(..),MplPrelude.Maybe(Nothing),MplPrelude.Maybe(Just),MplPrelude.Either(Left),MplPrelude.Either(Right),MplPrelude.abs,MplPrelude.max,MplPrelude.odd,(MplPrelude./),(MplPrelude.+.),(MplPrelude.*.),MplPrelude.gcd,MplPrelude.lcm,(MplPrelude.==.),MplPrelude.min,MplPrelude.even,(MplPrelude./.),(MplPrelude.<=.),(MplPrelude.>.),MplPrelude.concat_map,(MplPrelude.>=.),(MplPrelude.<),(MplPrelude.!=.),(MplPrelude.>=),(MplPrelude.<=),(MplPrelude.<.),MplPrelude.log10,MplPrelude.pow,MplPrelude.sin,MplPrelude.max',MplPrelude.neg,(MplPrelude.>),MplPrelude.min',MplPrelude.neg',MplPrelude.round,MplPrelude.sign,MplPrelude.sqrt,MplPrelude.sinh,MplPrelude.head,MplPrelude.tail,MplPrelude.last,MplPrelude.init,MplPrelude.null,MplPrelude.tan,MplPrelude.tanh,MplPrelude.cos,MplPrelude.exp,MplPrelude.floor,(MplPrelude.++),MplPrelude.map,MplPrelude.log,MplPrelude.logb,MplPrelude.zip_with3,MplPrelude.valloc,MplPrelude.st,MplPrelude.UniTup8(..),MplPrelude.not_elem,MplPrelude.lookup,MplPrelude.set,MplPrelude.vector,MplPrelude.vlength,MplPrelude.maximum,MplPrelude.minimum,MplPrelude.all,MplPrelude.ld,MplPrelude.elem,MplPrelude.zip_with,MplPrelude.tup2vec_0,MplPrelude.tup2vec_1,MplPrelude.product,MplPrelude.UniTup7(..),MplPrelude.reverse,MplPrelude.zip,MplPrelude.UniTup16(..),MplPrelude.or,MplPrelude.sum,MplPrelude.UniTup9(..),MplPrelude.and,MplPrelude.UniTup4(..),MplPrelude.UniTup5(..),MplPrelude.unzip3,MplPrelude.UniTup6(..),MplPrelude.filter,MplPrelude.foldr,MplPrelude.foldr1,MplPrelude.scanr,MplPrelude.foldl,MplPrelude.foldl1,MplPrelude.scanl,MplPrelude.split_at,MplPrelude.length,MplPrelude.foldl0,MplPrelude.concat,MplPrelude.scanl1,MplPrelude.take_while,MplPrelude.drop_while,(MplPrelude.!!),MplPrelude.scanr1,MplPrelude.replicate,MplPrelude.drop,MplPrelude.span,MplPrelude.break,MplPrelude.take,MplPrelude.any,MplPrelude.assign,Mpl.add_f8,Mpl.dup,Mpl.clt_f8,Mpl.mul_i4,Mpl.cne_f8,Mpl.stelem_i4_void,Mpl.sub_f8,Mpl.sub_i4,(Mpl.&&),Mpl.throw,Mpl.cgt_f8,Mpl.cle_f8,Mpl.cge_f8,Mpl.conv_i4,Mpl.return,Mpl.neg_i4,Mpl.add_i4,Mpl.conv_f8,Mpl.identity,Mpl.newvec_i4,Mpl.newvec_f8,Mpl.newvec,Mpl.ldelem_i4,Mpl.stelem_i4,Mpl.mul_f8,Mpl.ceq_f8,Mpl.unsafe_identity,Mpl.compute,Mpl.div_f8,Mpl.conv_void,Mpl.typeof,Mpl.shr_u4,Mpl.ldelem_f8,Mpl.iv',Mpl.shr_i4,Mpl.stelem_void,Mpl.vb_bld,Mpl.mb_pshF,Mpl.mb_psh0,Mpl.xor_i4,Mpl.vb_list,Mpl.vb_vec,Mpl.set1_re,Mpl.stelem_f8_void,Mpl.dfoldr,Mpl.stelem_f8,Mpl.ldelem,Mpl.shl_i4,Mpl.vb_psh4,Mpl.vb_psh1,Mpl.mb_pshI,Mpl.rv',Mpl.rrv',Mpl.stelem,Mpl.veclen,Mpl.build,Mpl.as_bool,Mpl.mb_psh,Mpl.error,MplPrimitives.really,(MplPrimitives.=>),(MplPrimitives.??),(MplPrimitives.|>),MplPrimitives.is_zero_i4,MplPrimitives.not_null,MplPrimitives.is_null,MplPrimitives.assert,MplPrimitives.ib,MplPrimitives.is_zero_f8,MplPrimitives.not_i4,McdRun.V(..),McdRun.M(..),McdRun.Dyn(..),McdRun.Dim(..),McdRun.RngVal(..),McdRun.StrVal(..),McdRun.FunVal(..),McdRun.Iterator(..),McdRun.VIterator(..),McdRun.Rng(..),McdRun.C(..),McdRun.O(..),McdRun.P(..),McdRun.T(..),McdRun.U(..),McdRun.W(..),McdRun.D(..),McdRun.N(..),McdRun.I(..),McdRun.pi',McdRun.e',McdRun.gamma',McdRun.op_matrix,(McdRun.<|),(McdRun.<|>),McdRun.Vectorization(AllowVectorization),McdRun.Vectorization(IgnoreVectorization),McdRun.Vectorization(..),McdRun.License(Premium),McdRun.License(Free),McdRun.License(..),McdRun.Arguments(StdArgs),McdRun.DocumentationInfo(ProbDensityFns),McdRun.DocumentationInfo(ProbDistribFns),McdRun.DocumentationInfo(RandomNumbersFns),McdRun.DocumentationInfo(SignalProcessingFns),McdRun.DocumentationInfo(SolvingFns),McdRun.DocumentationInfo(SortingFns),McdRun.DocumentationInfo(SpecialFns),McdRun.DocumentationInfo(StatisticsFns),McdRun.DocumentationInfo(StringFns),McdRun.DocumentationInfo(SymbolicsFns),McdRun.DocumentationInfo(TrigFns),McdRun.DocumentationInfo(TruncationFns),McdRun.DocumentationInfo(VectorFns),McdRun.DocumentationInfo(WaveletsFns),McdRun.DocumentationInfo(..),McdRun.DynFunction(..),McdRun.Arguments(OptArgs),McdRun.Arguments(VarArgs),McdRun.Arguments(..),McdRun.DocumentationInfo(Undocumented),McdRun.DocumentationInfo(Deprecated),McdRun.DocumentationInfo(DevOnly),McdRun.DocumentationInfo(Plotting),McdRun.DocumentationInfo(BesselFns),McdRun.DocumentationInfo(ComplexNumbersFns),McdRun.DocumentationInfo(CurveFittingFns),McdRun.DocumentationInfo(DataAnalysisFns),McdRun.DocumentationInfo(DOEFns),McdRun.DocumentationInfo(DiffEqFns),McdRun.DocumentationInfo(ExpTypeFns),McdRun.DocumentationInfo(FileFns),McdRun.DocumentationInfo(FinanceFns),McdRun.DocumentationInfo(FnAnalysis),McdRun.DocumentationInfo(FourierTransformFns),McdRun.DocumentationInfo(GraphingFns),McdRun.DocumentationInfo(HyperbolicFns),McdRun.DocumentationInfo(ImageFns),McdRun.DocumentationInfo(InterpolationFns),McdRun.DocumentationInfo(LogFns),McdRun.DocumentationInfo(NumberTheoryFns),McdRun.DocumentationInfo(PiecewiseFns),McdRun.ignore_vectorization,McdRun.dyn_stdfunc,McdRun.dyn_varfunc,McdRun.op_apply3,McdRun.op_apply4,McdRun.op_vectorize,McdRun.op_vectorize_1,McdRun.dyn_tuplefunc,McdRun.op_mpl_apply,McdRun.op_papply,McdRun.op_apply,McdRun.op_apply1,McdRun.op_apply2,McdRun.op_vectorize_2,McdRun.op_vectorize_3,McdRun.inverse_function,McdRun.drrv',McdRun.d_zero_dim,McdRun.Dv(Dv),McdRun.Dv(..),McdRun.as_val,McdRun.as_dv,McdRun.as_dyn,McdRun.dsig,McdRun.dstr,McdRun.value_as_dyn,McdRun.dimof,McdRun.null_or_dimof,McdRun.dcast,McdRun.range_steps,McdRun.range_final,McdRun.bv,McdRun.ibv,McdRun.le_i4',McdRun.ge_i4',McdRun.dv,McdRun.fv,McdRun.derase,McdRun.derase_f8,McdRun.dpol,McdRun.sv,McdRun.mm,McdRun.eq_i4,McdRun.lt_i4',McdRun.gt_i4',MplPrelude.tup2vec_30,MplPrelude.UniTup30(..),MplPrelude.UniTup19(..),MplPrelude.tup2vec_28,MplPrelude.UniTup27(..),MplPrelude.tup2vec_29,MplPrelude.tup2vec_19,MplPrelude.tup2vec_20,MplPrelude.tup2vec_27,MplPrelude.UniTup23(..),MplPrelude.UniTup29(..),MplPrelude.tup2vec_18,MplPrelude.tup2vec_10,MplPrelude.tup2vec_2,MplPrelude.ri,MplPrelude.tup2vec_15,MplPrelude.tup2vec_3,MplPrelude.atan,MplPrelude.tup2vec_4,MplPrelude.tup2vec_5,MplPrelude.tup2vec_9,MplPrelude.tup2vec_16,MplPrelude.tup2vec_6,MplPrelude.tup2vec_8,MplPrelude.tup2vec_17,MplPrelude.acos,MplPrelude.asin,MplPrelude.tup2vec_7,MplPrelude.zip3,MplPrelude.UniTup15(..),MplPrelude.UniTup20(..),MplPrelude.UniTup18(..),MplPrelude.UniTup10(..),MplPrelude.UniTup21(..),MplPrelude.UniTup26(..),MplPrelude.UniTup14(..),MplPrelude.UniTup13(..),MplPrelude.unzip,MplPrelude.UniTup2(..),MplPrelude.UniTup3(..),MplPrelude.UniTup17(..),MplPrelude.UniTup11(..),MplPrelude.UniTup25(..),MplPrelude.UniTup12(..),MplPrelude.UniTup24(..),MplPrelude.UniTup22(..),MplPrelude.UniTup28(..),MplPrelude.tup2vec_21,MplPrelude.tlength,MplPrelude.seq,MplPrelude.atan2,MplPrelude.id,MplPrelude.const,MplPrelude.ir,MplPrelude.tup2vec_11,MplPrelude.tup2vec_12,MplPrelude.seq_void,MplPrelude.tup2vec_14,MplPrelude.tup2vec_22,MplPrelude.tup2vec_23,MplPrelude.fst,MplPrelude.abs',MplPrelude.tup2vec_24,MplPrelude.tup2vec_26,MplPrelude.tup2vec_13,MplPrelude.tup2vec_25,McdRun.as_matrix_m,McdRun.as_matrix_ma,McdRun.is_matrix,McdRun.as_string,McdRun.as_string_a,McdRun.as_string_m,McdRun.as_string_ma,McdRun.is_string,McdRun.is_real,McdRun.as_real,McdRun.as_real_a,McdRun.as_real_m,McdRun.as_real_ma,McdRun.is_f8,McdRun.as_f8,McdRun.as_f8_a,McdRun.as_f8_m,McdRun.as_f8_ma,McdRun.is_i4,McdRun.as_i4_a,McdRun.as_i4_m,McdRun.as_i4_ma,McdRun.is_int,McdRun.as_int,McdRun.as_int_a,McdRun.as_int_m,McdRun.as_int_ma,McdRun.is_vector,McdRun.as_vector,McdRun.as_vector_a,McdRun.as_vector_m,McdRun.as_vector_ma,McdRun.is_real_vector,McdRun.as_real_vector,McdRun.as_real_vector_a,McdRun.as_real_vector_m,McdRun.as_real_vector_ma,McdRun.as_range_a,McdRun.as_range_m,McdRun.as_range_ma,McdRun.is_range,McdRun.as_string_index_a,McdRun.rvec,McdRun.rmat,McdRun.siv',McdRun.dnum,McdRun.dstrip,McdRun.duniform',McdRun.duniform,McdRun.is_dim_of,McdRun.dimless,McdRun.iv,McdRun.rv,McdRun.rrv,McdRun.bi,McdRun.lt_i4,McdRun.gt_i4,McdRun.leq_i4,McdRun.geq_i4,McdRun.eq_b,McdRun.lt_b,McdRun.gt_b,McdRun.eq,McdRun.op_eq,McdRun.lt,McdRun.gt,McdRun.neq_i4,McdRun.neq_b,McdRun.neq,McdRun.op_neq,McdRun.leq_b,McdRun.leq,McdRun.geq_b,McdRun.geq,McdRun.real,McdRun.imag,McdRun.rows,McdRun.cols,McdRun.cast,McdRun.as_number,McdRun.as_number_a,McdRun.as_number_m,McdRun.as_number_ma,McdRun.is_number,McdRun.as_function_a,McdRun.to_matrix,McdRun.as_matrix,McdRun.as_matrix_a,McdRun.get_1,McdRun.sym_get_1,McdRun.set_1,McdRun.get_2,McdRun.sym_get_2,McdRun.set_2,McdRun.getcol,McdRun.getrow,McdRun.not_matrix,McdRun.is_integral,McdRun.vectorize_1,McdRun.vectorize_2,McdRun.vectorize_2',McdRun.vectorize_3,McdRun.reserve,McdRun.push,McdRun.replicateM,McdRun.init_vector',McdRun.init_vector,McdRun.init_array',McdRun.init_array,McdRun.op_vector_arg,McdRun.preallocate2,McdRun.preallocate3,McdRun.unit,McdRun.unit_system,McdRun.unit_system_group,McdRun.set_unit_system_details_old,McdRun.set_unit_system_details,McdRun.multiply_by_unit,McdRun.times_unit,McdRun.apply_affine_unit,McdRun.forRange2,McdRun.check_non_negative,McdRun.check_non_negative_v,McdRun.check_real,McdRun.check_real_v) where
{
 default_matrix' :: Mpl.MatVal a @ "McdRun.default_matrix'";
 as_range :: Mpl.Value a->McdRun.RngVal @ "instance[mplrun]Mcd.DimVal::asRange()";
 get_1_na :: Mpl.MatVal a->Mpl.NumVal {}->Mpl.I4->a @ "instance [mplrun]Mcd.MatVal::get_1_na([mplrun]Mcd.NumVal,System.Int32)";
 upd_1' :: Mpl.MatVal a->Mpl.I4->a->Mpl.MatVal a @ "instance [mplrun]Mcd.MatVal::mcd_upd_1(System.Int32,System.Object)";
 upd_1 :: Mpl.Matrix a->Mpl.I4->a->Mpl.Matrix a @ "instance [mplrun]Mcd.MatVal::mcd_upd_1(System.Int32,System.Object)";
 getm_1 :: Mpl.Matrix a->Mpl.I4->a @ "virtual[mplrun]Mcd.DimVal::matrix_get_1(System.Int32)";
 symgetm_1 :: Mpl.Matrix a->Mpl.I4->a @ "virtual[mplrun]Mcd.DimVal::sym_matrix_get_1(System.Int32)";
 vec' :: Mpl.I4->Mpl.MatVal a @ "[mplrun]Mcd.MatVal::.ctor(System.Int32)";
 mat' :: Mpl.I4->Mpl.I4->Mpl.MatVal a @ "[mplrun]Mcd.MatVal::.ctor(System.Int32,System.Int32)";
 get_1' :: Mpl.MatVal a->Mpl.I4->a @ "instance[mplrun]Mcd.MatVal::mcd_get_1(System.UInt32)";
 get_2_na :: Mpl.MatVal a->Mpl.NumVal {}->Mpl.I4->Mpl.I4->a @ "instance[mplrun]Mcd.MatVal::get_2_na([mplrun]Mcd.NumVal,System.Int32,System.Int32)";
 get_2_na' :: a->Mpl.NumVal {}->Mpl.I4->Mpl.I4->c @ "instance [mplrun]Mcd.MatVal::get_2_na([mplrun]Mcd.NumVal,System.Int32,System.Int32)";
 get_2' :: Mpl.MatVal a->Mpl.I4->Mpl.I4->a @ "instance [mplrun]Mcd.MatVal::mcd_get_2(System.UInt32,System.UInt32)";
 getm_2 :: Mpl.Matrix a->Mpl.I4->Mpl.I4->a @ "virtual[mplrun]Mcd.DimVal::matrix_get_2(System.Int32,System.Int32)";
 symgetm_2 :: Mpl.Matrix a->Mpl.I4->Mpl.I4->a @ "virtual[mplrun]Mcd.DimVal::sym_matrix_get_2(System.Int32,System.Int32)";
 set_1' :: Mpl.MatVal a->Mpl.I4->a->Mpl.MatVal a @ "instance [mplrun]Mcd.MatVal::mcd_set_1(System.Int32,System.Object)";
 setm_1 :: Mpl.Matrix a->Mpl.I4->a->Mpl.Matrix a @ "[mplrun]Mcd.MatVal::mcd_setm_1(System.Object,System.Int32,System.Object)";
 getm_col :: Mpl.Matrix a->Mpl.I4->Mpl.Matrix a @ "[mplrun]Mcd.MatVal::mcd_column(System.Object,System.Int32)";
 getrow' :: Mpl.MatVal a->Mpl.I4->Mpl.MatVal a @ "instance[mplrun]Mcd.MatVal::Row(System.Int32)";
 getcol' :: Mpl.MatVal a->Mpl.I4->Mpl.MatVal a @ "instance[mplrun]Mcd.MatVal::Column(System.Int32)";
 getsym_m_col :: Mpl.Matrix a->Mpl.I4->Mpl.Matrix a @ "[mplrun]Mcd.MatVal::mcd_sym_column(System.Object,System.Int32)";
 setm_2 :: Mpl.Matrix a->Mpl.I4->Mpl.I4->a->Mpl.Matrix a @ "[mplrun]Mcd.MatVal::mcd_setm_2(System.Object,System.Int32,System.Int32,System.Object)";
 upd_2' :: Mpl.MatVal a->Mpl.I4->Mpl.I4->a->Mpl.MatVal a @ "instance [mplrun]Mcd.MatVal::mcd_upd_2(System.Int32,System.Int32,System.Object)";
 upd_2 :: Mpl.Matrix a->Mpl.I4->Mpl.I4->a->Mpl.Matrix a @ "instance [mplrun]Mcd.MatVal::mcd_upd_2(System.Int32,System.Int32,System.Object)";
 set_2' :: Mpl.MatVal a->Mpl.I4->Mpl.I4->a->Mpl.MatVal a @ "instance[mplrun]Mcd.MatVal::mcd_set_2(System.Int32,System.Int32,System.Object)";
 coerce_string :: Mpl.Value {d}->Mpl.String @ 46;
 coerce_number :: Mpl.Value {d}->Mpl.NumVal {d} @ 46;
 getsym_m_row :: Mpl.Matrix a->Mpl.I4->Mpl.Matrix a @ "[mplrun]Mcd.MatVal::mcd_sym_row(System.Object,System.Int32)";
 getm_row :: Mpl.Matrix a->Mpl.I4->Mpl.Matrix a @ "[mplrun]Mcd.MatVal::mcd_row(System.Object,System.Int32)";
 coerce_matrix :: Mpl.Matrix a->Mpl.MatVal {a} @ 46;
 coerce_string' :: a->Mpl.String @ 46;
 coerce_number' :: a->Mpl.NumVal {d} @ 46;
 coerce_matrix' :: a->Mpl.MatVal {d} @ 46;
 vectorize_5 :: (a->b->c->d->e->f)->(a,b,c,d,e)->f @ "[mplrun]Mcd.MatVal::vectorize";
 vectorize_6 :: (a->b->c->d->e->f->g)->(a,b,c,d,e,f)->g @ "[mplrun]Mcd.MatVal::vectorize";
 vectorize_4 :: (a->b->c->d->e)->(a,b,c,d)->e @ "[mplrun]Mcd.MatVal::vectorize";
 vectorize_7 :: (a->b->c->d->e->f->g->h)->(a,b,c,d,e,f,g)->h @ "[mplrun]Mcd.MatVal::vectorize";
 vectorize_8 :: (a->b->c->d->e->f->g->h->i)->(a,b,c,d,e,f,g,h)->i @ "[mplrun]Mcd.MatVal::vectorize";
 vectorize_9 :: (a->b->c->d->e->f->g->h->i->j)->(a,b,c,d,e,f,g,h,i)->j @ "[mplrun]Mcd.MatVal::vectorize";
 push' :: Mpl.MatVal a->a->Mpl.MatVal a @ "instance[mplrun]Mcd.MatVal::Push(System.Object)";
 push_raw' :: Mpl.MatVal a->a->Mpl.MatVal a @ "instance[mplrun]Mcd.MatVal::PushRaw(System.Object)";
 push_raw'' :: Mpl.MatVal a->b->Mpl.MatVal a @ "instance[mplrun]Mcd.MatVal::PushRaw(System.Object)";
 push_raw_index' :: Mpl.MatVal a->Mpl.Value {}->Mpl.I4 @ "instance[mplrun]Mcd.MatVal::PushRawIndex(System.Object)";
 fill_vector' :: Mpl.MatVal a->b->Mpl.I4->Mpl.I4->Mpl.I4->Mpl.MatVal a @ "instance[mplrun]Mcd.MatVal::Fill(System.Object,System.Int32,System.Int32,System.Int32)";
 reshape' :: Mpl.MatVal a->Mpl.I4->Mpl.I4->Mpl.MatVal a @ "instance[mplrun]Mcd.MatVal::Reshape(System.Int32,System.Int32)";
 replicateM' :: a->Mpl.I4->Mpl.MatVal a @ "[mplrun]Mcd.MatVal::Replicate(System.Object,System.Int32)";
 fix' :: Mpl.MatVal a->Mpl.MatVal a @ "instance[mplrun]Mcd.MatVal::Fix()";
 reserve' :: Mpl.I4->Mpl.MatVal a @ "[mplrun]Mcd.MatVal::reserve(System.Int32)";
 realloc2 :: Mpl.Matrix a->Mpl.I4->Mpl.MatVal a @ "[mplrun]Mcd.MatVal::ReAlloc(System.Object,System.Int32)";
 realloc3 :: Mpl.Matrix a->Mpl.I4->Mpl.I4->Mpl.MatVal a @ "[mplrun]Mcd.MatVal::ReAlloc(System.Object,System.Int32,System.Int32)";
 inspect :: a->a @ "[mplrun]Mpl.Run.Primitive::identity";
 range2 :: Mpl.F8 {}->Mpl.F8 {}->McdRun.RngVal @ "[mplrun]Mcd.RngVal::Range(System.Double,System.Double)";
 mkRange3 :: Mpl.Value {d}->Mpl.Value {d}->Mpl.Value {d}->McdRun.Dyn @ "[mplrun]Mcd.RngVal::mkRange3([mplrun]Mcd.DimVal,[mplrun]Mcd.DimVal,[mplrun]Mcd.DimVal)";
 mkRange2 :: Mpl.Value {}->Mpl.Value {}->McdRun.Dyn @ "[mplrun]Mcd.RngVal::mkRange2([mplrun]Mcd.DimVal,[mplrun]Mcd.DimVal)";
 data Unit;
 data Units;
 data UnitSystem;
 data UnitSystemGroup;
 type UnitSystemCode = Mpl.Int;
 type GUID = Mpl.String;
 type Signature = Mpl.String;
 multiply_by_float :: Mpl.Value {d}->Mpl.F8 {e}->Mpl.Value {d e} @ "[mplrun]Mcd.Utilities::Multiply(System.Object,System.Double)";
 reset_unit_system_details_old :: McdRun.UnitSystem->McdRun.UnitSystem @ "instance[mplrun]Mcd.UnitSystem::Reset()";
 reset_unit_system_details :: McdRun.UnitSystemGroup->Mpl.I4->McdRun.UnitSystem @ "instance[mplrun]Mcd.UnitSystemGroup::Reset(System.Int32)";
 divide_by_float :: Mpl.Value {d}->Mpl.F8 {e}->Mpl.Value {d e-1} @ "[mplrun]Mcd.Utilities::Divide(System.Object,System.Double)";
 ri_next :: Mpl.NullOr (McdRun.Iterator a)->Mpl.NullOr (McdRun.Iterator a) @ "instance [mplrun]Mcd.RangeIterator::ri_next()";
 val_first :: Mpl.NullOr (McdRun.Iterator a)->a @ "virtual [mplrun]Mcd.Iterator::first()";
 val_next :: Mpl.NullOr (McdRun.Iterator a)->Mpl.NullOr (McdRun.Iterator a) @ "virtual [mplrun]Mcd.Iterator::next()";
 val_more :: Mpl.NullOr (McdRun.Iterator a)->Mpl.Bool @ "virtual [mplrun]Mcd.Iterator::next()";
 forRangeVar' :: Mpl.F8 {d}->Mpl.F8 {d}->Mpl.I4->Mpl.NullOr (McdRun.VIterator {d}) @ "[mplrun]Mcd.Iterator::forRange(System.Double,System.Double,System.Int32)";
 forRangeVar :: McdRun.Rng d->Mpl.NullOr (McdRun.VIterator {d}) @ "[mplrun]Mcd.Iterator::forRange([mplrun]Mcd.RngVal)";
 forRange2' :: Mpl.F8 {}->Mpl.F8 {}->Mpl.NullOr (McdRun.VIterator {}) @ "[mplrun]Mcd.Iterator::forRange(System.Double,System.Double)";
 forRange3 :: Mpl.Value {d}->Mpl.Value {d}->Mpl.Value {d}->Mpl.NullOr (McdRun.VIterator {d}) @ "[mplrun]Mcd.Iterator::forRange([mplrun]Mcd.DimVal,[mplrun]Mcd.DimVal,[mplrun]Mcd.DimVal)";
 forValue :: Mpl.Matrix a->Mpl.NullOr (McdRun.Iterator a) @ "[mplrun]Mcd.Iterator::forValue(System.Object)";
 forValues :: Mpl.Vector (Mpl.NullOr (McdRun.Iterator a))->Mpl.NullOr (McdRun.Iterator a) @ "[mplrun]Mcd.Iterator::forValues([mplrun]Mcd.Iterator[])";
 ri_first :: Mpl.NullOr (McdRun.Iterator a)->a @ "instance [mplrun]Mcd.RangeIterator::ri_first()";
 menufunc :: [McdRun.DocumentationInfo]->McdRun.License->McdRun.Vectorization->McdRun.Arguments->(a->b)->McdRun.Dyn @ "McdRun.menufunc";
 userfunc :: McdRun.License->McdRun.Vectorization->McdRun.Arguments->(a->b)->McdRun.Dyn @ "McdRun.userfunc";
 make_vfunction :: McdRun.Vectorization->McdRun.Arguments->(a->b)->McdRun.Dyn @ "McdRun.make_vfunction";
 make_function :: McdRun.Arguments->(a->b)->Mpl.Value {} @ "McdRun.make_function";
 stdfunc :: Mpl.I4->a->Mpl.Value {} @ "McdRun.stdfunc";
 varfunc :: Mpl.I4->(a->b)->Mpl.Value {} @ "McdRun.varfunc";
 dyn_optfunc :: a->Mpl.Int->b->c @ "McdRun.dyn_optfunc";
 op_apply0 :: function->McdRun.Dyn @ "McdRun.op_apply0";
 declare_inverse :: (a->b)->(b->a)->(a->b,b->a) @ "McdRun.declare_inverse";
 op_inverse_function :: a->Mpl.Value {} @ "McdRun.op_inverse_function";
 op_declare_inverse :: McdRun.FunVal->McdRun.FunVal->(McdRun.FunVal,Mpl.Value {}) @ "McdRun.op_declare_inverse";
 srrv' :: Mpl.F8 {a}->Mpl.F8 {a}->Mpl.Value {a} @ "McdRun.srrv'";
 srrv :: Mpl.Real a->Mpl.Real a->Mpl.Value {a} @ "McdRun.srrv";
 srv' :: Mpl.F8 {a}->Mpl.Value {a} @ "McdRun.srv'";
 srv :: Mpl.Real a->Mpl.Value {a} @ "McdRun.srv";
 strfmt :: Mpl.String->a->Mpl.String @ "[mscorlib]System.String::Format(System.String,System.Object)";
 arg_error :: McdRun.Msg->McdRun.Arg->a @ "[mplrun]Mpl.Run.AppException::Raise(System.String,System.UInt32)";
 real' :: Mpl.NumVal {d}->Mpl.F8 {d} @ "instance[mplrun]Mcd.NumVal::get_Real()";
 imag' :: Mpl.NumVal {d}->Mpl.F8 {d} @ "instance[mplrun]Mcd.NumVal::get_Imag()";
 type Arg = Mpl.I4;
 type Handle = Mpl.I4;
 type Msg = Mpl.String;
 strcmp :: Mpl.String->Mpl.String->Mpl.I4 @ "[mscorlib]System.String::CompareOrdinal(System.String,System.String)";
 strlen :: Mpl.String->Mpl.I4 @ "instance [mscorlib]System.String::get_Length()";
 rows' :: Mpl.MatVal a->Mpl.I4 @ "instance[mplrun]Mcd.MatVal::get_Rows()";
 cols' :: Mpl.MatVal a->Mpl.I4 @ "instance[mplrun]Mcd.MatVal::get_Cols()";
 null_or_number :: Mpl.Value {d}->Mpl.NullOr (Mpl.NumVal {d}) @ 49;
 null_or_string :: Mpl.Value {d}->Mpl.NullOr Mpl.String @ "virtual[mplrun]Mcd.DimVal::get_IsString()";
 null_or_matrix :: Mpl.Matrix a->Mpl.NullOr (Mpl.MatVal a) @ 48;
 null_or_range :: Mpl.Matrix a->Mpl.NullOr McdRun.RngVal @ 71;
 null_or_function :: value->Mpl.NullOr (d->r) @ 56;
 null_or_funval :: value->Mpl.NullOr McdRun.FunVal @ 56;
 as_object :: value->Mpl.Object @ 46;
 as_function :: value->b->c @ "instance[mplrun]Mcd.DimVal::asFunction()";
 as_i4 :: Mpl.Value {}->Mpl.I4 @ 72;
 as_matrix_value :: Mpl.MatVal a->Mpl.Matrix a @ 46;
 as_tuple :: Mpl.Matrix a->Mpl.I4->Mpl.I4->McdRun.Handle->tuple @ "virtual[mplrun]Mcd.DimVal::asTuple(System.UInt32,System.UInt32,System.UInt32)";
 type V d = Mpl.Value {d};
 type M a = Mpl.Matrix a;
 type Dyn = Mpl.Value {};
 data Dim;
 data RngVal;
 data StrVal;
 type FunVal = McdRun.Dyn;
 data Iterator a;
 type VIterator d = McdRun.Iterator (McdRun.V {d});
 type Rng d = McdRun.Dyn;
 type C = Mpl.String;
 type O = Mpl.I4;
 type P = Mpl.I4;
 type T = Mpl.F8 {};
 type U = Mpl.F8 {};
 type W = Mpl.I4;
 type D d = Mpl.NullOr (Mpl.Value {d});
 type N a = Mpl.Vector a;
 type I a = a;
 inline 1 pi';
 pi' :: Mpl.F8 {} @ "McdRun.pi'" = 3.1415926535897931$;
 inline 1 e';
 e' :: Mpl.F8 {} @ "McdRun.e'" = 2.7182818284590451$;
 inline 1 gamma';
 gamma' :: Mpl.F8 {} @ "McdRun.gamma'" = 0.57721566490153287$;
 op_matrix :: Mpl.I4->Mpl.I4->Mpl.MatVal a @ "[mplrun]Mcd.MatVal::reserve(System.Int32,System.Int32)";
 infixl 2 <|;
 (<|) :: Mpl.MatVal a->b->Mpl.MatVal a @ 84;
 suffix 1 <|>;
 (<|>) :: Mpl.MatVal a->Mpl.Matrix a @ "instance[mplrun]Mcd.MatVal::SetShape()";
 data Vectorization = AllowVectorization | IgnoreVectorization;
 data License = Premium | Free;
 data DocumentationInfo = Undocumented | Deprecated | DevOnly | Plotting | BesselFns | ComplexNumbersFns | CurveFittingFns | DataAnalysisFns | DOEFns | DiffEqFns | ExpTypeFns | FileFns | FinanceFns | FnAnalysis | FourierTransformFns | GraphingFns | HyperbolicFns | ImageFns | InterpolationFns | LogFns | NumberTheoryFns | PiecewiseFns | ProbDensityFns | ProbDistribFns | RandomNumbersFns | SignalProcessingFns | SolvingFns | SortingFns | SpecialFns | StatisticsFns | StringFns | SymbolicsFns | TrigFns | TruncationFns | VectorFns | WaveletsFns;
 type DynFunction = McdRun.Dyn;
 data Arguments = StdArgs | OptArgs Mpl.Int Mpl.Int | VarArgs;
 ignore_vectorization :: McdRun.DynFunction->McdRun.DynFunction @ "instance[mplrun]Mpl.Run.Function::IgnoreVectorization()";
 dyn_stdfunc :: a->McdRun.Dyn @ 46;
 dyn_varfunc :: (a->b)->McdRun.Dyn @ "[mplrun]Mpl.Run.Fn_varargs::.ctor([mplrun]Mpl.Run.Function)";
 op_apply3 :: function->a->b->c->McdRun.Dyn @ "virtual[mplrun]Mcd.DimVal::DynCall(System.Object,System.Object,System.Object)";
 op_apply4 :: function->a->b->c->d->McdRun.Dyn @ "virtual[mplrun]Mcd.DimVal::DynCall(System.Object,System.Object,System.Object,System.Object)";
 op_vectorize :: function->tuple->McdRun.Dyn @ "virtual[mplrun]Mcd.DimVal::VecApply(System.Object[])";
 op_vectorize_1 :: function->a->McdRun.Dyn @ "virtual[mplrun]Mcd.DimVal::VecCall(System.Object)";
 dyn_tuplefunc :: (a->b)->Mpl.I4->nm->McdRun.Dyn @ "[mplrun]Mpl.Run.Fn_CurryTuple::.ctor([mplrun]Mpl.Run.Function,System.Int32,System.Object)";
 op_mpl_apply :: function->tuple->McdRun.Dyn @ "virtual[mplrun]Mcd.DimVal::Apply(System.Object[])";
 op_papply :: function->tuple->McdRun.Dyn @ "[mplrun]Mpl.Run.Fn_papp::.ctor([mplrun]Mpl.Run.Function,System.Object[])";
 op_apply :: function->tuple->McdRun.Dyn @ "virtual[mplrun]Mcd.DimVal::DynApply(System.Object[])";
 op_apply1 :: function->a->McdRun.Dyn @ "virtual[mplrun]Mcd.DimVal::DynCall(System.Object)";
 op_apply2 :: function->a->b->McdRun.Dyn @ "virtual[mplrun]Mcd.DimVal::DynCall(System.Object,System.Object)";
 op_vectorize_2 :: function->a->b->McdRun.Dyn @ "virtual[mplrun]Mcd.DimVal::VecCall(System.Object,System.Object)";
 op_vectorize_3 :: function->a->b->c->McdRun.Dyn @ "virtual[mplrun]Mcd.DimVal::VecCall(System.Object,System.Object,System.Object)";
 inverse_function :: (a->b)->b->a @ "instance[mplrun]Mpl.Run.Function::get_InverseFunction()";
 drrv' :: Mpl.F8 {a}->Mpl.F8 {a}->McdRun.Dim->McdRun.V {a} @ "[mplrun]Mcd.NumVal::.ctor(System.Double,System.Double,[mplrun]Mcd.Dim)";
 d_zero_dim :: McdRun.Dim @ "[mplrun]Mcd.Dim::identity";
 data Dv a = Dv a McdRun.Dim;
 as_val :: McdRun.Dv a->a @ 46;
 as_dv :: a->McdRun.Dv a @ 46;
 as_dyn :: a->McdRun.Dyn @ 46;
 dsig :: Mpl.String->McdRun.Dim @ "[mplrun]Mcd.Dim::Parse(System.String)";
 dstr :: McdRun.Dim->Mpl.String @ "instance[mplrun]Mcd.Dim::ToString()";
 value_as_dyn :: McdRun.V {d}->McdRun.Dyn @ 46;
 dimof :: a->McdRun.Dim @ "[mplrun]Mcd.DimVal::DimOf(System.Object)";
 null_or_dimof :: a->Mpl.NullOr McdRun.Dim @ "[mplrun]Mcd.DimVal::DimOf(System.Object)";
 dcast :: McdRun.Dyn->McdRun.Dim->McdRun.Dyn @ "[mplrun]Mcd.DimVal::DimCast(System.Object,[mplrun]Mcd.Dim)";
 range_steps :: McdRun.Dyn->Mpl.I4 @ "virtual[mplrun]Mcd.DimVal::get_Rsize()";
 range_final :: McdRun.Dyn->McdRun.Dyn @ "instance[mplrun]Mcd.DimVal::get_Rfinal()";
 bv :: Mpl.Bool->Mpl.Value {} @ 70;
 ibv :: Mpl.I4->Mpl.Value {} @ 73;
 le_i4' :: Mpl.NumVal {d}->Mpl.NumVal {d}->Mpl.I4 @ "[mplrun]Mcd.NumVal::LessEqThan";
 ge_i4' :: Mpl.NumVal {d}->Mpl.NumVal {d}->Mpl.I4 @ "[mplrun]Mcd.NumVal::GreaterEqThan";
 dv :: a->McdRun.Dim->McdRun.Dyn @ "[mplrun]Mcd.DimVal::dyn(System.Object,[mplrun]Mcd.Dim)";
 fv :: ([McdRun.Dyn]->McdRun.Dyn)->McdRun.Dyn @ 46;
 derase :: Mpl.Matrix a->Mpl.Matrix b @ 46;
 derase_f8 :: Mpl.F8 {a}->Mpl.F8 {} @ 46;
 dpol :: McdRun.Dim @ "McdRun.dpol";
 sv :: Mpl.String->Mpl.Value {d} @ "[mplrun]Mcd.StrVal::.ctor(System.String)";
 mm :: Mpl.MatVal a->Mpl.Matrix a @ 46;
 eq_i4 :: a->a->Mpl.I4 @ "virtual System.Object::Equals(System.Object)";
 lt_i4' :: Mpl.NumVal {d}->Mpl.NumVal {d}->Mpl.I4 @ "[mplrun]Mcd.NumVal::LessThan";
 gt_i4' :: Mpl.NumVal {d}->Mpl.NumVal {d}->Mpl.I4 @ "[mplrun]Mcd.NumVal::GreaterThan";
 as_matrix_m :: McdRun.Msg->Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_matrix_m";
 as_matrix_ma :: McdRun.Msg->McdRun.Arg->Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_matrix_ma";
 is_matrix :: Mpl.Matrix a->Mpl.Bool @ "McdRun.is_matrix";
 as_string :: Mpl.Value {d}->Mpl.String @ "McdRun.as_string";
 as_string_a :: McdRun.Arg->Mpl.Value {d}->Mpl.String @ "McdRun.as_string_a";
 as_string_m :: McdRun.Msg->Mpl.Value {d}->Mpl.String @ "McdRun.as_string_m";
 as_string_ma :: McdRun.Msg->McdRun.Arg->Mpl.Value {d}->Mpl.String @ "McdRun.as_string_ma";
 is_string :: Mpl.Value {d}->Mpl.Bool @ "McdRun.is_string";
 is_real :: Mpl.Value {d}->Mpl.Bool @ "McdRun.is_real";
 as_real :: Mpl.Value {d}->Mpl.Real {d} @ "McdRun.as_real";
 as_real_a :: McdRun.Arg->Mpl.Value {d}->Mpl.Real {d} @ "McdRun.as_real_a";
 as_real_m :: McdRun.Msg->Mpl.Value {d}->Mpl.Real {d} @ "McdRun.as_real_m";
 as_real_ma :: McdRun.Msg->McdRun.Arg->Mpl.Value {d}->Mpl.Real {d} @ "McdRun.as_real_ma";
 is_f8 :: Mpl.Value {d}->Mpl.I4 @ "McdRun.is_f8";
 as_f8 :: Mpl.Value {d}->Mpl.F8 {d} @ "McdRun.as_f8";
 as_f8_a :: McdRun.Arg->Mpl.Value {d}->Mpl.F8 {d} @ "McdRun.as_f8_a";
 as_f8_m :: McdRun.Msg->Mpl.Value {d}->Mpl.F8 {d} @ "McdRun.as_f8_m";
 as_f8_ma :: McdRun.Msg->McdRun.Arg->Mpl.Value {d}->Mpl.F8 {d} @ "McdRun.as_f8_ma";
 is_i4 :: Mpl.Value {}->Mpl.I4 @ "McdRun.is_i4";
 as_i4_a :: McdRun.Arg->Mpl.Value {}->Mpl.I4 @ "McdRun.as_i4_a";
 as_i4_m :: McdRun.Msg->Mpl.Value {}->Mpl.I4 @ "McdRun.as_i4_m";
 as_i4_ma :: McdRun.Msg->McdRun.Arg->Mpl.Value {}->Mpl.I4 @ "McdRun.as_i4_ma";
 is_int :: Mpl.Value {}->Mpl.Bool @ "McdRun.is_int";
 as_int :: Mpl.Value {}->Mpl.Int @ "McdRun.as_int";
 as_int_a :: McdRun.Arg->Mpl.Value {}->Mpl.Int @ "McdRun.as_int_a";
 as_int_m :: McdRun.Msg->Mpl.Value {}->Mpl.Int @ "McdRun.as_int_m";
 as_int_ma :: McdRun.Msg->McdRun.Arg->Mpl.Value {}->Mpl.Int @ "McdRun.as_int_ma";
 is_vector :: Mpl.Matrix a->Mpl.Bool @ "McdRun.is_vector";
 as_vector :: Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_vector";
 as_vector_a :: McdRun.Arg->Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_vector_a";
 as_vector_m :: McdRun.Msg->Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_vector_m";
 as_vector_ma :: McdRun.Msg->McdRun.Arg->Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_vector_ma";
 is_real_vector :: Mpl.Matrix a->Mpl.Bool @ "McdRun.is_real_vector";
 as_real_vector :: Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_real_vector";
 as_real_vector_a :: McdRun.Arg->Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_real_vector_a";
 as_real_vector_m :: McdRun.Msg->Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_real_vector_m";
 as_real_vector_ma :: McdRun.Msg->McdRun.Arg->Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_real_vector_ma";
 as_range_a :: McdRun.Arg->Mpl.Value a->McdRun.RngVal @ "McdRun.as_range_a";
 as_range_m :: McdRun.Msg->Mpl.Value a->McdRun.RngVal @ "McdRun.as_range_m";
 as_range_ma :: McdRun.Msg->McdRun.Arg->Mpl.Value a->McdRun.RngVal @ "McdRun.as_range_ma";
 is_range :: Mpl.Matrix a->Mpl.Bool @ "McdRun.is_range";
 as_string_index_a :: McdRun.Arg->McdRun.O->Mpl.Value {}->Mpl.I4 @ "McdRun.as_string_index_a";
 rvec :: [Mpl.Real {}]->Mpl.Value {} @ "McdRun.rvec";
 rmat :: Mpl.Int->[Mpl.Real {}]->Mpl.Value {} @ "McdRun.rmat";
 siv' :: Mpl.I4->Mpl.Value {} @ "McdRun.siv'";
 dnum :: McdRun.V {d}->Mpl.String->McdRun.Dyn @ "McdRun.dnum";
 dstrip :: McdRun.Dyn->Mpl.Value {} @ "McdRun.dstrip";
 duniform' :: Mpl.MatVal a->Mpl.Bool @ "McdRun.duniform'";
 duniform :: Mpl.Value a->Mpl.Bool @ "McdRun.duniform";
 is_dim_of :: a->McdRun.Dim->Mpl.Bool @ "McdRun.is_dim_of";
 dimless :: a->Mpl.Bool @ "McdRun.dimless";
 iv :: Mpl.Int->Mpl.Value {} @ "McdRun.iv";
 rv :: Mpl.Real {}->Mpl.Value {} @ "McdRun.rv";
 rrv :: Mpl.Real {}->Mpl.Real {}->Mpl.Value {} @ "McdRun.rrv";
 bi :: Mpl.Bool->Mpl.I4 @ "McdRun.bi";
 lt_i4 :: Mpl.Value a->Mpl.Value a->Mpl.I4 @ "McdRun.lt_i4";
 gt_i4 :: Mpl.Value a->Mpl.Value a->Mpl.I4 @ "McdRun.gt_i4";
 leq_i4 :: Mpl.Value a->Mpl.Value a->Mpl.I4 @ "McdRun.leq_i4";
 geq_i4 :: Mpl.Value a->Mpl.Value a->Mpl.I4 @ "McdRun.geq_i4";
 eq_b :: a->a->Mpl.Bool @ "McdRun.eq_b";
 lt_b :: Mpl.Value a->Mpl.Value a->Mpl.Bool @ "McdRun.lt_b";
 gt_b :: Mpl.Value a->Mpl.Value a->Mpl.Bool @ "McdRun.gt_b";
 eq :: a->a->Mpl.Value {} @ "McdRun.eq";
 op_eq :: a->a->Mpl.Value {} @ "McdRun.op_eq";
 lt :: Mpl.Value a->Mpl.Value a->Mpl.Value {} @ "McdRun.lt";
 gt :: Mpl.Value a->Mpl.Value a->Mpl.Value {} @ "McdRun.gt";
 neq_i4 :: a->a->Mpl.I4 @ "McdRun.neq_i4";
 neq_b :: a->a->Mpl.Bool @ "McdRun.neq_b";
 neq :: a->a->Mpl.Value {} @ "McdRun.neq";
 op_neq :: a->a->Mpl.Value {} @ "McdRun.op_neq";
 leq_b :: Mpl.Value a->Mpl.Value a->Mpl.Bool @ "McdRun.leq_b";
 leq :: Mpl.Value a->Mpl.Value a->Mpl.Value {} @ "McdRun.leq";
 geq_b :: Mpl.Value a->Mpl.Value a->Mpl.Bool @ "McdRun.geq_b";
 geq :: Mpl.Value a->Mpl.Value a->Mpl.Value {} @ "McdRun.geq";
 real :: Mpl.NumVal {d}->Mpl.Real {d} @ "McdRun.real";
 imag :: Mpl.NumVal {d}->Mpl.Real {d} @ "McdRun.imag";
 rows :: Mpl.MatVal a->Mpl.Int @ "McdRun.rows";
 cols :: Mpl.MatVal a->Mpl.Int @ "McdRun.cols";
 cast :: McdRun.Msg->McdRun.Arg->Mpl.NullOr a->a @ "McdRun.cast";
 as_number :: Mpl.Value {d}->Mpl.NumVal {d} @ "McdRun.as_number";
 as_number_a :: McdRun.Arg->Mpl.Value {d}->Mpl.NumVal {d} @ "McdRun.as_number_a";
 as_number_m :: McdRun.Msg->Mpl.Value {d}->Mpl.NumVal {d} @ "McdRun.as_number_m";
 as_number_ma :: McdRun.Msg->McdRun.Arg->Mpl.Value {d}->Mpl.NumVal {d} @ "McdRun.as_number_ma";
 is_number :: Mpl.Value {d}->Mpl.Bool @ "McdRun.is_number";
 as_function_a :: McdRun.Arg->value->b->c @ "McdRun.as_function_a";
 to_matrix :: Mpl.Matrix a->Mpl.MatVal a @ "McdRun.to_matrix";
 as_matrix :: Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_matrix";
 as_matrix_a :: McdRun.Arg->Mpl.Matrix a->Mpl.MatVal a @ "McdRun.as_matrix_a";
 get_1 :: Mpl.Matrix a->Mpl.Value {}->a @ "McdRun.get_1";
 sym_get_1 :: Mpl.Matrix a->Mpl.Value {}->a @ "McdRun.sym_get_1";
 set_1 :: Mpl.Matrix a->Mpl.Value {}->a->Mpl.Matrix a @ "McdRun.set_1";
 get_2 :: Mpl.Matrix a->Mpl.Value {}->Mpl.Value {}->a @ "McdRun.get_2";
 sym_get_2 :: Mpl.Matrix a->Mpl.Value {}->Mpl.Value {}->a @ "McdRun.sym_get_2";
 set_2 :: Mpl.Matrix a->Mpl.Value {}->Mpl.Value {}->a->Mpl.Matrix a @ "McdRun.set_2";
 getcol :: Mpl.Matrix a->Mpl.Value {}->Mpl.Matrix a @ "McdRun.getcol";
 getrow :: Mpl.Matrix a->Mpl.Value {}->Mpl.Matrix a @ "McdRun.getrow";
 not_matrix :: a->Mpl.Bool @ "McdRun.not_matrix";
 is_integral :: Mpl.F8 {d}->Mpl.Bool @ "McdRun.is_integral";
 vectorize_1 :: (a->b)->a->b @ "McdRun.vectorize_1";
 vectorize_2 :: (a->b->c)->(a,b)->c @ "McdRun.vectorize_2";
 vectorize_2' :: (a->b->c)->a->b->c @ "McdRun.vectorize_2'";
 vectorize_3 :: (a->b->c->d)->(a,b,c)->d @ "McdRun.vectorize_3";
 reserve :: Mpl.Value {}->Mpl.Matrix a @ "McdRun.reserve";
 push :: Mpl.Matrix a->a->Mpl.Matrix a @ "McdRun.push";
 replicateM :: a->Mpl.I4->Mpl.Matrix a @ "McdRun.replicateM";
 init_vector' :: Mpl.I4->[a]->Mpl.MatVal a @ "McdRun.init_vector'";
 init_vector :: Mpl.I4->[a]->Mpl.Matrix a @ "McdRun.init_vector";
 init_array' :: Mpl.I4->Mpl.I4->[a]->Mpl.MatVal a @ "McdRun.init_array'";
 init_array :: Mpl.I4->Mpl.I4->[a]->Mpl.Matrix a @ "McdRun.init_array";
 op_vector_arg :: Mpl.I4->a->Mpl.Matrix a @ "McdRun.op_vector_arg";
 preallocate2 :: Mpl.Matrix a->Mpl.Value {}->Mpl.MatVal a @ "McdRun.preallocate2";
 preallocate3 :: Mpl.Matrix a->Mpl.Value {}->Mpl.Value {}->Mpl.MatVal a @ "McdRun.preallocate3";
 unit :: (Mpl.String,Mpl.String,Mpl.String,Mpl.Value {a},McdRun.Signature)->McdRun.Unit @ "McdRun.unit";
 unit_system :: (Mpl.String,McdRun.UnitSystemCode,McdRun.GUID,[McdRun.Unit],[McdRun.Unit])->McdRun.UnitSystem @ "McdRun.unit_system";
 unit_system_group :: McdRun.UnitSystem->McdRun.UnitSystemGroup @ "McdRun.unit_system_group";
 set_unit_system_details_old :: McdRun.UnitSystem->[McdRun.Unit]->[McdRun.Unit]->() @ "McdRun.set_unit_system_details_old";
 set_unit_system_details :: McdRun.UnitSystemGroup->Mpl.I4->[McdRun.Unit]->[McdRun.Unit]->() @ "McdRun.set_unit_system_details";
 multiply_by_unit :: Mpl.Value {d}->Mpl.Value {e}->Mpl.Value {d e} @ "McdRun.multiply_by_unit";
 times_unit :: Mpl.Value {a}->Mpl.Value {a-1}->Mpl.Value {} @ "McdRun.times_unit";
 apply_affine_unit :: McdRun.Dyn->McdRun.Dyn->McdRun.Dyn @ "McdRun.apply_affine_unit";
 forRange2 :: Mpl.Value {}->Mpl.Value {}->Mpl.NullOr (McdRun.VIterator {}) @ "McdRun.forRange2";
 check_non_negative :: McdRun.Arg->McdRun.V {d}->McdRun.V {d} @ "McdRun.check_non_negative";
 check_non_negative_v :: McdRun.Arg->McdRun.V {d}->McdRun.V {d} @ "McdRun.check_non_negative_v";
 check_real :: McdRun.Arg->McdRun.V {d}->McdRun.V {d} @ "McdRun.check_real";
 check_real_v :: McdRun.Arg->McdRun.V {d}->McdRun.V {d} @ "McdRun.check_real_v";
 import MplPrelude;
 import MplPrimitives;
 import Mpl;
}
-- implementation
-- [MirrorBlocked] `to_matrix` currently lacks a source form that emits Mathcad's `isinst; stloc.0; ldloc.0; brfalse`; the closest case-pattern form emits `dup; brtrue` and the typed `as` form omits `isinst`. The module .cctor also differs: Mathcad initializes check_real with ldftn/newobj/ldc.i4.2, while this compiler currently emits only a call to Update.
default_matrix' : System.Object = (new Mcd.MatVal(0)).Fix()
dpol : System.Object = null
gamma' : Mpl.F8 = 0.5772156649015329
e' : Mpl.F8 = 2.718281828459045
pi' : Mpl.F8 = 3.141592653589793
update = default_matrix' := (new Mcd.MatVal(0)).Fix(); dpol := null; gamma' := 0.5772156649015329; e' := 2.718281828459045; pi' := 3.141592653589793
is_matrix value = value is Mcd.MatVal
is_range value = value is Mcd.RngVal
is_number value = value is Mcd.NumVal
is_f8 value = case value of Mcd.NumVal number -> tail (number as Mcd.NumVal).get_IsPureReal() | _ -> 0
is_i4 value = case value of Mcd.NumVal number -> tail (number as Mcd.NumVal).get_IsInt() | _ -> 0
is_real value = if is_f8 value then True.singleton else null
is_int value = if is_i4 value then True.singleton else null
is_string value = (value as Mcd.DimVal).get_IsString()
is_vector value = case value of Mcd.MatVal matrix -> tail (matrix as Mcd.MatVal).get_IsVector() | _ -> null
is_real_vector value = case value of Mcd.MatVal matrix -> tail (matrix as Mcd.MatVal).get_IsRealVector() | _ -> null
-- [MirrorBlocked] See module note above: expected IL starts `ldarg.0; isinst Mcd.MatVal; stloc.0`.
to_matrix value = let matrix : Mpl.Object = value as Mcd.MatVal in if matrix != null then matrix else default_matrix'
getrow matrix index = ((as_matrix matrix) as Mcd.MatVal).Row((index as Mcd.DimVal).asDimlessInt())
getcol matrix index = ((as_matrix matrix) as Mcd.MatVal).Column((index as Mcd.DimVal).asDimlessInt())
as_range_m message value = tail McdRun.values.as_range_ma message 0 value
as_real_vector_m message value = tail McdRun.values.as_real_vector_ma message 0 value
as_vector_m message value = tail McdRun.values.as_vector_ma message 0 value
as_i4_m message value = tail McdRun.values.as_i4_ma message 0 value
as_f8_m message value = tail McdRun.values.as_f8_ma message 0 value
as_string_m message value = tail McdRun.values.as_string_ma message 0 value
as_range_a :: Mpl.I4->Mpl.Value a->McdRun.RngVal;
as_range_a argument value = tail McdRun.values.as_range_ma "must be range" argument value
as_real_vector_a :: Mpl.I4->Mpl.Matrix a->Mpl.MatVal a;
as_real_vector_a argument value = tail McdRun.values.as_real_vector_ma "must be real vector" argument value
as_vector_a :: Mpl.I4->Mpl.Matrix a->Mpl.MatVal a;
as_vector_a argument value = tail McdRun.values.as_vector_ma "must be vector" argument value
as_i4_a :: Mpl.I4->Mpl.Value {}->Mpl.I4;
as_i4_a argument value = tail McdRun.values.as_i4_ma "must be integer" argument value
as_f8_a :: Mpl.I4->Mpl.Value {d}->Mpl.F8 {d};
as_f8_a argument value = tail McdRun.values.as_f8_ma "must be real" argument value
as_string_a :: Mpl.I4->Mpl.Value {d}->Mpl.String;
as_string_a argument value = tail McdRun.values.as_string_ma "must be string" argument value
