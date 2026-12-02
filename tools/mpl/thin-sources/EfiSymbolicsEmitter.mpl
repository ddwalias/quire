-- Authored Mpl source for EfiSymbolicsEmitter; implemented batch: runEmitter.
module EfiSymbolicsEmitter (EfiSymbolicsEmitter.Builder(..),EfiSymbolicsEmitter.Writer(..),EfiSymbolicsEmitter.Scope(..),EfiSymbolicsEmitter.DerivStyle(Leibniz),EfiSymbolicsEmitter.DerivStyle(Prime),EfiSymbolicsEmitter.DerivStyle(..),EfiSymbolicsEmitter.DerivType(PDeriv),EfiSymbolicsEmitter.DerivType(Deriv),EfiSymbolicsEmitter.DerivType(..),EfiSymbolicsEmitter.EmitterValue(..),EfiSymbolicsEmitter.EmitterOp(OP_EM_BIND),EfiSymbolicsEmitter.EmitterOp(OP_EM_RETURN),EfiSymbolicsEmitter.EmitterOp(OP_EM_DO_SCHEMA),EfiSymbolicsEmitter.EmitterOp(OP_EM_DO_INDENT),EfiSymbolicsEmitter.EmitterOp(OP_EM_DO_COUNT),EfiSymbolicsEmitter.EmitterOp(OP_EM_DO_WRITER),EfiSymbolicsEmitter.EmitterOp(OP_EM_DO_SCOPES),EfiSymbolicsEmitter.EmitterOp(..),EfiSymbolicsEmitter.EmitterState(EmitterState),EfiSymbolicsEmitter.EmitterState(..),EfiSymbolicsEmitter.Emitter(Emitter),EfiSymbolicsEmitter.Emitter(..),EfiSymbolicsEmitter.make_string_builder,EfiSymbolicsEmitter._write,EfiSymbolicsEmitter.get_string,EfiSymbolicsEmitter.eGetIndent,EfiSymbolicsEmitter.useMath50,EfiSymbolicsEmitter.eGetSchema,EfiSymbolicsEmitter.eIndentUp,EfiSymbolicsEmitter.eIndentDown,EfiSymbolicsEmitter.ePopScope,EfiSymbolicsEmitter.emitInt,EfiSymbolicsEmitter.emitNewline,EfiSymbolicsEmitter.eSpace,EfiSymbolicsEmitter.useUnicodeIdentifiers,EfiSymbolicsEmitter.subs_,EfiSymbolicsEmitter.matcol_,EfiSymbolicsEmitter.matrow_,EfiSymbolicsEmitter.rsum_,EfiSymbolicsEmitter.no_loop_,EfiSymbolicsEmitter.PAny(..),EfiSymbolicsEmitter.PInStackOp(OP_EBIND),EfiSymbolicsEmitter.PInStackOp(..),EfiSymbolicsEmitter.POutStackOp(OP_PROCESSED),EfiSymbolicsEmitter.POutStackOp(..),EfiSymbolicsEmitter.PEState(..),EfiSymbolicsEmitter.Preemit(PE),EfiSymbolicsEmitter.Preemit(..),EfiSymbolicsEmitter.id_hold,EfiSymbolicsEmitter.str_complexes,EfiSymbolicsEmitter.str_rationals,EfiSymbolicsEmitter.str_reals,EfiSymbolicsEmitter.str_integers,EfiSymbolicsEmitter.basic_set_labels,EfiSymbolicsEmitter.doublestruck_C,EfiSymbolicsEmitter.doublestruck_Q,EfiSymbolicsEmitter.doublestruck_R,EfiSymbolicsEmitter.doublestruck_Z,EfiSymbolicsEmitter.translator_unmangle,EfiSymbolicsEmitter.str_xin,EfiSymbolicsEmitter.str_dirac,EfiSymbolicsEmitter.display_map,EfiSymbolicsEmitter.runEmitter,EfiSymbolicsEmitter.efunc,EfiSymbolicsEmitter.emit,EfiSymbolicsEmitter.emitAndGetState,EfiSymbolicsEmitter.emitToStringForAny,EfiSymbolicsEmitter.emitToStringForClassic,EfiSymbolicsEmitter.emitToStringForPrimeTwo,EfiSymbolicsEmitter.emitToString,EfiSymbolicsEmitter.countForAny,EfiSymbolicsEmitter.countForClassic,EfiSymbolicsEmitter.countForPrimeTwo,EfiSymbolicsEmitter.asLam,EfiSymbolicsEmitter.make_string_writer,EfiSymbolicsEmitter.write,EfiSymbolicsEmitter.eBind,EfiSymbolicsEmitter.epusher,EfiSymbolicsEmitter.eempty,EfiSymbolicsEmitter.eDoSchema,EfiSymbolicsEmitter.eDoIndent,EfiSymbolicsEmitter.eDoCount,EfiSymbolicsEmitter.eDoWriter,EfiSymbolicsEmitter.eDoScopes,EfiSymbolicsEmitter.emit_seq_map,EfiSymbolicsEmitter.emit_seq,EfiSymbolicsEmitter.make_scope_s,EfiSymbolicsEmitter.make_scope,EfiSymbolicsEmitter.scope_contains,EfiSymbolicsEmitter.scope_bound,EfiSymbolicsEmitter.ePushScope,EfiSymbolicsEmitter.emitString,EfiSymbolicsEmitter.eTwo,EfiSymbolicsEmitter.eThree,EfiSymbolicsEmitter.eFour,EfiSymbolicsEmitter.eWhen,EfiSymbolicsEmitter.eBracketed,EfiSymbolicsEmitter.eIndented,EfiSymbolicsEmitter.ePrefixed,EfiSymbolicsEmitter.eDelimitedMap,EfiSymbolicsEmitter.eDelimited,EfiSymbolicsEmitter.emitTaggedInl,EfiSymbolicsEmitter.emitTagged,EfiSymbolicsEmitter.emitTaggedBreaking,EfiSymbolicsEmitter.emitOpenTag,EfiSymbolicsEmitter.emitExprsDelimited,EfiSymbolicsEmitter.emitExprsDelimited_spec,EfiSymbolicsEmitter.emitXMLLam,EfiSymbolicsEmitter.emitLam,EfiSymbolicsEmitter.eBeginProc,EfiSymbolicsEmitter.eEndProc,EfiSymbolicsEmitter.emitXMLPiecewise,EfiSymbolicsEmitter.emitPiecewiseXMLClassic,EfiSymbolicsEmitter.emitPiecewiseXMLPrime,EfiSymbolicsEmitter.emitPiecewiseXMLPrimeMore,EfiSymbolicsEmitter.emitPiecewiseXMLPrimeElse,EfiSymbolicsEmitter.emitPiecewiseXMLPrimeAlso,EfiSymbolicsEmitter.separateProgramBar,EfiSymbolicsEmitter.emitIfThen,EfiSymbolicsEmitter.preemit_fmt,EfiSymbolicsEmitter.emit_mv,EfiSymbolicsEmitter.emit_sym,EfiSymbolicsEmitter.is_variable,EfiSymbolicsEmitter.isVariable,EfiSymbolicsEmitter.isBoundVariable,EfiSymbolicsEmitter.emit_quoted,EfiSymbolicsEmitter.emitAsId,EfiSymbolicsEmitter.emitAsXMLIdUnlabeled,EfiSymbolicsEmitter.emitToken,EfiSymbolicsEmitter.emitXMLNumToken,EfiSymbolicsEmitter.emitXMLNum,EfiSymbolicsEmitter.isBasicSet,EfiSymbolicsEmitter.emitIdMangled,EfiSymbolicsEmitter.to_format,EfiSymbolicsEmitter.pfunc,EfiSymbolicsEmitter.pe_bind,EfiSymbolicsEmitter.pe_return,EfiSymbolicsEmitter.pe_lift,EfiSymbolicsEmitter.pe_map,EfiSymbolicsEmitter.pe_seq,EfiSymbolicsEmitter.pe_map_matrix,EfiSymbolicsEmitter.preemit,EfiSymbolicsEmitter._preemit,EfiSymbolicsEmitter.hold,EfiSymbolicsEmitter.pe_mapExpr,EfiSymbolicsEmitter.preemitXApp,EfiSymbolicsEmitter.preemitAxiomDeriv,EfiSymbolicsEmitter.preemitAxiomPDeriv,EfiSymbolicsEmitter.sunbox,EfiSymbolicsEmitter.emitAttr,EfiSymbolicsEmitter.emitEmptyTag,EfiSymbolicsEmitter.emitCloseTag,EfiSymbolicsEmitter.emitQuoted,EfiSymbolicsEmitter.emitParenthesized,EfiSymbolicsEmitter.emitWrapped,EfiSymbolicsEmitter.emitExpr,EfiSymbolicsEmitter.emitApply,EfiSymbolicsEmitter.emitUnaryApply,EfiSymbolicsEmitter.emitInfixApply,EfiSymbolicsEmitter.emitGenericFunctionCall,EfiSymbolicsEmitter.emitGenericFunctionCall_spec,EfiSymbolicsEmitter.is_log_op,EfiSymbolicsEmitter.emitAnyApply,EfiSymbolicsEmitter.stripParens,EfiSymbolicsEmitter.emitXDN,EfiSymbolicsEmitter.isBoundIn,EfiSymbolicsEmitter.dbg_print,EfiSymbolicsEmitter.expand_lab,EfiSymbolicsEmitter.expand_labels,EfiSymbolicsEmitter.destructure_lambda,EfiSymbolicsEmitter.emitAxiomIndefIntegral,EfiSymbolicsEmitter.decodeRangeVar,EfiSymbolicsEmitter.emitAxiomDefiniteRangeIntegral,EfiSymbolicsEmitter.genvar,EfiSymbolicsEmitter.destructure_lambda_for_derivative,EfiSymbolicsEmitter.emitAxiomDeriv,EfiSymbolicsEmitter.emitAnyDefaultApply,EfiSymbolicsEmitter.emitMuPadApply,EfiSymbolicsEmitter.emitMuPadRange2,EfiSymbolicsEmitter.emitAxiomApply,EfiSymbolicsEmitter.wrap_mv,EfiSymbolicsEmitter.emitXMLApply,EfiSymbolicsEmitter.emitXMLRange,EfiSymbolicsEmitter.emitEvalAtSet,EfiSymbolicsEmitter.emitEvalAt,EfiSymbolicsEmitter.emitXMLBasicConstraint,EfiSymbolicsEmitter.build_rangePart,EfiSymbolicsEmitter.build_setMinus,EfiSymbolicsEmitter.fixLambda,EfiSymbolicsEmitter.gensymFor,EfiSymbolicsEmitter.iExpr,EfiSymbolicsEmitter.emitXMLNestedDeriv,EfiSymbolicsEmitter.emitXMLNestedPDeriv,EfiSymbolicsEmitter.fDerivStyle,EfiSymbolicsEmitter.derivStyle,EfiSymbolicsEmitter.emitXMLDerivPrimeApplied,EfiSymbolicsEmitter.emitXMLDerivPrime,EfiSymbolicsEmitter.emitDebugInfo,EfiSymbolicsEmitter.emitLocalFunctionDefHeader,EfiSymbolicsEmitter.emitXMLDerivPrimeMessy,EfiSymbolicsEmitter.emitXMLDerivLeibniz,EfiSymbolicsEmitter.emitXMLDerivLeibnizAnalyze,EfiSymbolicsEmitter.emitXMLDerivLeibnizDispatch,EfiSymbolicsEmitter.gensymForDer,EfiSymbolicsEmitter.emitXMLDerivLeibnizWithInit,EfiSymbolicsEmitter.derivType,EfiSymbolicsEmitter.emitXMLDerivLeibnizSimple,EfiSymbolicsEmitter.emitXMLConvolveLinear,EfiSymbolicsEmitter.emitXMLConvolveCircular,EfiSymbolicsEmitter.emitXMLConvolveAnyTwo,EfiSymbolicsEmitter.decodeValArg,EfiSymbolicsEmitter.emitXMLLimit,EfiSymbolicsEmitter.emitRangeProd,EfiSymbolicsEmitter.emitRangeSum,EfiSymbolicsEmitter.decodeRangeArg,EfiSymbolicsEmitter.assureLambda,EfiSymbolicsEmitter.simplifyRangearg,EfiSymbolicsEmitter.emitRangeAccumInternal,EfiSymbolicsEmitter.emitRangeAccum2,EfiSymbolicsEmitter.emitXMLBounds,EfiSymbolicsEmitter.emitRangeAccum0,EfiSymbolicsEmitter.emitRangeAccumError,EfiSymbolicsEmitter.isComplexLit,EfiSymbolicsEmitter.isRealLit,EfiSymbolicsEmitter.simplifyRealLit,EfiSymbolicsEmitter.simplifyImagLit,EfiSymbolicsEmitter.isImagLit,EfiSymbolicsEmitter.emitFullComplex,EfiSymbolicsEmitter.emitHalfImag,EfiSymbolicsEmitter.emitXMLDefaultApply,EfiSymbolicsEmitter.emitRLApply,EfiSymbolicsEmitter.emitRLDefaultApply,EfiSymbolicsEmitter.delimiter,EfiSymbolicsEmitter.emitSequence,EfiSymbolicsEmitter.emitSquareBracketed,EfiSymbolicsEmitter.emitList,EfiSymbolicsEmitter.emitExprSeq,EfiSymbolicsEmitter.mcshowOutput,EfiSymbolicsEmitter.showAnyOutputForAny,EfiSymbolicsEmitter.showAnyOutputForClassic,EfiSymbolicsEmitter.showAnyOutputForPrimeTwo,EfiSymbolicsEmitter.showAnyOutput,EfiSymbolicsEmitter.sshowAnyOutputForAny,EfiSymbolicsEmitter.sshowAnyOutputForClassic,EfiSymbolicsEmitter.sshowAnyOutputForPrimeTwo,EfiSymbolicsEmitter.sshowAnyOutput,EfiSymbolicsEmitter.showXMLForAny,EfiSymbolicsEmitter.showXMLForClassic,EfiSymbolicsEmitter.showXMLForPrimeTwo,EfiSymbolicsEmitter.showXML,EfiSymbolicsEmitter.showMuPad,EfiSymbolicsEmitter.showRL,EfiSymbolicsEmitter.mcshowXML,EfiSymbolicsEmitter.mcshowMuPad,EfiSymbolicsEmitter.mcshowRL,EfiSymbolicsEmitter.findFormat,EfiSymbolicsEmitter.parseMathcad,EfiSymbolicsEmitter.parseMuPad,EfiSymbolicsEmitter.strip_parens,EfiSymbolicsEmitter.destructure_uminus,EfiSymbolicsEmitter.apptok,EfiSymbolicsEmitter.uminus,EfiSymbolicsEmitter.minus,EfiSymbolicsEmitter.plus,EfiSymbolicsEmitter.mult,EfiSymbolicsEmitter.div,EfiSymbolicsEmitter.t_mult,EfiSymbolicsEmitter.t_plus,EfiSymbolicsEmitter.t_minus,EfiSymbolicsEmitter.t_parens,EfiSymbolicsEmitter._preemit_t,EfiSymbolicsEmitter.t_plus_2nd,EfiSymbolicsEmitter.t_minus_2nd,EfiSymbolicsEmitter.t_uminus,EfiSymbolicsEmitter.omaptok,EfiSymbolicsEmitter.omap,EfiSymbolicsEmitter.emitExpression,EfiSymbolicsEmitter.partition,EfiSymbolicsEmitter.emitToXMLForAny,EfiSymbolicsEmitter.exprSizeForAny,EfiSymbolicsEmitter.emitToXMLForClassic,EfiSymbolicsEmitter.exprSizeForClassic,EfiSymbolicsEmitter.emitToXMLForPrimeTwo,EfiSymbolicsEmitter.exprSizeForPrimeTwo,EfiSymbolicsEmitter.emitToXML,EfiSymbolicsEmitter.exprSize,EfiSymbolicsEmitter.emitToRL,EfiSymbolicsEmitter.map_spec,EfiSymbolicsEmitter.appDepth,EfiSymbolicsEmitter.checkOutput,EfiSymbolicsEmitter.checkOutputForPrimeTwo,EfiSymbolicsEmitter.checkParsedOutputForPrimeTwo,EfiSymbolicsEmitter.checkRoundtrip,EfiSymbolicsEmitter.checkRoundtripForPrimeTwo,EfiSymbolicsEmitter.check,EfiSymbolicsEmitter.showOutputForAny,EfiSymbolicsEmitter.showOutputForClassic,EfiSymbolicsEmitter.showOutputForPrimeTwo,EfiSymbolicsEmitter.showOutput,EfiSymbolicsEmitter.mcshowOutputForAny,EfiSymbolicsEmitter.mcshowOutputForClassic,EfiSymbolicsEmitter.mcshowOutputForPrimeTwo) where
{
 data Builder;
 data Writer;
 data Scope;
 data DerivStyle = Leibniz | Prime;
 data DerivType = PDeriv | Deriv;
 data EmitterValue;
 data EmitterOp = OP_EM_BIND (EfiSymbolicsEmitter.EmitterValue->[EfiSymbolicsEmitter.EmitterOp]->[EfiSymbolicsEmitter.EmitterOp]) | OP_EM_RETURN EfiSymbolicsEmitter.EmitterValue | OP_EM_DO_SCHEMA (Mpl.Int->Mpl.Int) | OP_EM_DO_INDENT (Mpl.Int->Mpl.Int) | OP_EM_DO_COUNT (Mpl.Int->Mpl.Int) | OP_EM_DO_WRITER (MplPrelude.Maybe EfiSymbolicsEmitter.Writer->MplPrelude.Maybe EfiSymbolicsEmitter.Writer) | OP_EM_DO_SCOPES ([EfiSymbolicsEmitter.Scope]->[EfiSymbolicsEmitter.Scope]);
 data EmitterState = EmitterState{instructions::[EfiSymbolicsEmitter.EmitterOp],values::[EfiSymbolicsEmitter.EmitterValue],writer::MplPrelude.Maybe EfiSymbolicsEmitter.Writer,indent_level::Mpl.Int,token_count::Mpl.Int,schema::Mpl.Int,scopes::[EfiSymbolicsEmitter.Scope]};
 data Emitter t = Emitter ([EfiSymbolicsEmitter.EmitterOp]->[EfiSymbolicsEmitter.EmitterOp]);
 make_string_builder :: Mpl.I4->EfiSymbolicsEmitter.Builder @ "[mscorlib]System.Text.StringBuilder::.ctor(System.Int32)";
 _write :: EfiSymbolicsEmitter.Writer->Mpl.String->Mpl.IoVoid @ "virtual [mscorlib]System.IO.TextWriter::Write(System.String)";
 get_string :: EfiSymbolicsEmitter.Writer->Mpl.String @ "virtual [mscorlib]System.Object::ToString()";
 eGetIndent :: EfiSymbolicsEmitter.Emitter Mpl.Int @ "EfiSymbolicsEmitter.eGetIndent";
 useMath50 :: Mpl.Bool @ "EfiSymbolicsEmitter.useMath50";
 eGetSchema :: EfiSymbolicsEmitter.Emitter Mpl.Int @ "EfiSymbolicsEmitter.eGetSchema";
 eIndentUp :: EfiSymbolicsEmitter.Emitter Mpl.Int @ "EfiSymbolicsEmitter.eIndentUp";
 eIndentDown :: EfiSymbolicsEmitter.Emitter Mpl.Int @ "EfiSymbolicsEmitter.eIndentDown";
 ePopScope :: EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.ePopScope";
 emitInt :: Mpl.Int->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitInt";
 emitNewline :: EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitNewline";
 eSpace :: EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.eSpace";
 useUnicodeIdentifiers :: Mpl.Bool @ "EfiSymbolicsEmitter.useUnicodeIdentifiers";
 subs_ :: EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.subs_";
 matcol_ :: EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.matcol_";
 matrow_ :: EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.matrow_";
 rsum_ :: EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.rsum_";
 no_loop_ :: EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.no_loop_";
 data PAny;
 data PInStackOp = OP_EBIND (EfiSymbolicsEmitter.PAny->EfiSymbolicsEmitter.PAny);
 data POutStackOp = OP_PROCESSED EfiSymbolicsEmitter.PAny;
 type PEState = ([EfiSymbolicsEmitter.PInStackOp],[EfiSymbolicsEmitter.POutStackOp]);
 data Preemit t = PE (EfiSymbolicsEmitter.PEState->EfiSymbolicsEmitter.PEState);
 id_hold :: EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.id_hold";
 str_complexes :: Mpl.String @ "EfiSymbolicsEmitter.str_complexes";
 str_rationals :: Mpl.String @ "EfiSymbolicsEmitter.str_rationals";
 str_reals :: Mpl.String @ "EfiSymbolicsEmitter.str_reals";
 str_integers :: Mpl.String @ "EfiSymbolicsEmitter.str_integers";
 basic_set_labels :: EfiSymbolicsLabels.LabelSet @ "EfiSymbolicsEmitter.basic_set_labels";
 doublestruck_C :: EfiSymbolicsLexer.Token @ "EfiSymbolicsEmitter.doublestruck_C";
 doublestruck_Q :: EfiSymbolicsLexer.Token @ "EfiSymbolicsEmitter.doublestruck_Q";
 doublestruck_R :: EfiSymbolicsLexer.Token @ "EfiSymbolicsEmitter.doublestruck_R";
 doublestruck_Z :: EfiSymbolicsLexer.Token @ "EfiSymbolicsEmitter.doublestruck_Z";
 translator_unmangle :: Mpl.String->Mpl.String @ "[efisymbolics_]Efi.Symbolics::translator_unmangle";
 str_xin :: Mpl.String @ "EfiSymbolicsEmitter.str_xin";
 str_dirac :: Mpl.String @ "EfiSymbolicsEmitter.str_dirac";
 display_map :: Hashtable.ManyToOneMap EfiSymbolicsLexer.Token EfiSymbolicsLexer.Token @ "EfiSymbolicsEmitter.display_map";
 runEmitter :: EfiSymbolicsEmitter.EmitterState->EfiSymbolicsEmitter.EmitterState @ "EfiSymbolicsEmitter.runEmitter";
 efunc :: EfiSymbolicsEmitter.Emitter t->[EfiSymbolicsEmitter.EmitterOp]->[EfiSymbolicsEmitter.EmitterOp] @ "EfiSymbolicsEmitter.efunc";
 emit :: EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.EmitterState->EfiSymbolicsEmitter.EmitterState @ "EfiSymbolicsEmitter.emit";
 emitAndGetState :: Mpl.Int->Mpl.Int->EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.EmitterState @ "EfiSymbolicsEmitter.emitAndGetState";
 emitToStringForAny :: Mpl.Int->EfiSymbolicsEmitter.Emitter t->Mpl.String @ "EfiSymbolicsEmitter.emitToStringForAny";
 emitToStringForClassic :: EfiSymbolicsEmitter.Emitter t->Mpl.String @ "EfiSymbolicsEmitter.emitToStringForClassic";
 emitToStringForPrimeTwo :: EfiSymbolicsEmitter.Emitter t->Mpl.String @ "EfiSymbolicsEmitter.emitToStringForPrimeTwo";
 emitToString :: EfiSymbolicsEmitter.Emitter t->Mpl.String @ "EfiSymbolicsEmitter.emitToString";
 countForAny :: Mpl.Int->EfiSymbolicsEmitter.Emitter t->Mpl.Int @ "EfiSymbolicsEmitter.countForAny";
 countForClassic :: EfiSymbolicsEmitter.Emitter t->Mpl.Int @ "EfiSymbolicsEmitter.countForClassic";
 countForPrimeTwo :: EfiSymbolicsEmitter.Emitter t->Mpl.Int @ "EfiSymbolicsEmitter.countForPrimeTwo";
 asLam :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.asLam";
 make_string_writer :: Mpl.Int->MplPrelude.Maybe EfiSymbolicsEmitter.Writer @ "EfiSymbolicsEmitter.make_string_writer";
 write :: Mpl.String->MplPrelude.Maybe EfiSymbolicsEmitter.Writer->MplPrelude.Maybe EfiSymbolicsEmitter.Writer @ "EfiSymbolicsEmitter.write";
 eBind :: EfiSymbolicsEmitter.Emitter t->(t->EfiSymbolicsEmitter.Emitter u)->EfiSymbolicsEmitter.Emitter u @ "EfiSymbolicsEmitter.eBind";
 epusher :: EfiSymbolicsEmitter.EmitterOp->EfiSymbolicsEmitter.Emitter t @ "EfiSymbolicsEmitter.epusher";
 eempty :: t->EfiSymbolicsEmitter.Emitter t @ "EfiSymbolicsEmitter.eempty";
 eDoSchema :: (Mpl.Int->Mpl.Int)->EfiSymbolicsEmitter.Emitter Mpl.Int @ "EfiSymbolicsEmitter.eDoSchema";
 eDoIndent :: (Mpl.Int->Mpl.Int)->EfiSymbolicsEmitter.Emitter Mpl.Int @ "EfiSymbolicsEmitter.eDoIndent";
 eDoCount :: (Mpl.Int->Mpl.Int)->EfiSymbolicsEmitter.Emitter Mpl.Int @ "EfiSymbolicsEmitter.eDoCount";
 eDoWriter :: (MplPrelude.Maybe EfiSymbolicsEmitter.Writer->MplPrelude.Maybe EfiSymbolicsEmitter.Writer)->EfiSymbolicsEmitter.Emitter (MplPrelude.Maybe EfiSymbolicsEmitter.Writer) @ "EfiSymbolicsEmitter.eDoWriter";
 eDoScopes :: ([EfiSymbolicsEmitter.Scope]->[EfiSymbolicsEmitter.Scope])->EfiSymbolicsEmitter.Emitter [EfiSymbolicsEmitter.Scope] @ "EfiSymbolicsEmitter.eDoScopes";
 emit_seq_map :: (a->EfiSymbolicsEmitter.Emitter t)->[a]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emit_seq_map";
 emit_seq :: [EfiSymbolicsEmitter.Emitter t]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emit_seq";
 make_scope_s :: [Mpl.String]->EfiSymbolicsEmitter.Scope @ "EfiSymbolicsEmitter.make_scope_s";
 make_scope :: [EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Scope @ "EfiSymbolicsEmitter.make_scope";
 scope_contains :: Mpl.String->EfiSymbolicsEmitter.Scope->Mpl.Bool @ "EfiSymbolicsEmitter.scope_contains";
 scope_bound :: Mpl.String->EfiSymbolicsEmitter.Emitter Mpl.Bool @ "EfiSymbolicsEmitter.scope_bound";
 ePushScope :: [EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.ePushScope";
 emitString :: Mpl.String->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitString";
 eTwo :: EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter u->EfiSymbolicsEmitter.Emitter u @ "EfiSymbolicsEmitter.eTwo";
 eThree :: EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter u->EfiSymbolicsEmitter.Emitter v->EfiSymbolicsEmitter.Emitter v @ "EfiSymbolicsEmitter.eThree";
 eFour :: EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter u->EfiSymbolicsEmitter.Emitter v->EfiSymbolicsEmitter.Emitter w->EfiSymbolicsEmitter.Emitter w @ "EfiSymbolicsEmitter.eFour";
 eWhen :: EfiSymbolicsLexer.Format->EfiSymbolicsLexer.Format->EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.eWhen";
 eBracketed :: EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter u->EfiSymbolicsEmitter.Emitter v->EfiSymbolicsEmitter.Emitter u @ "EfiSymbolicsEmitter.eBracketed";
 eIndented :: EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter t @ "EfiSymbolicsEmitter.eIndented";
 ePrefixed :: [EfiSymbolicsEmitter.Emitter t]->EfiSymbolicsEmitter.Emitter u->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.ePrefixed";
 eDelimitedMap :: (a->EfiSymbolicsEmitter.Emitter t)->[a]->EfiSymbolicsEmitter.Emitter u->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.eDelimitedMap";
 eDelimited :: [EfiSymbolicsEmitter.Emitter t]->EfiSymbolicsEmitter.Emitter u->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.eDelimited";
 emitTaggedInl :: Mpl.String->[(Mpl.String,Mpl.String)]->EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter t @ "EfiSymbolicsEmitter.emitTaggedInl";
 emitTagged :: Mpl.String->[(Mpl.String,Mpl.String)]->EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter t @ "EfiSymbolicsEmitter.emitTagged";
 emitTaggedBreaking :: Mpl.String->[(Mpl.String,Mpl.String)]->EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter t @ "EfiSymbolicsEmitter.emitTaggedBreaking";
 emitOpenTag :: Mpl.String->[(Mpl.String,Mpl.String)]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitOpenTag";
 emitExprsDelimited :: EfiSymbolicsLexer.Format->[EfiSymbolicsParser.Expr]->Mpl.String->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitExprsDelimited";
 emitExprsDelimited_spec :: EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->Mpl.String->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitExprsDelimited_spec";
 emitXMLLam :: EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLLam";
 emitLam :: EfiSymbolicsLexer.Format->[EfiSymbolicsParser.Expr]->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitLam";
 eBeginProc :: EfiSymbolicsLexer.Format->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.eBeginProc";
 eEndProc :: EfiSymbolicsLexer.Format->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.eEndProc";
 emitXMLPiecewise :: [(EfiSymbolicsParser.Expr,EfiSymbolicsParser.Expr)]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLPiecewise";
 emitPiecewiseXMLClassic :: [(EfiSymbolicsParser.Expr,EfiSymbolicsParser.Expr)]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitPiecewiseXMLClassic";
 emitPiecewiseXMLPrime :: [(EfiSymbolicsParser.Expr,EfiSymbolicsParser.Expr)]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitPiecewiseXMLPrime";
 emitPiecewiseXMLPrimeMore :: Mpl.Bool->[(EfiSymbolicsParser.Expr,EfiSymbolicsParser.Expr)]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitPiecewiseXMLPrimeMore";
 emitPiecewiseXMLPrimeElse :: [(EfiSymbolicsParser.Expr,EfiSymbolicsParser.Expr)]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitPiecewiseXMLPrimeElse";
 emitPiecewiseXMLPrimeAlso :: [(EfiSymbolicsParser.Expr,EfiSymbolicsParser.Expr)]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitPiecewiseXMLPrimeAlso";
 separateProgramBar :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.separateProgramBar";
 emitIfThen :: EfiSymbolicsLexer.Format->(EfiSymbolicsParser.Expr,EfiSymbolicsParser.Expr)->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitIfThen";
 preemit_fmt :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.preemit_fmt";
 emit_mv :: EfiSymbolicsEmitter.Emitter ()->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emit_mv";
 emit_sym :: EfiSymbolicsEmitter.Emitter ()->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emit_sym";
 is_variable :: EfiSymbolicsLexer.Token->Mpl.Bool @ "EfiSymbolicsEmitter.is_variable";
 isVariable :: EfiSymbolicsParser.Expr->Mpl.Bool @ "EfiSymbolicsEmitter.isVariable";
 isBoundVariable :: EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter Mpl.Bool @ "EfiSymbolicsEmitter.isBoundVariable";
 emit_quoted :: EfiSymbolicsEmitter.Emitter ()->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emit_quoted";
 emitAsId :: EfiSymbolicsLexer.Format->Mpl.String->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitAsId";
 emitAsXMLIdUnlabeled :: Mpl.String->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitAsXMLIdUnlabeled";
 emitToken :: EfiSymbolicsLexer.Format->EfiSymbolicsLexer.Token->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitToken";
 emitXMLNumToken :: Mpl.String->EfiSymbolicsLexer.Token->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLNumToken";
 emitXMLNum :: Mpl.String->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLNum";
 isBasicSet :: EfiSymbolicsParser.Expr->Mpl.Bool @ "EfiSymbolicsEmitter.isBasicSet";
 emitIdMangled :: EfiSymbolicsLexer.Format->Mpl.String->EfiSymbolicsLabels.LabelSet->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitIdMangled";
 to_format :: EfiSymbolicsLexer.Format->EfiSymbolicsMap.HexMangled->EfiSymbolicsMap.HexMangled @ "EfiSymbolicsEmitter.to_format";
 pfunc :: EfiSymbolicsEmitter.Preemit t->EfiSymbolicsEmitter.PEState->EfiSymbolicsEmitter.PEState @ "EfiSymbolicsEmitter.pfunc";
 pe_bind :: EfiSymbolicsEmitter.Preemit t->(t->EfiSymbolicsEmitter.Preemit u)->EfiSymbolicsEmitter.Preemit u @ "EfiSymbolicsEmitter.pe_bind";
 pe_return :: t->EfiSymbolicsEmitter.Preemit t @ "EfiSymbolicsEmitter.pe_return";
 pe_lift :: (a->b)->EfiSymbolicsEmitter.Preemit a->EfiSymbolicsEmitter.Preemit b @ "EfiSymbolicsEmitter.pe_lift";
 pe_map :: (a->EfiSymbolicsEmitter.Preemit b)->[a]->EfiSymbolicsEmitter.Preemit [b] @ "EfiSymbolicsEmitter.pe_map";
 pe_seq :: [EfiSymbolicsEmitter.Preemit a]->EfiSymbolicsEmitter.Preemit [a] @ "EfiSymbolicsEmitter.pe_seq";
 pe_map_matrix :: (a->EfiSymbolicsEmitter.Preemit b)->Mpl.Matrix a->EfiSymbolicsEmitter.Preemit (Mpl.Matrix b) @ "EfiSymbolicsEmitter.pe_map_matrix";
 preemit :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.preemit";
 _preemit :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter._preemit";
 hold :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.hold";
 pe_mapExpr :: (EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr)->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.pe_mapExpr";
 preemitXApp :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.preemitXApp";
 preemitAxiomDeriv :: EfiSymbolicsLexer.Format->[EfiSymbolicsParser.Expr]->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.preemitAxiomDeriv";
 preemitAxiomPDeriv :: EfiSymbolicsLexer.Format->[EfiSymbolicsParser.Expr]->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.preemitAxiomPDeriv";
 sunbox :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.sunbox";
 emitAttr :: (Mpl.String,Mpl.String)->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitAttr";
 emitEmptyTag :: Mpl.String->[(Mpl.String,Mpl.String)]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitEmptyTag";
 emitCloseTag :: Mpl.String->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitCloseTag";
 emitQuoted :: EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter t @ "EfiSymbolicsEmitter.emitQuoted";
 emitParenthesized :: EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter t @ "EfiSymbolicsEmitter.emitParenthesized";
 emitWrapped :: Mpl.String->EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter t @ "EfiSymbolicsEmitter.emitWrapped";
 emitExpr :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitExpr";
 emitApply :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitApply";
 emitUnaryApply :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitUnaryApply";
 emitInfixApply :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitInfixApply";
 emitGenericFunctionCall :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitGenericFunctionCall";
 emitGenericFunctionCall_spec :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitGenericFunctionCall_spec";
 is_log_op :: EfiSymbolicsLexer.Format->EfiSymbolicsLexer.Token->Mpl.Bool @ "EfiSymbolicsEmitter.is_log_op";
 emitAnyApply :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitAnyApply";
 stripParens :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.stripParens";
 emitXDN :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXDN";
 isBoundIn :: EfiSymbolicsEmitter.Scope->EfiSymbolicsParser.Expr->Mpl.Bool @ "EfiSymbolicsEmitter.isBoundIn";
 dbg_print :: a->a @ "EfiSymbolicsEmitter.dbg_print";
 expand_lab :: EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Scope->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.expand_lab";
 expand_labels :: [EfiSymbolicsParser.Expr]->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.expand_labels";
 destructure_lambda :: EfiSymbolicsParser.Expr->MplPrelude.Maybe ([EfiSymbolicsParser.Expr],EfiSymbolicsParser.Expr) @ "EfiSymbolicsEmitter.destructure_lambda";
 emitAxiomIndefIntegral :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitAxiomIndefIntegral";
 decodeRangeVar :: EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr] @ "EfiSymbolicsEmitter.decodeRangeVar";
 emitAxiomDefiniteRangeIntegral :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitAxiomDefiniteRangeIntegral";
 genvar :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.genvar";
 destructure_lambda_for_derivative :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->([EfiSymbolicsParser.Expr],EfiSymbolicsParser.Expr) @ "EfiSymbolicsEmitter.destructure_lambda_for_derivative";
 emitAxiomDeriv :: EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitAxiomDeriv";
 emitAnyDefaultApply :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitAnyDefaultApply";
 emitMuPadApply :: EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitMuPadApply";
 emitMuPadRange2 :: [EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitMuPadRange2";
 emitAxiomApply :: EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitAxiomApply";
 wrap_mv :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.wrap_mv";
 emitXMLApply :: EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLApply";
 emitXMLRange :: [EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLRange";
 emitEvalAtSet :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->[(EfiSymbolicsParser.Expr,EfiSymbolicsParser.Expr)]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitEvalAtSet";
 emitEvalAt :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->[(EfiSymbolicsParser.Expr,EfiSymbolicsParser.Expr)]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitEvalAt";
 emitXMLBasicConstraint :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLBasicConstraint";
 build_rangePart :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.build_rangePart";
 build_setMinus :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.build_setMinus";
 fixLambda :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.fixLambda";
 gensymFor :: EfiSymbolicsParser.Expr->Mpl.String->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.gensymFor";
 iExpr :: Mpl.Int->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.iExpr";
 emitXMLNestedDeriv :: EfiSymbolicsEmitter.DerivStyle->Mpl.Int->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLNestedDeriv";
 emitXMLNestedPDeriv :: Mpl.Int->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLNestedPDeriv";
 fDerivStyle :: EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.DerivStyle @ "EfiSymbolicsEmitter.fDerivStyle";
 derivStyle :: EfiSymbolicsEmitter.DerivStyle->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.DerivStyle @ "EfiSymbolicsEmitter.derivStyle";
 emitXMLDerivPrimeApplied :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLDerivPrimeApplied";
 emitXMLDerivPrime :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLDerivPrime";
 emitDebugInfo :: Mpl.String->EfiSymbolicsEmitter.Emitter t->EfiSymbolicsEmitter.Emitter t @ "EfiSymbolicsEmitter.emitDebugInfo";
 emitLocalFunctionDefHeader :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitLocalFunctionDefHeader";
 emitXMLDerivPrimeMessy :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLDerivPrimeMessy";
 emitXMLDerivLeibniz :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.DerivType->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLDerivLeibniz";
 emitXMLDerivLeibnizAnalyze :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.DerivType->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLDerivLeibnizAnalyze";
 emitXMLDerivLeibnizDispatch :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.DerivType->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLDerivLeibnizDispatch";
 gensymForDer :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.gensymForDer";
 emitXMLDerivLeibnizWithInit :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.DerivType->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLDerivLeibnizWithInit";
 derivType :: EfiSymbolicsEmitter.DerivType->Mpl.String @ "EfiSymbolicsEmitter.derivType";
 emitXMLDerivLeibnizSimple :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.DerivType->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLDerivLeibnizSimple";
 emitXMLConvolveLinear :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLConvolveLinear";
 emitXMLConvolveCircular :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLConvolveCircular";
 emitXMLConvolveAnyTwo :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->Mpl.Int->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLConvolveAnyTwo";
 decodeValArg :: EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr] @ "EfiSymbolicsEmitter.decodeValArg";
 emitXMLLimit :: [(Mpl.String,Mpl.String)]->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLLimit";
 emitRangeProd :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitRangeProd";
 emitRangeSum :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitRangeSum";
 decodeRangeArg :: EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr] @ "EfiSymbolicsEmitter.decodeRangeArg";
 assureLambda :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.assureLambda";
 simplifyRangearg :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.simplifyRangearg";
 emitRangeAccumInternal :: Mpl.String->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitRangeAccumInternal";
 emitRangeAccum2 :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->[EfiSymbolicsEmitter.Emitter ()] @ "EfiSymbolicsEmitter.emitRangeAccum2";
 emitXMLBounds :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLBounds";
 emitRangeAccum0 :: EfiSymbolicsParser.Expr->[EfiSymbolicsEmitter.Emitter ()] @ "EfiSymbolicsEmitter.emitRangeAccum0";
 emitRangeAccumError :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->[EfiSymbolicsEmitter.Emitter ()] @ "EfiSymbolicsEmitter.emitRangeAccumError";
 isComplexLit :: EfiSymbolicsParser.Expr->Mpl.Bool @ "EfiSymbolicsEmitter.isComplexLit";
 isRealLit :: EfiSymbolicsParser.Expr->Mpl.Bool @ "EfiSymbolicsEmitter.isRealLit";
 simplifyRealLit :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.simplifyRealLit";
 simplifyImagLit :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.simplifyImagLit";
 isImagLit :: EfiSymbolicsParser.Expr->Mpl.Bool @ "EfiSymbolicsEmitter.isImagLit";
 emitFullComplex :: [EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitFullComplex";
 emitHalfImag :: [EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitHalfImag";
 emitXMLDefaultApply :: EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitXMLDefaultApply";
 emitRLApply :: EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitRLApply";
 emitRLDefaultApply :: EfiSymbolicsParser.Expr->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitRLDefaultApply";
 delimiter :: EfiSymbolicsLexer.Format->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.delimiter";
 emitSequence :: EfiSymbolicsLexer.Format->[EfiSymbolicsEmitter.Emitter ()]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitSequence";
 emitSquareBracketed :: EfiSymbolicsEmitter.Emitter ()->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitSquareBracketed";
 emitList :: EfiSymbolicsLexer.Format->[EfiSymbolicsEmitter.Emitter ()]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitList";
 emitExprSeq :: EfiSymbolicsLexer.Format->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitExprSeq";
 mcshowOutput :: EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.mcshowOutput";
 showAnyOutputForAny :: Mpl.Int->EfiSymbolicsLexer.Format->EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showAnyOutputForAny";
 showAnyOutputForClassic :: EfiSymbolicsLexer.Format->EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showAnyOutputForClassic";
 showAnyOutputForPrimeTwo :: EfiSymbolicsLexer.Format->EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showAnyOutputForPrimeTwo";
 showAnyOutput :: EfiSymbolicsLexer.Format->EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showAnyOutput";
 sshowAnyOutputForAny :: Mpl.Int->Mpl.String->Mpl.String->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.sshowAnyOutputForAny";
 sshowAnyOutputForClassic :: Mpl.String->Mpl.String->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.sshowAnyOutputForClassic";
 sshowAnyOutputForPrimeTwo :: Mpl.String->Mpl.String->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.sshowAnyOutputForPrimeTwo";
 sshowAnyOutput :: Mpl.String->Mpl.String->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.sshowAnyOutput";
 showXMLForAny :: Mpl.Int->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showXMLForAny";
 showXMLForClassic :: Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showXMLForClassic";
 showXMLForPrimeTwo :: Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showXMLForPrimeTwo";
 showXML :: Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showXML";
 showMuPad :: Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showMuPad";
 showRL :: Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showRL";
 mcshowXML :: Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.mcshowXML";
 mcshowMuPad :: Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.mcshowMuPad";
 mcshowRL :: Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.mcshowRL";
 findFormat :: Mpl.String->EfiSymbolicsLexer.Format @ "EfiSymbolicsEmitter.findFormat";
 parseMathcad :: Mpl.String->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.parseMathcad";
 parseMuPad :: Mpl.String->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.parseMuPad";
 strip_parens :: EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.strip_parens";
 destructure_uminus :: EfiSymbolicsParser.Expr->MplPrelude.Maybe EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.destructure_uminus";
 apptok :: EfiSymbolicsLexer.Format->EfiSymbolicsLexer.Token->[EfiSymbolicsParser.Expr]->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.apptok";
 uminus :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.uminus";
 minus :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.minus";
 plus :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.plus";
 mult :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.mult";
 div :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.div";
 t_mult :: EfiSymbolicsLexer.Format->(EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr)->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.t_mult";
 t_plus :: EfiSymbolicsLexer.Format->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.t_plus";
 t_minus :: EfiSymbolicsLexer.Format->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.t_minus";
 t_parens :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.t_parens";
 _preemit_t :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter._preemit_t";
 t_plus_2nd :: EfiSymbolicsLexer.Format->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.t_plus_2nd";
 t_minus_2nd :: EfiSymbolicsLexer.Format->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.t_minus_2nd";
 t_uminus :: EfiSymbolicsLexer.Format->[EfiSymbolicsParser.Expr]->EfiSymbolicsEmitter.Preemit EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.t_uminus";
 omaptok :: EfiSymbolicsLexer.Format->EfiSymbolicsLexer.Token->EfiSymbolicsLexer.Token @ "EfiSymbolicsEmitter.omaptok";
 omap :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsParser.Expr @ "EfiSymbolicsEmitter.omap";
 emitExpression :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->EfiSymbolicsEmitter.Emitter () @ "EfiSymbolicsEmitter.emitExpression";
 partition :: Mpl.Int->[a]->[[a]] @ "EfiSymbolicsEmitter.partition";
 emitToXMLForAny :: Mpl.Int->EfiSymbolicsParser.Expr->Mpl.String @ "EfiSymbolicsEmitter.emitToXMLForAny";
 exprSizeForAny :: Mpl.Int->EfiSymbolicsParser.Expr->Mpl.Int @ "EfiSymbolicsEmitter.exprSizeForAny";
 emitToXMLForClassic :: EfiSymbolicsParser.Expr->Mpl.String @ "EfiSymbolicsEmitter.emitToXMLForClassic";
 exprSizeForClassic :: EfiSymbolicsParser.Expr->Mpl.Int @ "EfiSymbolicsEmitter.exprSizeForClassic";
 emitToXMLForPrimeTwo :: EfiSymbolicsParser.Expr->Mpl.String @ "EfiSymbolicsEmitter.emitToXMLForPrimeTwo";
 exprSizeForPrimeTwo :: EfiSymbolicsParser.Expr->Mpl.Int @ "EfiSymbolicsEmitter.exprSizeForPrimeTwo";
 emitToXML :: EfiSymbolicsParser.Expr->Mpl.String @ "EfiSymbolicsEmitter.emitToXML";
 exprSize :: EfiSymbolicsParser.Expr->Mpl.Int @ "EfiSymbolicsEmitter.exprSize";
 emitToRL :: EfiSymbolicsParser.Expr->Mpl.String @ "EfiSymbolicsEmitter.emitToRL";
 map_spec :: Mpl.Int->[EfiSymbolicsParser.Expr]->Mpl.Bool @ "EfiSymbolicsEmitter.map_spec";
 appDepth :: Mpl.Int->EfiSymbolicsParser.Expr->Mpl.Bool @ "EfiSymbolicsEmitter.appDepth";
 checkOutput :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->Mpl.String->() @ "EfiSymbolicsEmitter.checkOutput";
 checkOutputForPrimeTwo :: EfiSymbolicsLexer.Format->EfiSymbolicsParser.Expr->Mpl.String->() @ "EfiSymbolicsEmitter.checkOutputForPrimeTwo";
 checkParsedOutputForPrimeTwo :: EfiSymbolicsLexer.Format->Mpl.String->Mpl.String->() @ "EfiSymbolicsEmitter.checkParsedOutputForPrimeTwo";
 checkRoundtrip :: EfiSymbolicsLexer.Format->Mpl.String->() @ "EfiSymbolicsEmitter.checkRoundtrip";
 checkRoundtripForPrimeTwo :: EfiSymbolicsLexer.Format->Mpl.String->() @ "EfiSymbolicsEmitter.checkRoundtripForPrimeTwo";
 check :: Mpl.String->a->Mpl.String @ "EfiSymbolicsEmitter.check";
 showOutputForAny :: Mpl.Int->EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showOutputForAny";
 showOutputForClassic :: EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showOutputForClassic";
 showOutputForPrimeTwo :: EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showOutputForPrimeTwo";
 showOutput :: EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.showOutput";
 mcshowOutputForAny :: Mpl.Int->EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.mcshowOutputForAny";
 mcshowOutputForClassic :: EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.mcshowOutputForClassic";
 mcshowOutputForPrimeTwo :: EfiSymbolicsLexer.Format->Mpl.String->Mpl.String @ "EfiSymbolicsEmitter.mcshowOutputForPrimeTwo";
 import McdRun;
 import EfiSymbolicsMacros;
 import EfiSymbolicsLexer;
 import EfiSymbolicsParser;
 import EfiSymbolicsMap;
 import EfiSymbolicsLabels;
 import Mpl;
 import MplPrimitives;
 import MplPrelude;
 import Hashtable;
}
-- implementation
-- [MirrorBlocked] Generated .cctor still lacks $not_Null_or_hidden_8f028b834, which is created from the outstanding _preemit shared closure lowering.
display_map = Hashtable.values.make_many_to_one_map(((((((Mpl.Run.VecBuilder.make(17)).Push1(object_array([EfiSymbolicsLexer.T_OP_ADD.singleton,EfiSymbolicsLexer.T_PLUS.singleton]))).Push4(object_array([EfiSymbolicsLexer.T_OP_SUB.singleton,EfiSymbolicsLexer.T_MINUS.singleton]),object_array([EfiSymbolicsLexer.T_OP_NEGATE.singleton,EfiSymbolicsLexer.T_UMINUS.singleton]),object_array([EfiSymbolicsLexer.T_OP_MULT.singleton,EfiSymbolicsLexer.T_MULT.singleton]),object_array([EfiSymbolicsLexer.T_OP_DIV.singleton,EfiSymbolicsLexer.T_DIVIDE.singleton]))).Push4(object_array([EfiSymbolicsLexer.T_OP_POWER.singleton,EfiSymbolicsLexer.T_POW.singleton]),object_array([EfiSymbolicsLexer.T_MC_LT.singleton,EfiSymbolicsLexer.T_LT.singleton]),object_array([EfiSymbolicsLexer.T_MC_GT.singleton,EfiSymbolicsLexer.T_GT.singleton]),object_array([EfiSymbolicsLexer.T_MC_LTEQ.singleton,EfiSymbolicsLexer.T_LTEQ.singleton]))).Push4(object_array([EfiSymbolicsLexer.T_MC_GTEQ.singleton,EfiSymbolicsLexer.T_GTEQ.singleton]),object_array([EfiSymbolicsLexer.T_MC_NEQ.singleton,EfiSymbolicsLexer.T_NEQ.singleton]),object_array([EfiSymbolicsLexer.T_MC_EQ.singleton,EfiSymbolicsLexer.T_EQ.singleton]),object_array([EfiSymbolicsLexer.T_OP_FACTORIAL.singleton,EfiSymbolicsLexer.T_FACTORIAL.singleton]))).Push4(object_array([EfiSymbolicsLexer.T_OP_AND.singleton,EfiSymbolicsLexer.T_AND.singleton]),object_array([EfiSymbolicsLexer.T_OP_OR.singleton,EfiSymbolicsLexer.T_OR.singleton]),object_array([EfiSymbolicsLexer.T_OP_NOT.singleton,EfiSymbolicsLexer.T_NOT.singleton]),object_array([EfiSymbolicsLexer.T_OP_XOR.singleton,EfiSymbolicsLexer.T_XOR.singleton]))).AsList())
representation ParserLiteral = EfiSymbolicsParser.Literal;
representation LexerITok = EfiSymbolicsLexer.ITok;
representation Scope = utl_mgd.LabeledDictionary;
representation Writer = System.IO.TextWriter;
eGetIndent = eDoIndent (EfiSymbolicsEmitter.values.$$4t0_8ef2cec72)
emitNewline = eBind (eDoWriter ((EfiSymbolicsEmitter.values.write70).Call_1("\r\n"))) EfiSymbolicsEmitter.values.$$4tb_8ef07ac74
eIndentDown = eDoIndent (EfiSymbolicsEmitter.values.$$4sv_8ef2c2c94)
eIndentUp = eDoIndent (EfiSymbolicsEmitter.values.$$4su_8ef2b6c95)
no_loop_ = new EfiSymbolicsParser.Literal(new EfiSymbolicsLexer.Id("no-loop"))
rsum_ = new EfiSymbolicsParser.Literal(new EfiSymbolicsLexer.Id("op_rangesum"))
matrow_ = new EfiSymbolicsParser.Literal(new EfiSymbolicsLexer.Id("op_matrow"))
matcol_ = new EfiSymbolicsParser.Literal(new EfiSymbolicsLexer.Id("op_matcol"))
subs_ = new EfiSymbolicsParser.Literal(new EfiSymbolicsLexer.Id("subscript"))
emitInt = EfiSymbolicsEmitter.values.$$58t_88c7a5499
useUnicodeIdentifiers = MplPrelude.values.not(EfiSymbolicsMacros.values.bool_from_registry("AvoidUnicodeIdentifiers", null))
str_dirac = EfiSymbolicsMap.values.unmangle_hex("hex_6D635FCE94")
str_xin = EfiSymbolicsMap.values.unmangle_hex("hex_6D635FE28888")
str_integers = EfiSymbolicsMap.values.unmangle_hex("hex_6D635FE284A4")
basic_set_labels = EfiSymbolicsLabels.values.make_labels(new Mpl.Run.Cons(EfiSymbolicsLabels.CONSTANT.singleton, null), null)
doublestruck_Z = new EfiSymbolicsLexer.LabeledId(str_integers, basic_set_labels)
str_reals = EfiSymbolicsMap.values.unmangle_hex("hex_6D635FE2849D")
doublestruck_R = new EfiSymbolicsLexer.LabeledId(str_reals, basic_set_labels)
str_rationals = EfiSymbolicsMap.values.unmangle_hex("hex_6D635FE2849A")
doublestruck_Q = new EfiSymbolicsLexer.LabeledId(str_rationals, basic_set_labels)
str_complexes = EfiSymbolicsMap.values.unmangle_hex("hex_6D635FE28482")
doublestruck_C = new EfiSymbolicsLexer.LabeledId(str_complexes, basic_set_labels)
eSpace = emitString " "
ePopScope = eBind (eDoScopes(EfiSymbolicsEmitter.values.tail117)) EfiSymbolicsEmitter.values.$$4t9_8ef062c118
useMath50 = EfiSymbolicsMacros.values.bool_from_registry("UseMath50", null)
eGetSchema = case useMath50 of null -> eDoSchema(EfiSymbolicsEmitter.values.$$4t2_8ef2e6c123) | _ -> eDoSchema(EfiSymbolicsEmitter.values.$$4t1_8ef2dac122)
id_hold = new EfiSymbolicsParser.Literal(new EfiSymbolicsLexer.Id("hold"))
field $$4st_8ef2aac0
static $$4st_8ef2aac0 : System.Delegate = delegate $$4st_8ef2aac
field $$4ss_8ef29ec1
static $$4ss_8ef29ec1 : System.Delegate = delegate $$4ss_8ef29ec
field $$4sr_8ef292c2
static $$4sr_8ef292c2 : System.Delegate = delegate $$4sr_8ef292c
field any3
static any3 : Mpl.Object = delegate MplPrelude.values.any
field scope_contains4
static scope_contains4 : Mpl.Object = delegate EfiSymbolicsEmitter.values.scope_contains
field $$4t5_8ef032c5
static $$4t5_8ef032c5 : Mpl.Object = delegate $$4t5_8ef032c
field $$4t6_8ef03ec6
static $$4t6_8ef03ec6 : System.Delegate = delegate $$4t6_8ef03ec
field $$4uq_8f47b2c7
static $$4uq_8f47b2c7 : System.Delegate = delegate $$4uq_8f47b2c
field $$4up_8f47a6c8
static $$4up_8f47a6c8 : System.Delegate = delegate $$4up_8f47a6c
field $_pe_map_matrix_8e1605c9
static $_pe_map_matrix_8e1605c9 : System.Delegate = delegate $_pe_map_matrix_8e1605c
field $$4v1_8f4806c10
static $$4v1_8f4806c10 : System.Delegate = delegate $$4v1_8f4806c
field $$4uu_8f47e2c11
static $$4uu_8f47e2c11 : System.Delegate = delegate $$4uu_8f47e2c
field $$4ut_8f47d6c12
static $$4ut_8f47d6c12 : System.Delegate = delegate $$4ut_8f47d6c
field $$5fd_8e142fc13
static $$5fd_8e142fc13 : Mpl.Object = delegate $$5fd_8e142fc
field $$5ft_8e1511414
static $$5ft_8e1511414 : Mpl.Object = delegate $$5ft_8e15114
field $$5gd_8e16f6415
static $$5gd_8e16f6415 : Mpl.Object = delegate $$5gd_8e16f64
field $$4vi_8f4b9cc16
static $$4vi_8f4b9cc16 : System.Delegate = delegate $$4vi_8f4b9cc
field $$4vh_8f4b90c17
static $$4vh_8f4b90c17 : System.Delegate = delegate $$4vh_8f4b90c
field $$5gt_8ddabb418
static $$5gt_8ddabb418 : Mpl.Object = delegate $$5gt_8ddabb4
field $$4vl_8f4bc0c19
static $$4vl_8f4bc0c19 : System.Delegate = delegate $$4vl_8f4bc0c
field $$4vk_8f4bb4c20
static $$4vk_8f4bb4c20 : System.Delegate = delegate $$4vk_8f4bb4c
field $$4vj_8f4ba8c21
static $$4vj_8f4ba8c21 : System.Delegate = delegate $$4vj_8f4ba8c
field $$5hd_8de2a2422
static $$5hd_8de2a2422 : Mpl.Object = delegate $$5hd_8de2a24
field $$5ht_8de485c23
static $$5ht_8de485c23 : Mpl.Object = delegate $$5ht_8de485c
field $$4vn_8f4bd8c24
static $$4vn_8f4bd8c24 : System.Delegate = delegate $$4vn_8f4bd8c
field $$4vm_8f4bccc25
static $$4vm_8f4bccc25 : System.Delegate = delegate $$4vm_8f4bccc
field $$4v0_8f47fac26
static $$4v0_8f47fac26 : System.Delegate = delegate $$4v0_8f47fac
field $$4uv_8f47eec27
static $$4uv_8f47eec27 : System.Delegate = delegate $$4uv_8f47eec
field _preemit28
static _preemit28 : Mpl.Object = delegate _preemit
field $$4v5_8f4448429
static $$4v5_8f4448429 : System.Delegate = delegate $$4v5_8f44484
field $$4v4_8f443c430
static $$4v4_8f443c430 : System.Delegate = delegate $$4v4_8f443c4
field $$4v3_8f442a431
static $$4v3_8f442a431 : System.Delegate = delegate $$4v3_8f442a4
field $$4v2_8f441e432
static $$4v2_8f441e432 : System.Delegate = delegate $$4v2_8f441e4
field _preemit_t54
static _preemit_t54 : Mpl.Object = delegate EfiSymbolicsEmitter.values._preemit_t
field $$5bt_8dfbec455
static $$5bt_8dfbec455 : System.Delegate = delegate $$5bt_8dfbec4
field $$5cd_8e01d1458
static $$5cd_8e01d1458 : System.Delegate = delegate $$5cd_8e01d14
field $$5ct_8e08b7c59
static $$5ct_8e08b7c59 : System.Delegate = delegate $$5ct_8e08b7c
field $$4vg_8f4b33c35
static $$4vg_8f4b33c35 : System.Delegate = delegate $$4vg_8f4b33c
field $$4v7_8f4481452
static $$4v7_8f4481452 : System.Delegate = delegate $$4v7_8f44814
field $$4vd_8f44d2438
static $$4vd_8f44d2438 : System.Delegate = delegate $$4vd_8f44d24
field $$4vc_8f44c6439
static $$4vc_8f44c6439 : System.Delegate = delegate $$4vc_8f44c64
field $$4vb_8f44ba440
static $$4vb_8f44ba440 : System.Delegate = delegate $$4vb_8f44ba4
field $$4u8_8ef863c106
static $$4u8_8ef863c106 : System.Delegate = delegate $$4u8_8ef863c
field $$4td_8ef098c75
static $$4td_8ef098c75 : System.Delegate = delegate $$4td_8ef098c
field $$4te_8ef0a4c69
static $$4te_8ef0a4c69 : System.Delegate = delegate $$4te_8ef0a4c
field $$4tf_8ef0b0c68
static $$4tf_8ef0b0c68 : System.Delegate = delegate $$4tf_8ef0b0c
field $$4tg_8ef0bcc67
static $$4tg_8ef0bcc67 : System.Delegate = delegate $$4tg_8ef0bcc
field eTwo156
static eTwo156 : Mpl.Object = delegate EfiSymbolicsEmitter.values.eTwo
field $$4t3_8ef2f2c76
static $$4t3_8ef2f2c76 : System.Delegate = delegate $$4t3_8ef2f2c
field $$4th_8ef0c8c78
static $$4th_8ef0c8c78 : System.Delegate = delegate $$4th_8ef0c8c
field $$4ti_8ef0d4c77
static $$4ti_8ef0d4c77 : System.Delegate = delegate $$4ti_8ef0d4c
field $$4tn_8ef413c81
static $$4tn_8ef413c81 : System.Delegate = delegate $$4tn_8ef413c
field $$4to_8ef41fc80
static $$4to_8ef41fc80 : Mpl.Object = delegate $$4to_8ef41fc
field $$4tp_8ef42bc79
static $$4tp_8ef42bc79 : Mpl.Object = delegate $$4tp_8ef42bc
field $$4tj_8ef0e0c93
static $$4tj_8ef0e0c93 : System.Delegate = delegate $$4tj_8ef0e0c
field $$4tk_8ef0ecc92
static $$4tk_8ef0ecc92 : System.Delegate = delegate $$4tk_8ef0ecc
field $$4tl_8ef0f8c91
static $$4tl_8ef0f8c91 : Mpl.Object = delegate $$4tl_8ef0f8c
field $$4tm_8ef104c89
static $$4tm_8ef104c89 : Mpl.Object = delegate $$4tm_8ef104c
field $$4tq_8ef437c88
static $$4tq_8ef437c88 : System.Delegate = delegate $$4tq_8ef437c
field $$4tr_8ef443c87
static $$4tr_8ef443c87 : System.Delegate = delegate $$4tr_8ef443c
field $$4ts_8ef44fc86
static $$4ts_8ef44fc86 : System.Delegate = delegate $$4ts_8ef44fc
field $$4tt_8ef45bc85
static $$4tt_8ef45bc85 : Mpl.Object = delegate $$4tt_8ef45bc
field $$4tu_8ef467c84
static $$4tu_8ef467c84 : System.Delegate = delegate $$4tu_8ef467c
field $$4tv_8ef473c83
static $$4tv_8ef473c83 : Mpl.Object = delegate $$4tv_8ef473c
field $$4u0_8ef47fc82
static $$4u0_8ef47fc82 : System.Delegate = delegate $$4u0_8ef47fc
field emitAttr90
static emitAttr90 : Mpl.Object = delegate EfiSymbolicsEmitter.values.emitAttr
field $$4u1_8ef48bc104
static $$4u1_8ef48bc104 : System.Delegate = delegate $$4u1_8ef48bc
field $$4u2_8ef497c103
static $$4u2_8ef497c103 : System.Delegate = delegate $$4u2_8ef497c
field $$4u3_8ef4a3c102
static $$4u3_8ef4a3c102 : Mpl.Object = delegate $$4u3_8ef4a3c
field $$4u4_8ef4afc101
static $$4u4_8ef4afc101 : Mpl.Object = delegate $$4u4_8ef4afc
field $$57t_88bfdc4108
static $$57t_88bfdc4108 : Mpl.Object = delegate $$57t_88bfdc4
field $$58d_88c3c04109
static $$58d_88c3c04109 : Mpl.Object = delegate $$58d_88c3c04
field $emit_mangled_8dfd358110
static $emit_mangled_8dfd358110 : Mpl.Object = delegate $emit_mangled_8dfd358
field $$4um_8f4773c111
static $$4um_8f4773c111 : System.Delegate = delegate $$4um_8f4773c
field $$4ul_8f4767c113
static $$4ul_8f4767c113 : System.Delegate = delegate $$4ul_8f4767c
field $$4un_8f477fc114
static $$4un_8f477fc114 : System.Delegate = delegate $$4un_8f477fc
field $$4uk_8f475bc115
static $$4uk_8f475bc115 : System.Delegate = delegate $$4uk_8f475bc
field $$4ug_8f46524142
static $$4ug_8f46524142 : System.Delegate = delegate $$4ug_8f46524
field $$4uh_8f46704143
static $$4uh_8f46704143 : System.Delegate = delegate $$4uh_8f46704
field $$4ui_8f440ac144
static $$4ui_8f440ac144 : System.Delegate = delegate $$4ui_8f440ac
field $$4us_8f47cac154
static $$4us_8f47cac154 : System.Delegate = delegate $$4us_8f47cac
field $$4ur_8f47bec155
static $$4ur_8f47bec155 : System.Delegate = delegate $$4ur_8f47bec
field identity66
static identity66 : Mpl.Object = delegate Mpl.Run.Primitive.identity
field $$4t4_8ef2fec121
static $$4t4_8ef2fec121 : System.Delegate = delegate $$4t4_8ef2fec
epusher operation = let saved = operation in Mpl.Run.Function.closure $$4st_8ef2aac0 saved 2
$$4st_8ef2aac :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4st_8ef2aac operation captures = new Mpl.Run.Cons(operation, captures)
$$4t5_8ef032c :: Mpl.Object->Mpl.Object;
$$4t5_8ef032c value = value
$$4t6_8ef03ec :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4t6_8ef03ec scope name = tail eempty (any3.Call_2(scope_contains4.Call_1(scope), name))
pe_return value = let saved : Mpl.Object = value in Mpl.Run.Function.closure $$4uq_8f47b2c7 saved 2
$$4uq_8f47b2c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4uq_8f47b2c value pair = let pair_array : Mpl.ObjectArray = pair in object_array([pair_array[0], new Mpl.Run.Cons(value, pair_array[1])])
$$5bd_8df808c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$5bd_8df808c function argument = let saved : Mpl.Object = function in tail pe_return (saved.Call_1(argument))
$$5at_8df729c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$5at_8df729c function argument = let saved : Mpl.Object = function in tail pe_return (saved.Call_1(argument))
$$5ad_8df94bc :: Mpl.Object->Mpl.Object->Mpl.Object;
$$5ad_8df94bc function argument = let saved : Mpl.Object = function in tail pe_return (saved.Call_1(argument))
$$59t_88ca680 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$59t_88ca680 function argument = let saved : Mpl.Object = function in tail pe_return (saved.Call_1(argument))
$$59d_88c4858 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$59d_88c4858 function argument = let saved : Mpl.Object = function in tail pe_return (saved.Call_1(argument))
$$4us_8f47cac :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4ur_8f47bec :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4uh_8f46704 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4us_8f47cac function argument = let saved : Mpl.Object = function in tail pe_return (saved.Call_1(argument))
$$4ur_8f47bec function value = let saved : Mpl.Object = function in tail pe_bind value (Mpl.Run.Function.closure $$4us_8f47cac154 saved 2)
$$537_88e15a0 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$537_88e15a0 functions value = let first : Mpl.Object = functions[0] in tail first.Call_1((let second : Mpl.Object = functions[1] in second.Call_1(value)))
$$58t_88c7a54 :: Mpl.Object->Mpl.Object;
$$58t_88c7a54 value = tail emitString ((EfiSymbolicsMacros.values.int_to_str).Call_1(value))
$$57t_88bfdc4 :: Mpl.Object->Mpl.Object;
$$57t_88bfdc4 value = tail emitString (Efi.LabelUtils.MangleLabeledForMupad(value))
$$58d_88c3c04 :: Mpl.Object->Mpl.Object;
$$58d_88c3c04 value = tail emitString (Efi.LabelUtils.MangleLabeledForAxiom(value))
$emit_mangled_8dfd358 :: Mpl.Object->Mpl.Object;
$emit_mangled_8dfd358 format = case format of MuPad -> EfiSymbolicsEmitter.values.$$57t_88bfdc4108 | Axiom -> EfiSymbolicsEmitter.values.$$58d_88c3c04109 | _ -> match_failure
$$4um_8f4773c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4um_8f4773c captures ignored = tail ($emit_mangled_8dfd358110).Call_2(captures[1], EfiSymbolicsMap.values.hxraw(EfiSymbolicsMap.values.mangle_hex(captures[0])))
$$4ul_8f4767c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4ul_8f4767c captures value = let saved : Mpl.ObjectArray = object_array([value, captures[1]]) in tail eBind captures[0] (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$4um_8f4773c111 saved 2)
$$4uk_8f475bc :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4uk_8f475bc captures ignored = let values : Mpl.ObjectArray = object_array([captures[0], captures[2]]) in let labels : Mpl.Object = captures[1] in tail eBind (emit_seq_map (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$4ul_8f4767c113 values 2) ((EfiSymbolicsLabels.values.label_list).Call_1(captures[1]))) (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$4un_8f477fc114 labels 2)
$$4uj_8f474fc :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4uj_8f474fc captures ignored = let values : Mpl.ObjectArray = object_array([captures[0], captures[1], captures[2]]) in let prefix = case captures[2] of MuPad -> eempty null | Axiom -> emitString EfiSymbolicsLexer.values.lexer_labels_separator | _ -> match_failure in tail eBind prefix (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$4uk_8f475bc115 values 2)
$$54j_88eaeb4 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$54j_88eaeb4 function value = let saved : Mpl.Object = function in tail emit_sym (emit_quoted (saved.Call_1(value)))
$$4vf_8f4b27c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4vf_8f4b27c captures value = let saved : Mpl.Object = value in tail pe_bind (pe_map ((_preemit28).Call_1(captures[1])) captures[0]) (Mpl.Run.Function.closure $$4vg_8f4b33c35 saved 2)
$$4ui_8f440ac :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4ui_8f440ac pieces schema = if MplPrelude.values.==(schema, 40) != null then tail emitPiecewiseXMLClassic pieces else tail emitPiecewiseXMLPrime pieces
$$4ug_8f46524 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4ug_8f46524 captures format = if MplPrelude.values.==(format, 40) != null then tail emitTagged "ml:bounds" null (emitExprSeq EfiSymbolicsLexer.XML.singleton (new Mpl.Run.Cons(captures[0], new Mpl.Run.Cons(captures[1], null)))) else tail eTwo (emitTagged "ml:lowerBound" null (emitExpr EfiSymbolicsLexer.XML.singleton captures[0])) (emitTaggedBreaking "ml:upperBound" null (emitExpr EfiSymbolicsLexer.XML.singleton captures[1]))
$check1_8cafccc :: Mpl.Object->Mpl.Object->Mpl.Object;
$check1_8cafccc text prefix = let prefix_length : Mpl.Object = (prefix as System.String).Length in if MplPrelude.values.>((text as System.String).Length, prefix_length) != null then tail EfiSymbolicsLexer.values.stringEqual(EfiSymbolicsLexer.values.substr(text, 0, prefix_length), prefix) else null
$check_mangled_8cae94c :: Mpl.Object->Mpl.Object;
$check_mangled_8cae94c text = let mangled : Mpl.Object = EfiSymbolicsMap.values.mangle_hex(text) in if $check1_8cafccc(mangled, "mc_") != null then Mpl.Run.True.singleton else tail $check1_8cafccc(mangled, "hex_")
$$4ua_8efb324 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4ua_8efb324 function values = let values_array : Mpl.ObjectArray = values in object_array([function.Call_1(values_array[0]), function.Call_1(values_array[1])])
EfiSymbolicsParser.App44 :: Mpl.Object->Mpl.Object->Mpl.Object;
EfiSymbolicsParser.App44 head arguments = new EfiSymbolicsParser.App(head, arguments)
$$4vc_8f44c64 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4vc_8f44c64 captures value = let saved : Mpl.ObjectArray = object_array([value, captures[0], captures[1], captures[2]]) in tail pe_bind (_preemit captures[3] (new EfiSymbolicsParser.SLam(new Mpl.Run.Cons(captures[5], null), captures[4]))) (Mpl.Run.Function.closure $$4vd_8f44d2438 saved 2)
$$4vb_8f44ba4 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4vb_8f44ba4 captures value = let saved : Mpl.ObjectArray = object_array([value, captures[0], captures[1], captures[2], captures[3], captures[5]]) in tail pe_bind (_preemit captures[2] captures[4]) (Mpl.Run.Function.closure $$4vc_8f44c6439 saved 2)
$$5ed_8e0c654 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$5ed_8e0c654 format expressions = case expressions of null -> match_failure | Cons first -> case first.Field2 of null -> match_failure | Cons second -> case second.Field2 of Cons _ -> match_failure | null -> let result : Mpl.Object = case destructure_uminus(second.Field1) of null -> minus(format, first.Field1, second.Field1) | Just inner -> plus(format, first.Field1, inner) in tail pe_return result
$$5dt_8e067e8 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$5dt_8e067e8 format expressions = case expressions of null -> match_failure | Cons first -> case first.Field2 of null -> match_failure | Cons second -> case second.Field2 of Cons _ -> match_failure | null -> let result : Mpl.Object = case destructure_uminus(second.Field1) of null -> plus(format, first.Field1, second.Field1) | Just inner -> minus(format, first.Field1, inner) in tail pe_return result
$$5ct_8e08b7c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$5ct_8e08b7c format expressions = case expressions of null -> match_failure | Cons first -> case first.Field2 of null -> match_failure | Cons second -> case second.Field2 of Cons _ -> match_failure | null -> let second_unary : Mpl.Object = destructure_uminus(second.Field1) in let result : Mpl.Object = case destructure_uminus(first.Field1) of null -> case second_unary of null -> minus(format, first.Field1, second.Field1) | Just second_inner -> plus(format, first.Field1, second_inner) | Just first_inner -> case second_unary of null -> uminus(format, plus(format, first_inner, second.Field1)) | Just second_inner -> minus(format, second_inner, first_inner) in tail pe_return result
$$5et_8e104b0 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$5et_8e104b0 variable expression = let result : Mpl.Object = case destructure_uminus(expression) of null -> uminus(variable, expression) | Just inner -> inner in tail pe_return result
$$5dd_8e059a0 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$5dd_8e059a0 variable expression = let result : Mpl.Object = case destructure_uminus(expression) of null -> expression | Just inner -> uminus(variable, new EfiSymbolicsParser.Parens(inner)) in tail pe_return result
pe_lift function = let saved : Mpl.Object = function in Mpl.Run.Function.closure $$4ur_8f47bec155 saved 2
pe_bind function value = let saved_function : Mpl.Object = function in let captures : Mpl.ObjectArray = object_array([value,saved_function]) in Mpl.Run.Function.closure $$4up_8f47a6c8 captures 2
$$4up_8f47a6c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4up_8f47a6c captures value = let saved_value : Mpl.ObjectArray = value in let function : Mpl.Object = captures[1] in tail function.Call_1(object_array([new Mpl.Run.Cons(captures[0], saved_value[0]), saved_value[1]]))
pe_map function list = case list of null -> tail pe_return null | Cons pair -> let captures : Mpl.ObjectArray = object_array([pair.Field2,function]) in let saved_function : Mpl.Object = function in tail pe_bind (saved_function.Call_1(pair.Field1)) (Mpl.Run.Function.closure $$4ut_8f47d6c12 captures 2)
$$4ut_8f47d6c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4ut_8f47d6c captures value = let saved_value : Mpl.Object = value in tail pe_bind (pe_map captures[1] captures[0]) (Mpl.Run.Function.closure $$4uu_8f47e2c11 saved_value 2)
$$4uu_8f47e2c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4uu_8f47e2c value rest = tail pe_return (new Mpl.Run.Cons(value, rest))
pe_mapExpr function expression = case expression of EfiSymbolicsParser.Seq sequence -> tail_direct pe_bind (pe_map function sequence.Field1) $$5fd_8e142fc13 | EfiSymbolicsParser.Parens parens -> let saved_function : Mpl.Object = function in tail_direct pe_bind (saved_function.Call_1(parens.Field1)) $$5ft_8e1511414 | EfiSymbolicsParser.SMat matrix -> tail_direct pe_bind (pe_map_matrix function matrix.Field1) $$5gd_8e16f6415 | EfiSymbolicsParser.App(appFunction, appArguments) -> let captures : Mpl.ObjectArray = object_array([appArguments,function]) in let saved_function : Mpl.Object = function in tail_direct pe_bind (saved_function.Call_1(appFunction)) (Mpl.Run.Function.closure $$4vh_8f4b90c17 captures 2) | EfiSymbolicsParser.SList list -> tail_direct pe_bind (pe_map function list.Field1) $$5gt_8ddabb418 | EfiSymbolicsParser.SPiecewise piecewise -> let saved_function : Mpl.Object = function in tail_direct pe_bind (pe_map (Mpl.Run.Function.closure $$4vj_8f4ba8c21 saved_function 2) piecewise.Field1) $$5hd_8de2a2422 | EfiSymbolicsParser.Progn progn -> tail_direct pe_bind (pe_map function progn.Field1) $$5ht_8de485c23 | EfiSymbolicsParser.SVec(vectorFunction, vectorArguments) -> let captures : Mpl.ObjectArray = object_array([vectorArguments,function]) in let saved_function : Mpl.Object = function in tail_direct pe_bind (saved_function.Call_1(vectorFunction)) (Mpl.Run.Function.closure $$4vm_8f4bccc25 captures 2) | _ -> match_failure
$$4vd_8f44d24 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4vd_8f44d24 captures value = tail pe_return (new EfiSymbolicsParser.App(new EfiSymbolicsParser.Literal(EfiSymbolicsLexer.T_MC_INTEGRAL.singleton), new Mpl.Run.Cons(captures[2], new Mpl.Run.Cons(value, new Mpl.Run.Cons(captures[1], new Mpl.Run.Cons(captures[0], new Mpl.Run.Cons(captures[3], null)))))))
$$4ve_8f44e74 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4ve_8f44e74 function variable = tail pe_return (new EfiSymbolicsParser.App(new EfiSymbolicsParser.Literal(EfiSymbolicsLexer.T_MC_INDEF_INTEGRAL.singleton), new Mpl.Run.Cons(variable, new Mpl.Run.Cons(function, null))))
$z1mj__89bd3dc :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$z1mj__89bd3dc captures ignored = let variable = gensymFor captures[0] "mc_q" in new EfiSymbolicsParser.App(new EfiSymbolicsParser.Literal(EfiSymbolicsLexer.T_DN.singleton), new Mpl.Run.Cons(new EfiSymbolicsParser.SLam(new Mpl.Run.Cons(variable, null), EfiSymbolicsParser.values.betaReduce(captures[1], variable, captures[0])), new Mpl.Run.Cons(iExpr(captures[2]), new Mpl.Run.Cons(captures[1], null))))
$z28l__8ba5b74 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$z28l__8ba5b74 captures ignored = new Mpl.Run.Cons(emitLam(EfiSymbolicsLexer.XML.singleton, new Mpl.Run.Cons(captures[0], null), captures[1]), null)
$$4uf_8f46284 :: Mpl.Object->Mpl.Object;
$$4uf_8f46284 captures = let values : Mpl.ObjectArray = captures in tail emitParenthesized(eThree(emitExpr(EfiSymbolicsLexer.RL.singleton, values[0]), emitString(" "), emitExpr(EfiSymbolicsLexer.RL.singleton, values[1])))
$unboxed_88dc9a8 :: Mpl.Object->Mpl.Object;
$unboxed_88dc9a8 expression = new EfiSymbolicsParser.App(new EfiSymbolicsParser.Literal(new EfiSymbolicsLexer.Id("unboxed")), new Mpl.Run.Cons(new EfiSymbolicsParser.Literal(expression), null))
$$4ub_8efb4a4 :: Mpl.Object->Mpl.Object;
$$4ub_8efb4a4 value = if $is_prefix_8a00564("mc_", value) != null then Mpl.Run.True.singleton else tail $is_prefix_8a00564("hex_", value)
$$4ue_8efd07c :: Mpl.Object->Mpl.Object;
$$4ue_8efd07c captures = let values : Mpl.ObjectArray = captures in tail eTwo (emitTagged "ml:localDefine" null (emitExprSeq EfiSymbolicsLexer.XML.singleton (new Mpl.Run.Cons(values[0], new Mpl.Run.Cons(values[1], null)))) ) EfiSymbolicsEmitter.values.emitNewline
$$5fd_8e142fc :: Mpl.Object->Mpl.Object;
$$5fd_8e142fc value = tail pe_return (new EfiSymbolicsParser.Seq(value))
$$5ft_8e15114 :: Mpl.Object->Mpl.Object;
$$5ft_8e15114 value = tail pe_return (new EfiSymbolicsParser.Parens(value))
$$5gd_8e16f64 :: Mpl.Object->Mpl.Object;
$$5gd_8e16f64 value = tail pe_return (new EfiSymbolicsParser.SMat(value))
$$4vh_8f4b90c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4vh_8f4b90c captures value = let saved_value : Mpl.Object = value in tail pe_bind (pe_map captures[1] captures[0]) (Mpl.Run.Function.closure $$4vi_8f4b9cc16 saved_value 2)
$$4vi_8f4b9cc :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4vi_8f4b9cc function argument = tail pe_return (new EfiSymbolicsParser.App(function, argument))
$$5gt_8ddabb4 :: Mpl.Object->Mpl.Object;
$$5gt_8ddabb4 value = tail pe_return (new EfiSymbolicsParser.SList(value))
$$4vj_8f4ba8c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4vj_8f4ba8c function pair = let pair_array : Mpl.ObjectArray = pair in let captures : Mpl.ObjectArray = object_array([pair_array[1],function]) in let saved_function : Mpl.Object = function in tail pe_bind (saved_function.Call_1(pair_array[0])) (Mpl.Run.Function.closure $$4vk_8f4bb4c20 captures 2)
$$4vk_8f4bb4c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4vk_8f4bb4c captures value = let saved_value : Mpl.Object = value in let saved_function : Mpl.Object = captures[1] in tail pe_bind (saved_function.Call_1(captures[0])) (Mpl.Run.Function.closure $$4vl_8f4bc0c19 saved_value 2)
$$4vl_8f4bc0c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4vl_8f4bc0c first second = tail pe_return (object_array([first,second]))
$$5hd_8de2a24 :: Mpl.Object->Mpl.Object;
$$5hd_8de2a24 value = tail pe_return (new EfiSymbolicsParser.SPiecewise(value))
$$5ht_8de485c :: Mpl.Object->Mpl.Object;
$$5ht_8de485c value = tail pe_return (new EfiSymbolicsParser.Progn(value))
$$4vm_8f4bccc :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4vm_8f4bccc captures value = let saved_value : Mpl.Object = value in tail pe_bind (pe_map captures[1] captures[0]) (Mpl.Run.Function.closure $$4vn_8f4bd8c24 saved_value 2)
$$4vn_8f4bd8c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4vn_8f4bd8c value rest = tail pe_return (new EfiSymbolicsParser.SVec(value,rest))
pe_map_matrix function matrix = let fixed : Mpl.Object = ((McdRun.values.as_matrix matrix) as Mcd.MatVal).Fix() in let cols : Mpl.I4 = (fixed as Mcd.MatVal).get_Cols() in let rows : Mpl.I4 = (fixed as Mcd.MatVal).get_Rows() in let dimensions : Mpl.ObjectArray = object_array([cols,fixed,rows]) in tail $_pe_map_matrix_8e1605c dimensions function 0 0 null
$_pe_map_matrix_8e1605c :: Mpl.ObjectArray->Mpl.Object->Mpl.I4->Mpl.I4->Mpl.Object->Mpl.Object;
$_pe_map_matrix_8e1605c dimensions function row column accumulated = if column ==. (dimensions[0] as Mpl.I4) then tail pe_return (McdRun.values.init_array' (dimensions[2] as Mpl.I4) (dimensions[0] as Mpl.I4) ((MplPrelude.values.reverse).Call_1(accumulated))) else if row ==. (dimensions[2] as Mpl.I4) then tail $_pe_map_matrix_8e1605c dimensions function 0 (column +. 1) accumulated else let captures : Mpl.ObjectArray = object_array([function,row,column,accumulated,Mpl.Run.Function.closure $_pe_map_matrix_8e1605c9 dimensions 5]) in let saved_function : Mpl.Object = function in tail pe_bind (saved_function.Call_1(((dimensions[1] as Mcd.MatVal).mcd_get_2(row as Mpl.U4,column as Mpl.U4)))) (Mpl.Run.Function.closure $$4v1_8f4806c10 captures 2)
$$4v1_8f4806c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4v1_8f4806c captures value = tail (captures[4]).Call_4(captures[0], ((captures[1] as Mpl.I4) +. 1), (captures[2] as Mpl.I4), (new Mpl.Run.Cons(value, captures[3]) as Mpl.Object))
pe_seq list = case list of null -> tail pe_return null | Cons pair -> let rest = pair.Field2 in tail pe_bind pair.Field1 (Mpl.Run.Function.closure $$4uv_8f47eec27 rest 2)
$$4uv_8f47eec :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4uv_8f47eec values rest = let saved_rest : Mpl.Object = rest in tail pe_bind (pe_seq values) (Mpl.Run.Function.closure $$4v0_8f47fac26 saved_rest 2)
$$4v0_8f47fac :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4v0_8f47fac value rest = tail pe_return (new Mpl.Run.Cons(value, rest))
-- [MirrorBlocked] Release MethodAudit still diverges for this nested match: Mathcad's shared path prepares the $$4v4 closure and recursively calls _preemit before the common pe_bind tail call, while current compiler lowering emits the pe_bind join at method entry. The case target count matches (688); the source-level match and shared-tail variants tried do not reproduce this setup/closure factoring. The module .cctor also awaits the helper closure produced by Mathcad's lowering.
_preemit format expression = case expression of
    EfiSymbolicsParser.Literal literal -> case literal.Field1 of
        EfiSymbolicsLexer.T_UMINUS -> tail preemitXApp format (new EfiSymbolicsParser.Literal(EfiSymbolicsLexer.T_UMINUS.singleton)) (new Mpl.Run.Cons(new EfiSymbolicsParser.Literal(EfiSymbolicsLexer.T_INFINITY.singleton), null))
        | _ -> tail pe_return (new EfiSymbolicsParser.Literal(omaptok format literal.Field1))
    | EfiSymbolicsParser.SLam(lambda_parameters, lambda_body) -> let captures : Mpl.ObjectArray = object_array([format,lambda_body]) in let preemit_function : Mpl.Object = _preemit28 in tail pe_bind (pe_map (preemit_function.Call_1(format)) lambda_parameters) (Mpl.Run.Function.closure $$4v2_8f441e432 captures 2)
    | EfiSymbolicsParser.NLam(lambda_function, lambda_variables) -> try tail _preemit format (new EfiSymbolicsParser.SLam(lambda_variables, lambda_function.Call_1(lambda_variables))) catch Exception error -> tail pe_return (new EfiSymbolicsParser.NLam(lambda_function, lambda_variables))
    | EfiSymbolicsParser.App application -> case application.Field1 of
        EfiSymbolicsParser.NLam(lambda_function, lambda_variables) -> let argument_count = MplPrelude.values.length(application.Field2) in let variable_count = MplPrelude.values.length(lambda_variables) in if MplPrelude.values.==(variable_count, argument_count) != null then tail _preemit format (lambda_function.Call_1(application.Field2)) else if MplPrelude.values.>(variable_count, argument_count) != null then let remaining_variables = MplPrelude.values.drop(argument_count, lambda_variables) in tail _preemit format (new EfiSymbolicsParser.SLam(remaining_variables, lambda_function.Call_1(MplPrelude.values.++(application.Field2, remaining_variables)))) else tail Mpl.Run.AppException.Raise(EfiSymbolicsMacros.values.strcat_l(new Mpl.Run.Cons("too_many_arguments\t", new Mpl.Run.Cons((EfiSymbolicsMacros.values.int_to_str).Call_1(variable_count), new Mpl.Run.Cons("\t", new Mpl.Run.Cons((EfiSymbolicsMacros.values.int_to_str).Call_1(argument_count), null))))))
        | EfiSymbolicsParser.Literal function_literal -> case function_literal.Field1 of
            T_OP_ADD -> case application.Field2 of
                Cons arguments -> case format of
                    XML -> tail _preemit EfiSymbolicsLexer.XML.singleton (new EfiSymbolicsParser.App(arguments.Field1, arguments.Field2))
                    | Axiom | MuPad | Mathcad -> let captures : Mpl.ObjectArray = object_array([format,application.Field2]) in tail pe_bind (_preemit format application.Field1) (Mpl.Run.Function.closure $$4v4_8f443c430 captures 2)
                    | _ -> tail preemitXApp EfiSymbolicsLexer.RL.singleton application.Field1 application.Field2
                | null -> case format of
                    XML -> tail preemitXApp EfiSymbolicsLexer.XML.singleton application.Field1 application.Field2
                    | Axiom | MuPad | Mathcad -> let captures : Mpl.ObjectArray = object_array([format,application.Field2]) in tail pe_bind (_preemit format application.Field1) (Mpl.Run.Function.closure $$4v4_8f443c430 captures 2)
                    | _ -> tail preemitXApp EfiSymbolicsLexer.RL.singleton application.Field1 application.Field2
                | _ -> case format of
                XML -> tail preemitXApp EfiSymbolicsLexer.XML.singleton application.Field1 application.Field2
                | Axiom | MuPad | Mathcad -> let captures : Mpl.ObjectArray = object_array([format,application.Field2]) in tail pe_bind (_preemit format application.Field1) (Mpl.Run.Function.closure $$4v4_8f443c430 captures 2)
                | _ -> tail preemitXApp EfiSymbolicsLexer.RL.singleton application.Field1 application.Field2
        | _ -> case format of
            XML -> tail preemitXApp EfiSymbolicsLexer.XML.singleton application.Field1 application.Field2
            | Axiom | MuPad | Mathcad -> let captures : Mpl.ObjectArray = object_array([format,application.Field2]) in tail pe_bind (_preemit format application.Field1) (Mpl.Run.Function.closure $$4v4_8f443c430 captures 2)
            | _ -> tail preemitXApp EfiSymbolicsLexer.RL.singleton application.Field1 application.Field2
    | _ -> let preemit_function : Mpl.Object = _preemit28 in if EfiSymbolicsParser.values.maps(expression) != null then tail pe_mapExpr (preemit_function.Call_1(format)) expression else tail pe_return expression
$$4v2_8f441e4 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4v2_8f441e4 captures value = let saved_value : Mpl.Object = value in tail pe_bind (_preemit captures[0] captures[1]) (Mpl.Run.Function.closure $$4v3_8f442a431 saved_value 2)
$$4v3_8f442a4 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4v3_8f442a4 variables body = tail pe_return (new EfiSymbolicsParser.SLam(variables, body))
$$4v4_8f443c4 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4v4_8f443c4 captures value = let saved_value : Mpl.Object = value in tail pe_bind (pe_map ((_preemit28).Call_1(captures[0])) captures[1]) (Mpl.Run.Function.closure $$4v5_8f4448429 saved_value 2)
$$4v5_8f44484 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4v5_8f44484 function arguments = tail pe_return (new EfiSymbolicsParser.App(function, arguments))
eDoScopes transform = tail epusher (new OP_EM_DO_SCOPES(transform))
eempty value = tail epusher (new OP_EM_RETURN(value))
eDoSchema transform = tail epusher (new OP_EM_DO_SCHEMA(transform))
eDoIndent transform = tail epusher (new OP_EM_DO_INDENT(transform))
eDoCount transform = tail epusher (new OP_EM_DO_COUNT(transform))
eDoWriter transform = tail epusher (new OP_EM_DO_WRITER(transform))
runEmitter state = let working = state in case working.instructions of null -> state | Cons pair -> case pair.Field1 of OP_EM_BIND bind -> let bind_function = bind.Field1 in tail runEmitter (new EmitterState(bind_function.Call_2(head working.values, pair.Field2), working.values, working.writer, working.indent_level, working.token_count, working.schema, working.scopes)) | OP_EM_RETURN value -> tail runEmitter (new EmitterState(pair.Field2, new Mpl.Run.Cons(value, working.values), working.writer, working.indent_level, working.token_count, working.schema, working.scopes)) | OP_EM_DO_SCHEMA update -> let schema_function = update.Field1 in let schema_result = schema_function.Call_1(working.schema) in tail runEmitter (new EmitterState(pair.Field2, new Mpl.Run.Cons(schema_result, working.values), working.writer, working.indent_level, working.token_count, schema_result, working.scopes)) | OP_EM_DO_INDENT update -> let indent_function = update.Field1 in let indent_result = indent_function.Call_1(working.indent_level) in tail runEmitter (new EmitterState(pair.Field2, new Mpl.Run.Cons(indent_result, working.values), working.writer, indent_result, working.token_count, working.schema, working.scopes)) | OP_EM_DO_COUNT update -> let count_function = update.Field1 in let count_result = count_function.Call_1(working.token_count) in tail runEmitter (new EmitterState(pair.Field2, new Mpl.Run.Cons(count_result, working.values), working.writer, working.indent_level, count_result, working.schema, working.scopes)) | OP_EM_DO_WRITER update -> let writer_function = update.Field1 in let writer_result = writer_function.Call_1(working.writer) in tail runEmitter (new EmitterState(pair.Field2, new Mpl.Run.Cons(writer_result, working.values), writer_result, working.indent_level, working.token_count, working.schema, working.scopes)) | OP_EM_DO_SCOPES update -> let scopes_function = update.Field1 in let scopes_result = scopes_function.Call_1(working.scopes) in tail runEmitter (new EmitterState(pair.Field2, new Mpl.Run.Cons(scopes_result, working.values), working.writer, working.indent_level, working.token_count, working.schema, scopes_result)) | _ -> match_failure
parseMuPad text = tail (EfiSymbolicsParser.values.parseMuPadString).Call_1 text
parseMathcad text = tail (EfiSymbolicsParser.values.parseMathcadString).Call_1 text
dbg_print value = value
assureLambda value ignored = value
iExpr token = new ParserLiteral(new LexerITok(token))
scope_contains name scope = case scope.Contains1(name) of 0 -> null | _ -> Mpl.Run.True.singleton
make_scope scope = tail EfiSymbolicsEmitter.make_scope_s (MplPrelude.values.foldr EfiSymbolicsEmitter.values.$_make_scope_889319898 null scope)
scope_bound :: Mpl.Object->Mpl.Object;
scope_bound name = let saved_name : Mpl.Object = name in tail eBind (eDoScopes EfiSymbolicsEmitter.values.$$4t5_8ef032c5) (Mpl.Run.Function.closure $$4t6_8ef03ec6 saved_name 2)
efunc operation = let saved = operation in saved
$$4ss_8ef29ec :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4ss_8ef29ec captured value = let saved = captured in tail efunc (saved.Call_1(value))
$$4sr_8ef292c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4sr_8ef292c captures instructions = let continuation = captures[0] in let emitter = captures[1] in tail emitter.Call_1(new Mpl.Run.Cons(new OP_EM_BIND(Mpl.Run.Function.closure $$4ss_8ef29ec1 continuation 2), instructions))
eBind emitter continuation = let saved = emitter in let captures : Mpl.ObjectArray = object_array([continuation,saved]) in Mpl.Run.Function.closure $$4sr_8ef292c2 captures 2
$$4td_8ef098c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4td_8ef098c captured argument = captured
eTwo first second = let saved = second in tail eBind first (Mpl.Run.Function.closure $$4td_8ef098c75 saved 2)
eThree first second third = tail eTwo (eTwo first second) third
eFour first second third fourth = tail eTwo (eThree first second third) fourth
eWhen expected actual action = if mpl_bool(expected.Equals(actual)) then tail eTwo action (eempty null) else tail eempty null
$$4te_8ef0a4c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4te_8ef0a4c captures value = let after = captures[1] in tail eBind captures[0] (Mpl.Run.Function.closure $$4tf_8ef0b0c68 after 2)
$$4tf_8ef0b0c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4tf_8ef0b0c after value = let saved = value in tail eBind after (Mpl.Run.Function.closure $$4tg_8ef0bcc67 saved 2)
$$4tg_8ef0bcc :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4tg_8ef0bcc value ignored = tail eempty value
eBracketed before action after = let captures : Mpl.ObjectArray = object_array([action,after]) in tail eBind before (Mpl.Run.Function.closure $$4te_8ef0a4c69 captures 2)
eIndented emitter = tail eBracketed (eTwo EfiSymbolicsEmitter.values.eIndentUp EfiSymbolicsEmitter.values.emitNewline) emitter (eTwo EfiSymbolicsEmitter.values.eIndentDown EfiSymbolicsEmitter.values.emitNewline)
ePrefixed prefixes delimiter = tail emit_seq_map (eTwo156.Call_1(delimiter)) prefixes
$$4t3_8ef2f2c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4t3_8ef2f2c captures value = tail emit_seq_map captures[1] captures[0]
emit_seq_map function list = case list of null -> tail eempty null | Cons pair -> let captures : Mpl.ObjectArray = object_array([pair.Field2,function]) in let emitter : Mpl.Object = function in tail eBind (emitter.Call_1(pair.Field1)) (Mpl.Run.Function.closure $$4t3_8ef2f2c76 captures 2)
$$4th_8ef0c8c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4th_8ef0c8c captures value = let next : Mpl.ObjectArray = object_array([value,captures[0]]) in tail eBind captures[1] (Mpl.Run.Function.closure $$4ti_8ef0d4c77 next 2)
$$4ti_8ef0d4c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4ti_8ef0d4c captures delimiter = let emitter : Mpl.Object = captures[1] in tail emitter.Call_1(captures[0])
eDelimitedMap function list delimiter = case list of null -> tail eempty null | Cons pair -> let captures : Mpl.ObjectArray = object_array([function,delimiter]) in let emitter : Mpl.Object = function in tail eTwo (emitter.Call_1(pair.Field1)) (emit_seq_map (Mpl.Run.Function.closure $$4th_8ef0c8c78 captures 2) pair.Field2)
eDelimited list delimiter = tail eDelimitedMap identity66 list delimiter
delimiter format = case format of RL -> tail emitString " " | XML -> EfiSymbolicsEmitter.values.emitNewline | Axiom | MuPad | Mathcad -> tail emitString "," | _ -> match_failure
emitSequence format operations = tail eDelimited operations (delimiter format)
emitParenthesized action = tail eBracketed (emitString "(") action (emitString ")")
emitWrapped prefix action = tail emitParenthesized (eThree (emitString prefix) (emitString " ") action)
emitSquareBracketed action = tail eBracketed (emitString "[") action (emitString "]")
emitList format operations = case format of XML -> tail emitTagged "ml:sequence" null (emitSequence EfiSymbolicsLexer.XML.singleton operations) | Axiom | MuPad | Mathcad -> tail emitSquareBracketed (emitSequence format operations) | _ -> tail emitWrapped "list" (emitSequence EfiSymbolicsLexer.RL.singleton operations)
emitTagged tag attributes action = tail emitTaggedInl tag attributes (eIndented action)
emitTaggedBreaking tag attributes action = tail eTwo EfiSymbolicsEmitter.values.emitNewline (emitTagged tag attributes action)
emitTaggedInl tag attributes action = tail eBracketed (emitOpenTag tag attributes) action (emitCloseTag tag)
emitExprSeq format expressions = tail eDelimitedMap ((EfiSymbolicsEmitter.values.emitExpr125).Call_1(format)) expressions (delimiter format)
emitExprsDelimited format expressions separator = case format of Axiom | MuPad | RL | Mathcad -> tail eDelimited (MplPrelude.map ((EfiSymbolicsEmitter.values.emitExpr125).Call_1(format)) expressions) (emitString separator) | _ -> tail AppException.Raise "symbolics: XML emission error"
emit_quoted action = tail eTwo (emitString "'") action
$$4u6_8ef4e2c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4u6_8ef4e2c expression format = if format != null then tail emitExpr EfiSymbolicsLexer.Axiom.singleton expression else let rendered = emitExpr EfiSymbolicsLexer.Axiom.singleton expression in let output = case expression of EfiSymbolicsParser.Literal literal -> if EfiSymbolicsEmitter.values.$should_quote_88ddd44(literal.Field1) != null then emit_quoted rendered else rendered | _ -> rendered in tail emit_mv output
emitExprsDelimited_spec expression expressions separator = tail eThree (emit_quoted (emitExpr EfiSymbolicsLexer.Axiom.singleton expression)) (emitString separator) (eDelimited (MplPrelude.map ((EfiSymbolicsEmitter.values.emitExpr125).Call_1(EfiSymbolicsLexer.Axiom.singleton)) expressions) (emitString separator))
emitGenericFunctionCall_spec expression format arguments = tail eTwo (emitExpr EfiSymbolicsLexer.Axiom.singleton expression) (emitParenthesized (emitExprsDelimited_spec format arguments ","))
emitXMLLam expression = case expression of EfiSymbolicsParser.NLam(lambda_fn, variables) -> tail emitLam EfiSymbolicsLexer.XML.singleton variables (let saved_lambda : Mpl.Object = lambda_fn in saved_lambda.Call_1(variables)) | EfiSymbolicsParser.SLam(variables, body) -> tail emitLam EfiSymbolicsLexer.XML.singleton variables body | _ -> tail emitExpr EfiSymbolicsLexer.XML.singleton expression
stripParens expression = case expression of EfiSymbolicsParser.Parens(inner) -> inner | _ -> expression
emit_mv action = tail eBracketed (emitString "mv(") action (emitString ")")
emitToString emitter = tail emitToStringForClassic emitter
emitToStringForClassic emitter = tail emitToStringForAny 40 emitter
emitToStringForPrimeTwo emitter = tail emitToStringForAny 50 emitter
showOutput format text = tail showOutputForClassic format text
showOutputForClassic format text = tail showOutputForAny 40 format text
showOutputForPrimeTwo format text = tail showOutputForAny 50 format text
showXML text = tail showXMLForClassic text
showXMLForClassic text = tail showOutputForClassic EfiSymbolicsLexer.XML.singleton text
showXMLForPrimeTwo text = tail showOutputForPrimeTwo EfiSymbolicsLexer.XML.singleton text
showXMLForAny level text = tail showOutputForAny level EfiSymbolicsLexer.XML.singleton text
showMuPad text = tail showOutputForClassic EfiSymbolicsLexer.MuPad.singleton text
showRL text = tail showOutputForClassic EfiSymbolicsLexer.RL.singleton text
mcshowOutput format text = tail mcshowOutputForClassic format text
mcshowOutputForClassic format text = tail mcshowOutputForAny 40 format text
mcshowOutputForPrimeTwo format text = tail mcshowOutputForAny 50 format text
mcshowXML text = tail mcshowOutputForClassic EfiSymbolicsLexer.XML.singleton text
mcshowMuPad text = tail mcshowOutputForClassic EfiSymbolicsLexer.MuPad.singleton text
mcshowRL text = tail mcshowOutputForClassic EfiSymbolicsLexer.RL.singleton text
showAnyOutput input_format output_format text = tail showAnyOutputForClassic input_format output_format text
showAnyOutputForClassic input_format output_format text = tail showAnyOutputForAny 40 input_format output_format text
showAnyOutputForPrimeTwo input_format output_format text = tail showAnyOutputForAny 50 input_format output_format text
sshowAnyOutput format input_format text = tail sshowAnyOutputForClassic format input_format text
sshowAnyOutputForClassic format input_format text = tail sshowAnyOutputForAny 40 format input_format text
sshowAnyOutputForPrimeTwo format input_format text = tail sshowAnyOutputForAny 50 format input_format text
countForAny schema emitter = let state : EmitterState = emitAndGetState schema 0 emitter in state.token_count
countForClassic emitter = tail countForAny 40 emitter
countForPrimeTwo emitter = tail countForAny 50 emitter
exprSizeForAny schema expression = tail countForAny schema (emitExpression EfiSymbolicsLexer.XML.singleton expression)
exprSizeForClassic expression = tail countForClassic (emitExpression EfiSymbolicsLexer.XML.singleton expression)
exprSizeForPrimeTwo expression = tail countForPrimeTwo (emitExpression EfiSymbolicsLexer.XML.singleton expression)
exprSize expression = if EfiSymbolicsMacros.values.using_labels_in_symbolics 0 then tail exprSizeForPrimeTwo expression else tail exprSizeForClassic expression
emitToRL expression = tail emitToStringForClassic (emitExpression EfiSymbolicsLexer.RL.singleton expression)
showOutputForAny schema format text = try tail emitToStringForAny schema (emitExpression format (EfiSymbolicsParser.values.parseString format text)) catch Exception error -> tail AppException.Raise (EfiSymbolicsMacros.values.strcat_l (new Mpl.Run.Cons("error trying to show ", new Mpl.Run.Cons(text, null))))
-- [MirrorBlocked] Release MethodAudit first differs at #5: Quire's try block leaves to 18 while Mathcad leaves to 16; the exceptional path's local/leave layout remains different.
-- [MirrorBlocked] Release MethodAudit differs in Boolean result handling and exception-block control flow: Mathcad boxes Equals as True/null before the final test, while Mpl currently emits the Boolean branch directly.
checkOutput format expression expected = let output : Mpl.Object = try emitToStringForClassic (emitExpression format expression) catch Exception error -> tail AppException.Raise (EfiSymbolicsMacros.values.strcat_l (new Mpl.Run.Cons("error emitting ", new Mpl.Run.Cons(expression.ToString(), new Mpl.Run.Cons("; expected ", new Mpl.Run.Cons(expected, null)))))) in if output.Equals(expected) then null else tail AppException.Raise (EfiSymbolicsMacros.values.strcat_l (new Mpl.Run.Cons("output error: expected ", new Mpl.Run.Cons(expected, new Mpl.Run.Cons(", got ", new Mpl.Run.Cons(output, null))))))
showAnyOutputForAny schema input_format output_format text = try tail emitToStringForAny schema (emitExpression output_format (EfiSymbolicsParser.values.parseString input_format text)) catch Exception error -> tail AppException.Raise (EfiSymbolicsMacros.values.strcat_l (new Mpl.Run.Cons("error trying to show ", new Mpl.Run.Cons(text, null))))
mcshowOutputForAny schema format text = try tail emitToStringForAny schema (emitExpression format ((EfiSymbolicsParser.values.parseMathcadString).Call_1(text))) catch Exception error -> tail AppException.Raise (EfiSymbolicsMacros.values.strcat_l (new Mpl.Run.Cons("error trying to show ", new Mpl.Run.Cons(text, null))))
sshowAnyOutputForAny schema input_name output_name text = let output_format = findFormat output_name in let input_format = findFormat input_name in try tail emitToStringForAny schema (emitExpression output_format (EfiSymbolicsParser.values.parseString input_format text)) catch Exception error -> tail AppException.Raise (EfiSymbolicsMacros.values.strcat_l (new Mpl.Run.Cons("error trying to show ", new Mpl.Run.Cons(text, null))))
findFormat name = if EfiSymbolicsLexer.values.stringEqual name "Mathcad" then EfiSymbolicsLexer.Mathcad.singleton else if EfiSymbolicsLexer.values.stringEqual name "MuPad" then EfiSymbolicsLexer.MuPad.singleton else if EfiSymbolicsLexer.values.stringEqual name "RL" then EfiSymbolicsLexer.RL.singleton else if EfiSymbolicsLexer.values.stringEqual name "XML" then EfiSymbolicsLexer.XML.singleton else match_failure(name)
emitToStringForAny schema emitter = let state : EmitterState = emitAndGetState schema 1 emitter in case state.writer of Just writer -> tail writer.ToString() | null -> tail AppException.Raise "symbolics: emitter error"
emitCloseTag tag = let saved : Mpl.Object = tag in tail eBind (emitString "</") (Mpl.Run.Function.closure $$4tn_8ef413c81 saved 2)
$$4tn_8ef413c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4tn_8ef413c tag ignored = tail eBind (emitString tag) $$4to_8ef41fc80
$$4to_8ef41fc :: Mpl.Object->Mpl.Object;
$$4to_8ef41fc ignored = tail eBind (emitString ">") $$4tp_8ef42bc79
$$4tp_8ef42bc :: Mpl.Object->Mpl.Object;
$$4tp_8ef42bc ignored = tail eempty null
emitOpenTag tag attributes = let captures : Mpl.ObjectArray = object_array([tag,attributes]) in tail eBind (emitString "<") (Mpl.Run.Function.closure $$4tj_8ef0e0c93 captures 2)
$$4tj_8ef0e0c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4tj_8ef0e0c captures ignored = let saved_attributes = captures[1] in tail eBind (emitString captures[0]) (Mpl.Run.Function.closure $$4tk_8ef0ecc92 saved_attributes 2)
$$4tk_8ef0ecc :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4tk_8ef0ecc attributes ignored = tail eBind (emit_seq_map emitAttr90 attributes) $$4tl_8ef0f8c91
$$4tl_8ef0f8c :: Mpl.Object->Mpl.Object;
$$4tl_8ef0f8c ignored = tail eBind (emitString ">") $$4tm_8ef104c89
$$4tm_8ef104c :: Mpl.Object->Mpl.Object;
$$4tm_8ef104c ignored = tail eempty null
emitAttr attribute = let saved : Mpl.ObjectArray = attribute in let captures : Mpl.ObjectArray = object_array([saved[0],saved[1]]) in tail eBind (emitString " ") (Mpl.Run.Function.closure $$4tq_8ef437c88 captures 2)
$$4tq_8ef437c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4tq_8ef437c captures ignored = let saved_value = captures[1] in tail eBind (emitString captures[0]) (Mpl.Run.Function.closure $$4tr_8ef443c87 saved_value 2)
$$4tr_8ef443c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4tr_8ef443c value ignored = let saved_value : Mpl.Object = value in tail eBind (emitString "=") (Mpl.Run.Function.closure $$4ts_8ef44fc86 saved_value 2)
$$4ts_8ef44fc :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4ts_8ef44fc value ignored = tail eBind (emitQuoted (emitString value)) $$4tt_8ef45bc85
$$4tt_8ef45bc :: Mpl.Object->Mpl.Object;
$$4tt_8ef45bc ignored = tail eempty null
emitEmptyTag tag attributes = let captures : Mpl.ObjectArray = object_array([tag,attributes]) in tail eBind (emitString "<") (Mpl.Run.Function.closure $$4u1_8ef48bc104 captures 2)
$$4u1_8ef48bc :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4u1_8ef48bc captures ignored = let saved_attributes = captures[1] in tail eBind (emitString captures[0]) (Mpl.Run.Function.closure $$4u2_8ef497c103 saved_attributes 2)
$$4u2_8ef497c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4u2_8ef497c attributes ignored = tail eBind (emit_seq_map emitAttr90 attributes) $$4u3_8ef4a3c102
$$4u3_8ef4a3c :: Mpl.Object->Mpl.Object;
$$4u3_8ef4a3c ignored = tail eBind (emitString "/>") $$4u4_8ef4afc101
$$4u4_8ef4afc :: Mpl.Object->Mpl.Object;
$$4u4_8ef4afc ignored = tail eempty null
emitQuoted text = let saved : Mpl.Object = text in tail eBind (emitString "\"") (Mpl.Run.Function.closure $$4tu_8ef467c84 saved 2)
$$4tu_8ef467c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4tu_8ef467c value ignored = tail eBind value $$4tv_8ef473c83
$$4tv_8ef473c :: Mpl.Object->Mpl.Object;
$$4tv_8ef473c value = let saved : Mpl.Object = value in tail eBind (emitString "\"") (Mpl.Run.Function.closure $$4u0_8ef47fc82 saved 2)
$$4u0_8ef47fc :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4u0_8ef47fc value ignored = tail eempty value
$$4t4_8ef2fec :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4t4_8ef2fec captures value = tail emit_seq captures
emit_seq list = case list of null -> tail eempty null | Cons pair -> let rest = pair.Field2 in tail eBind pair.Field1 (Mpl.Run.Function.closure $$4t4_8ef2fec121 rest 2)
apptok format token arguments = new App(new Literal(omaptok format token), arguments)
t_parens format expression = let saved : Mpl.Object = format in tail pe_bind (_preemit_t format expression) (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$5dd_8e059a060 saved 2)
$$5bt_8dfbec4 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$5cd_8e01d14 :: Mpl.Object->Mpl.Object->Mpl.Object;
t_mult format operation expressions = case expressions of null -> match_failure | Cons first -> case first.Field2 of null -> match_failure | Cons second -> case second.Field2 of Cons _ -> match_failure | null -> let captures : Mpl.ObjectArray = object_array([format,operation]) in tail pe_bind (pe_map ((_preemit_t54).Call_1(format)) (new Mpl.Run.Cons(first.Field1, new Mpl.Run.Cons(second.Field1, null)))) (Mpl.Run.Function.closure $$5bt_8dfbec455 captures 2)
$$5bt_8dfbec4 captures expressions = case expressions of null -> match_failure | Cons first -> case first.Field2 of null -> match_failure | Cons second -> case second.Field2 of Cons _ -> match_failure | null -> let second_unary : Mpl.Object = destructure_uminus(second.Field1) in let result : Mpl.Object = case destructure_uminus(first.Field1) of null -> case second_unary of null -> let saved_operator : Mpl.Object = captures[1] in saved_operator.Call_3(captures[0], first.Field1, second.Field1) | Just second_inner -> uminus(captures[0], (let saved_operator : Mpl.Object = captures[1] in saved_operator.Call_3(captures[0], first.Field1, second_inner))) | Just first_inner -> case second_unary of null -> uminus(captures[0], (let saved_operator : Mpl.Object = captures[1] in saved_operator.Call_3(captures[0], first_inner, second.Field1))) | Just second_inner -> let saved_operator : Mpl.Object = captures[1] in saved_operator.Call_3(captures[0], first_inner, second_inner) in tail pe_return result
t_plus format expressions = case expressions of null -> match_failure | Cons first -> case first.Field2 of null -> match_failure | Cons second -> case second.Field2 of Cons _ -> match_failure | null -> let saved : Mpl.Object = format in tail pe_bind (pe_map ((_preemit_t54).Call_1(format)) (new Mpl.Run.Cons(first.Field1, new Mpl.Run.Cons(second.Field1, null)))) (Mpl.Run.Function.closure $$5cd_8e01d1458 saved 2)
$$5cd_8e01d14 format expressions = case expressions of null -> match_failure | Cons first -> case first.Field2 of null -> match_failure | Cons second -> case second.Field2 of Cons _ -> match_failure | null -> let second_unary : Mpl.Object = destructure_uminus(second.Field1) in let result : Mpl.Object = case destructure_uminus(first.Field1) of null -> case second_unary of null -> plus(format, first.Field1, second.Field1) | Just second_inner -> minus(format, first.Field1, second_inner) | Just first_inner -> case second_unary of null -> minus(format, second.Field1, first_inner) | Just second_inner -> uminus(format, plus(format, first_inner, second_inner)) in tail pe_return result
t_minus format expressions = case expressions of null -> match_failure | Cons first -> case first.Field2 of null -> match_failure | Cons second -> case second.Field2 of Cons _ -> match_failure | null -> let saved : Mpl.Object = format in tail pe_bind (pe_map ((_preemit_t54).Call_1(format)) (new Mpl.Run.Cons(first.Field1, new Mpl.Run.Cons(second.Field1, null)))) (Mpl.Run.Function.closure $$5ct_8e08b7c59 saved 2)
t_plus_2nd format expressions = case expressions of null -> match_failure | Cons first -> case first.Field2 of null -> match_failure | Cons second -> case second.Field2 of Cons _ -> match_failure | null -> let saved : Mpl.Object = format in tail pe_bind (pe_seq(new Mpl.Run.Cons(_preemit format first.Field1, new Mpl.Run.Cons(_preemit_t format second.Field1, null)))) (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$5dt_8e067e861 saved 2)
t_minus_2nd format expressions = case expressions of null -> match_failure | Cons first -> case first.Field2 of null -> match_failure | Cons second -> case second.Field2 of Cons _ -> match_failure | null -> let saved : Mpl.Object = format in tail pe_bind (pe_seq(new Mpl.Run.Cons(_preemit format first.Field1, new Mpl.Run.Cons(_preemit_t format second.Field1, null)))) (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$5ed_8e0c65462 saved 2)
t_uminus format expressions = case expressions of null -> match_failure | Cons first -> case first.Field2 of Cons _ -> match_failure | null -> let saved : Mpl.Object = format in tail pe_bind (_preemit_t format first.Field1) (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$5et_8e104b063 saved 2)
uminus format expression = tail apptok format EfiSymbolicsLexer.T_UMINUS.singleton (new Cons(expression, null))
div format left right = tail apptok format EfiSymbolicsLexer.T_DIVIDE.singleton (new Cons(left, new Cons(right, null)))
mult format left right = tail apptok format EfiSymbolicsLexer.T_MULT.singleton (new Cons(left, new Cons(right, null)))
plus format left right = tail apptok format EfiSymbolicsLexer.T_PLUS.singleton (new Cons(left, new Cons(right, null)))
minus format left right = tail apptok format EfiSymbolicsLexer.T_MINUS.singleton (new Cons(left, new Cons(right, null)))
-- [MirrorBlocked] Release MethodAudit requires one enum switch dispatch (ldarg.0/ldfld Tag.m_tag/switch); compiler lowering emits a leading branch and nested tests instead.
omaptok format token = case format of RL -> case Hashtable.values.mlookupInv(display_map, token) of null -> token | Just mapped -> mapped.Field1 | Axiom | MuPad | Mathcad -> token | _ -> case Hashtable.values.mlookup(display_map, token) of null -> token | Just mapped -> mapped.Field1
strip_parens expression = case expression of Parens inner -> tail strip_parens inner | _ -> expression
-- [MirrorBlocked] Release MethodAudit differs at instruction #6: compiler switch targets cover 37 bytes versus Mathcad's 67, and subsequent local slots and branch counts differ; the idiomatic nested cases have not matched Mathcad's switch layout.
destructure_uminus expression = case expression of EfiSymbolicsParser.App application -> case application.Field1 of EfiSymbolicsParser.Literal literal -> case literal.Field1 of EfiSymbolicsLexer.T_UMINUS _ -> case application.Field2 of Cons argument -> case argument.Field2 of null -> new Just(argument.Field1) | _ -> null | null -> null | _ -> null | _ -> null | _ -> null
sunbox expression = new App(new Literal(new EfiSymbolicsLexer.Id("unboxed")), new Cons(expression, null))
is_variable token = case token of EfiSymbolicsLexer.Id identifier -> tail EfiSymbolicsMap.values.starts_with(identifier.Field1, "mc_") | EfiSymbolicsLexer.LabeledId labeled -> tail EfiSymbolicsMap.values.starts_with(labeled.Field1, "mc_") | _ -> null
isVariable expression = case expression of Literal literal -> tail is_variable literal.Field1 | _ -> null
wrap_mv :: Mpl.Object->Mpl.Object;
wrap_mv expression = case expression of EfiSymbolicsParser.Literal literal -> new EfiSymbolicsParser.MV(expression) | EfiSymbolicsParser.SRaw(text,format) -> tail wrap_mv (EfiSymbolicsParser.values.parseString(text, format)) | EfiSymbolicsParser.SList(items) -> new EfiSymbolicsParser.SList(MplPrelude.values.map(EfiSymbolicsEmitter.values.wrap_mv100, items)) | _ -> expression
isRealLit expression = case expression of Literal literal -> (case literal.Field1 of EfiSymbolicsLexer.ITok integerToken -> True.singleton | EfiSymbolicsLexer.BigITok bigIntegerToken -> True.singleton | EfiSymbolicsLexer.Float realToken -> True.singleton | _ -> null) | EfiSymbolicsParser.App(head,args) -> (case head of Literal literal -> (case literal.Field1 of EfiSymbolicsLexer.T_UMINUS _ -> (case args of null -> null | Cons arguments -> (case arguments.Field2 of Cons _ -> null | null -> (case arguments.Field1 of Literal argument -> (case argument.Field1 of EfiSymbolicsLexer.ITok integerArgument -> True.singleton | EfiSymbolicsLexer.BigITok bigIntegerArgument -> True.singleton | EfiSymbolicsLexer.Float realArgument -> True.singleton | _ -> null) | _ -> null))) | _ -> null) | _ -> null) | Parens inner -> tail isRealLit inner | _ -> null
isComplexLit expression = case expression of EfiSymbolicsParser.Parens inner -> tail isComplexLit inner | EfiSymbolicsParser.App(head,args) -> (case head of Literal literal -> (case literal.Field1 of EfiSymbolicsLexer.T_PLUS _ -> (case args of null -> null | Cons first -> (case first.Field2 of null -> null | Cons second -> (case second.Field2 of Cons _ -> null | null -> if (if isRealLit first.Field1 != null then isImagLit second.Field1 else null) != null then True.singleton else if isImagLit first.Field1 != null then tail isRealLit second.Field1 else null))) | EfiSymbolicsLexer.T_MINUS _ -> (case args of null -> null | Cons first -> (case first.Field2 of null -> null | Cons second -> (case second.Field2 of Cons _ -> null | null -> if (if isRealLit first.Field1 != null then isImagLit second.Field1 else null) != null then True.singleton else if isImagLit first.Field1 != null then tail isRealLit second.Field1 else null))) | _ -> null) | _ -> null) | _ -> null
-- [MirrorBlocked] Release MethodAudit first differs at #1: Quire loads ldloc.0 where Mathcad directly loads ldarg.0; the remaining nested match has the same structure but different instruction layout.
simplifyRealLit expression = case expression of Literal literal -> (case literal.Field1 of EfiSymbolicsLexer.ITok integerToken -> expression | EfiSymbolicsLexer.BigITok bigIntegerToken -> expression | EfiSymbolicsLexer.Float realToken -> expression | _ -> expression) | EfiSymbolicsParser.App(head,arguments) -> (case head of Literal operator -> (case operator.Field1 of EfiSymbolicsLexer.T_UMINUS _ -> (case arguments of null -> expression | Cons argument -> (case argument.Field2 of Cons _ -> expression | null -> (case argument.Field1 of Literal literal -> (case literal.Field1 of EfiSymbolicsLexer.ITok integerArgument -> tail EfiSymbolicsParser.values.negative argument.Field1 | EfiSymbolicsLexer.BigITok bigIntegerArgument -> tail EfiSymbolicsParser.values.negative argument.Field1 | EfiSymbolicsLexer.Float realArgument -> tail EfiSymbolicsParser.values.negative argument.Field1 | _ -> expression) | _ -> expression))) | _ -> expression) | _ -> expression) | EfiSymbolicsParser.Parens inner -> tail simplifyRealLit inner | _ -> expression
emitXMLNumToken emitter token = case token of EfiSymbolicsLexer.ITok integerToken -> tail_direct emitTaggedInl emitter null (let integer_function : Mpl.Object = EfiSymbolicsEmitter.values.emitInt in integer_function.Call_1(integerToken.Field1)) | EfiSymbolicsLexer.BigITok bigIntegerToken -> tail_direct emitTaggedInl emitter null (emitString bigIntegerToken.Field1) | EfiSymbolicsLexer.Float realToken -> tail_direct emitTaggedInl emitter null (emitString realToken.Field1) | _ -> match_failure
$$4t0_8ef2cec :: Mpl.Object->Mpl.Object;
$$4t0_8ef2cec value = value
$$4t1_8ef2dac :: Mpl.Object->Mpl.Object;
$$4t1_8ef2dac ignored = 50
$$4t2_8ef2e6c :: Mpl.Object->Mpl.Object;
$$4t2_8ef2e6c value = value
$$4t9_8ef062c :: Mpl.Object->Mpl.Object;
$$4t9_8ef062c ignored = tail eempty null
$$4u9_8ef86fc :: Mpl.Object->Mpl.Object;
$$4u9_8ef86fc ignored = tail emitString "}"
$$4u8_8ef863c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4u8_8ef863c labels ignored = tail eBind (emitString (Efi.LabelUtils.RLLabelsValue(labels))) EfiSymbolicsEmitter.values.$$4u9_8ef86fc105
$$4u7_8ef857c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4u7_8ef857c labels ignored = let saved : Mpl.Object = labels in tail eBind (emitString "{") (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$4u8_8ef863c106 saved 2)
$$4uo_8f478bc :: Mpl.Object->Mpl.Object;
$$4uo_8f478bc ignored = tail emitString EfiSymbolicsLexer.values.lexer_labeled_id_suffix
$$4un_8f477fc :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4un_8f477fc labels format = let output = case EfiSymbolicsLabels.values.lset_wild(labels) of null -> eempty null | _ -> emitString EfiSymbolicsLexer.values.lexer_wild_suffix in tail eBind output EfiSymbolicsEmitter.values.$$4uo_8f478bc112
$$4ud_8efc38c :: Mpl.Object->Mpl.Object;
$$4ud_8efc38c expression = tail emitExpr EfiSymbolicsLexer.RL.singleton expression
$$4su_8ef2b6c :: Mpl.Object->Mpl.Object;
$$4su_8ef2b6c value = tail (value + 1)
$$4sv_8ef2c2c :: Mpl.Object->Mpl.Object;
$$4sv_8ef2c2c value = tail (value - 1)
$$4u5_8ef4bbc :: Mpl.Object->Mpl.Object;
$$4u5_8ef4bbc value = tail (value + 1)
$$4v7_8f44814 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4v7_8f44814 expression arguments = tail pe_return (new EfiSymbolicsParser.App(expression, arguments))
$$4v9_8f44a24 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4v9_8f44a24 format arguments = tail pe_return (preemitAxiomDeriv format arguments)
$$4va_8f44ae4 :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4va_8f44ae4 format arguments = tail pe_return (preemitAxiomPDeriv format arguments)
$$4vg_8f4b33c :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4vg_8f4b33c expression arguments = tail pe_return (new EfiSymbolicsParser.App(expression, arguments))
$iparens_l_any_89324ac :: Mpl.Object->Mpl.Object->Mpl.Object->Mpl.Object;
$iparens_l_any_89324ac ignored_left ignored_right result = result
$iparens_r_any_893261c :: Mpl.Object->Mpl.Object->Mpl.Object->Mpl.Object;
$iparens_r_any_893261c ignored_left ignored_right result = result
$z1ac__895c828 :: Mpl.Object->Mpl.Object;
$z1ac__895c828 value = value
$z2bi__8bc1eec :: Mpl.Object->Mpl.Object;
$z2bi__8bc1eec ignored = null
$z2iv__8cad5a4 :: Mpl.Object->Mpl.Object;
$z2iv__8cad5a4 value = value
$z370__8d61964 :: Mpl.Object->Mpl.Object;
$z370__8d61964 ignored = Mpl.Run.True.singleton
$z41n__8edb220 :: Mpl.Object->Mpl.Object;
$z41n__8edb220 value = new Cons(strip_parens(value), null)
$z42d__8ede498 :: Mpl.Object->Mpl.Object;
$z42d__8ede498 ignored = tail AppException.Raise "bad_syntax"
$z39t__8d6eeb8 :: Mpl.Object->Mpl.Object->Mpl.Object;
$z39t__8d6eeb8 value ignored = tail emitRangeAccum0 value
$is_prefix_8a00564 :: Mpl.Object->Mpl.Object->Mpl.Object;
$eunpack_8cf3d30 :: Mpl.Object->Mpl.Object->Mpl.Object;
$is_prefix_8a00564 prefix value = let saved : Mpl.Object = value in tail EfiSymbolicsMap.values.starts_with(saved, prefix)
$eunpack_8cf3d30 expressions index = case expressions of null -> tail eempty null | Cons first -> tail eTwo (eFour (emitExpr EfiSymbolicsLexer.Axiom.singleton first.Field1) (emitString ":=args.") (let number_function : Mpl.Object = EfiSymbolicsEmitter.values.emitInt in number_function.Call_1(index)) (emitString ";")) ($eunpack_8cf3d30 first.Field2 (MplPrelude.values.+(index, 1)))
$esep_8cf3cd4 :: Mpl.Object->Mpl.Object;
$esep_8cf3cd4 operations = tail eDelimited operations (emitString ",")
$transform_89c7e6c :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$transform_89c7e6c captures value = tail expand_lab captures[0] captures[1] value
emitXMLNum emitter expression = case expression of EfiSymbolicsParser.Literal literal -> tail_direct emitXMLNumToken emitter literal.Field1 | EfiSymbolicsParser.Parens inner -> (case inner of EfiSymbolicsParser.App(head, arguments) -> (case head of EfiSymbolicsParser.Literal operator -> (case operator.Field1 of EfiSymbolicsLexer.T_UMINUS _ -> (case arguments of null -> match_failure | Cons argument -> (case argument.Field2 of null -> (case argument.Field1 of EfiSymbolicsParser.Literal number -> tail_direct emitXMLNumToken emitter (EfiSymbolicsParser.values.negToken(number.Field1)) | _ -> match_failure) | _ -> match_failure)) | _ -> match_failure) | _ -> match_failure) | EfiSymbolicsParser.Literal literal -> tail_direct emitXMLNumToken emitter literal.Field1 | _ -> match_failure) | _ -> match_failure
emitPiecewiseXMLPrimeElse expressions = tail emitPiecewiseXMLPrimeMore null expressions
emitPiecewiseXMLClassic expressions = tail emitTagged "ml:program" null (emitSequence EfiSymbolicsLexer.XML.singleton (MplPrelude.values.map ((EfiSymbolicsEmitter.values.emitIfThen130).Call_1(EfiSymbolicsLexer.XML.singleton)) expressions))
emitPiecewiseXMLPrime expressions = case expressions of Cons pair -> let fields : Mpl.ObjectArray = pair.Field1 in tail emitTagged "ml:program" null (emitTagged "ml:if" null (eThree (emitTagged "ml:test" null (emitExpr EfiSymbolicsLexer.XML.singleton fields[0])) (emitTaggedBreaking "ml:then" null (emitExpr EfiSymbolicsLexer.XML.singleton fields[1])) (emitPiecewiseXMLPrimeElse pair.Field2))) | null -> tail AppException.Raise "symbolics: XML emission error"
emitXMLPiecewise pieces = let saved : Mpl.Object = pieces in tail eBind EfiSymbolicsEmitter.eGetSchema (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$4ui_8f440ac144 saved 2)
emitXMLBounds lower upper = let captures : Mpl.ObjectArray = object_array([lower, upper]) in tail eBind EfiSymbolicsEmitter.eGetSchema (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$4ug_8f46524142 captures 2)
emitXMLDerivPrimeMessy expression function = let variable : Mpl.Object = new EfiSymbolicsParser.Literal(new EfiSymbolicsLexer.Id("mc_x")) in let function_name = gensymFor function "mc_f" in tail emitTagged "ml:program" null (emitSequence EfiSymbolicsLexer.XML.singleton (new Mpl.Run.Cons(emitTagged "ml:localDefine" null (eTwo (emitLocalFunctionDefHeader function_name variable) (emitXMLDerivLeibniz expression (new EfiSymbolicsParser.SLam(new Mpl.Run.Cons(variable, null), new EfiSymbolicsParser.App(function, new Mpl.Run.Cons(variable, null)))) variable EfiSymbolicsEmitter.Deriv.singleton)), new Mpl.Run.Cons(emitExpr EfiSymbolicsLexer.XML.singleton function_name, null))))
emitXMLDerivLeibnizDispatch expression variable value style = if EfiSymbolicsParser.values.freeOf(value, variable) != null then tail emitXMLDerivLeibnizSimple expression (fixLambda variable value) style else tail emitXMLDerivLeibnizWithInit expression variable value style
emitXDN format function derivatives = case derivatives of null -> match_failure | Cons pair -> tail emitExpr format (EfiSymbolicsEmitter.values.$makeDerivs_89fa9a0(function, EfiSymbolicsEmitter.values.$collectOrders_89fa8e8(pair.Field1, 1, null, pair.Field2)))
$$4uh_8f46704 captures format = if MplPrelude.values.==(format, 40) != null then tail emitTagged "ml:apply" (new Mpl.Run.Cons(object_array(["fixity", "infix"]), null)) (emitExprSeq EfiSymbolicsLexer.XML.singleton (new Mpl.Run.Cons(new EfiSymbolicsParser.Literal(captures[0]), new Mpl.Run.Cons(captures[1], new Mpl.Run.Cons(captures[2], null))))) else tail emitTagged "ml:apply" null (eTwo (emitEmptyTag "ml:elementOf" null) (emitExprSeq EfiSymbolicsLexer.XML.singleton (new Mpl.Run.Cons(captures[1], new Mpl.Run.Cons(captures[2], null)))) )
emitXMLBasicConstraint expression value = let token : Mpl.Object = if EfiSymbolicsEmitter.useUnicodeIdentifiers then EfiSymbolicsLexer.T_XIN.singleton else EfiSymbolicsLexer.T__IN.singleton in let captures : Mpl.ObjectArray = object_array([token, expression, value]) in tail eBind EfiSymbolicsEmitter.eGetSchema (Mpl.Run.Function.closure $$4uh_8f46704143 captures 2)
emitXMLConvolveAnyTwo expression function side = let attributes = case (side == 0) of null -> new Mpl.Run.Cons(object_array(["type", ((EfiSymbolicsMacros.values.int_to_str).Call_1(side))]), null) | _ -> null in tail emitTagged "ml:apply" null (emitSequence EfiSymbolicsLexer.XML.singleton (new Mpl.Run.Cons(emitEmptyTag("ml:convolve", attributes), new Mpl.Run.Cons(emitExpr EfiSymbolicsLexer.XML.singleton expression, new Mpl.Run.Cons(emitExpr EfiSymbolicsLexer.XML.singleton function, null)))))
emitPiecewiseXMLPrimeMore flag expressions = case expressions of Cons pair -> let fields : Mpl.ObjectArray = pair.Field1 in let item = if EfiSymbolicsParser.values.expr_eq(fields[0], new EfiSymbolicsParser.Literal(EfiSymbolicsLexer.T_OTHERWISE.singleton)) != null then emitTaggedBreaking "ml:else" null (emitExpr EfiSymbolicsLexer.XML.singleton fields[1]) else let tag = case flag of null -> "ml:elseif" | _ -> "ml:also" in emitTaggedBreaking tag null (eTwo (emitTagged "ml:test" null (emitExpr EfiSymbolicsLexer.XML.singleton fields[0])) (emitTaggedBreaking "ml:then" null (emitExpr EfiSymbolicsLexer.XML.singleton fields[1]))) in tail emit_seq (new Mpl.Run.Cons(item, new Mpl.Run.Cons(emitPiecewiseXMLPrimeMore flag pair.Field2, null))) | null -> tail eempty null
pfunc value = let result : Mpl.Object = value in result
emitPiecewiseXMLPrimeAlso expressions = tail emitPiecewiseXMLPrimeMore Mpl.Run.True.singleton expressions
genvar expression ignored = tail gensymFor expression "mc_x"
emitRangeAccum0 lambda = new Cons(emitXMLLam lambda, null)
emitRangeSum variable bounds = tail emitRangeAccumInternal "ml:summation" variable bounds
emitRangeProd variable bounds = tail emitRangeAccumInternal "ml:product" variable bounds
emitExpression format expression = tail emitExpr format (preemit format expression)
emitXMLConvolveLinear expression function = tail emitXMLConvolveAnyTwo expression function 0
emitXMLConvolveCircular expression function = tail emitXMLConvolveAnyTwo expression function 1
$$4v6_8f44754 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
$$4v6_8f44754 captures value = let saved : Mpl.Object = value in tail pe_bind (pe_map ((_preemit28).Call_1(captures[0])) captures[1]) (Mpl.Run.Function.closure EfiSymbolicsEmitter.values.$$4v7_8f4481452 saved 2)
emitToXMLForClassic expression = tail emitToStringForClassic (emitExpression EfiSymbolicsLexer.XML.singleton expression)
emitToXMLForPrimeTwo expression = tail emitToStringForPrimeTwo (emitExpression EfiSymbolicsLexer.XML.singleton expression)
emitToXMLForAny schema expression = tail emitToStringForAny schema (emitExpression EfiSymbolicsLexer.XML.singleton expression)
hold expression = new App(EfiSymbolicsEmitter.values.id_hold, new Cons(expression, null))
derivStyle style expression = if style == null then null else tail fDerivStyle expression
derivType derivation = if derivation == null then "ml:partDerivative" else "ml:derivative"
emit_sym expression = tail eBracketed (emitString "sym(") expression (emitString ")")
eEndProc format = case format of Axiom | Mathcad | RL | XML -> match_failure | _ -> tail emitString "end_proc"
-- [MirrorBlocked] Release MethodAudit requires an enum switch (ldarg.0/ldfld Tag.m_tag/switch); compiler lowering emits a leading branch and nested tests instead.
to_format format token = case format of Axiom -> tail EfiSymbolicsMap.values.to_axiom(null, token) | Mathcad | RL | XML -> token | _ -> tail EfiSymbolicsMap.values.to_mupad(null, token)
eBeginProc format arguments = tail eBracketed (emitString "proc") (emitParenthesized (emitExprsDelimited format arguments ",")) (eWhen EfiSymbolicsLexer.MuPad.singleton format (emitString " begin"))
emit emitter state = let saved : Mpl.Object = emitter in let working = state in let run : Mpl.Object = saved in tail runEmitter (new EmitterState(run.Call_1(working.instructions), working.values, working.writer, working.indent_level, working.token_count, working.schema, working.scopes))
write text writer = case writer of Just output -> (output.Write(text); new Just(output)) | null -> writer
emitString text = tail eBind (eDoWriter ((EfiSymbolicsEmitter.values.write70).Call_1(text))) EfiSymbolicsEmitter.values.$$4ta_8ef06ec71
$$4ta_8ef06ec :: Mpl.Object->Mpl.Object;
$$4ta_8ef06ec ignored = tail eempty null
$$4tb_8ef07ac :: Mpl.Object->Mpl.Object;
$$4tb_8ef07ac ignored = tail eBind EfiSymbolicsEmitter.values.eGetIndent EfiSymbolicsEmitter.values.$$4tc_8ef086c73
$$4tc_8ef086c :: Mpl.Object->Mpl.Object;
$$4tc_8ef086c count = let amount : Mpl.I4 = count as Mpl.I4 in tail emitString (new System.String(32 as System.Char, amount))
make_string_writer capacity = let size : Mpl.I4 = capacity as Mpl.I4 in if size then new Just(new System.IO.StringWriter(new System.Text.StringBuilder(0))) else null
emitAndGetState schema capacity emitter = tail emit emitter (new EmitterState(null, null, make_string_writer capacity, 0, 0, schema, null))
emitAsXMLIdUnlabeled text = tail emitTaggedInl "ml:id" null (emitString text)
emitGenericFunctionCall format function arguments = tail eTwo (emitExpr format function) (emitParenthesized (emitExprsDelimited format arguments ","))
emitLocalFunctionDefHeader name bound = tail emitTagged "ml:function" null (eTwo (emitExpr EfiSymbolicsLexer.XML.singleton name) (emitTaggedBreaking "ml:boundVars" null (emitExpr EfiSymbolicsLexer.XML.singleton bound)))
emitDebugInfo name action = tail emitTagged "ml:program" null (eThree (emitExpr EfiSymbolicsLexer.XML.singleton (new EfiSymbolicsParser.Literal(new EfiSymbolicsLexer.Id(name)))) EfiSymbolicsEmitter.values.emitNewline action)
emitRangeAccum2 lambda lower upper = new Cons(emitXMLLam lambda, new Cons(emitXMLBounds lower upper, null))
emitRangeAccumError lambda expression = new Cons(emitXMLLam lambda, new Cons(emitExpr EfiSymbolicsLexer.XML.singleton expression, null))
emitXMLLimit attributes lambda expression = tail emitTagged "ml:apply" null (emitSequence EfiSymbolicsLexer.XML.singleton (new Cons(emitEmptyTag "ml:limit" attributes, new Cons(emitXMLLam lambda, new Cons(emitExpr EfiSymbolicsLexer.XML.singleton expression, null)))))
check name ignored = tail EfiSymbolicsMacros.values.strcat_l (new Cons(name, new Cons(": passed.", null)))

partition size list = case list of null -> null | _ -> let parts : Mpl.ObjectArray = MplPrelude.values.split_at(size, list) in new Cons(parts[0], partition size parts[1])
emitToXML expression = if EfiSymbolicsMacros.values.using_labels_in_symbolics(0) != null then tail emitToXMLForPrimeTwo expression else tail emitToXMLForClassic expression
ePushScope scopes = let saved : Mpl.Object = scopes in tail eBind (eDoScopes (Mpl.Run.Function.closure $$4t7_8ef04ac119 saved 2)) $$4t8_8ef056c120
$$4t7_8ef04ac :: Mpl.Object->Mpl.Object->Mpl.Object;
$$4t7_8ef04ac scope_list rest = new Cons(make_scope scope_list, rest)
$$4t8_8ef056c :: Mpl.Object->Mpl.Object;
$$4t8_8ef056c value = tail eempty null
field $$4t7_8ef04ac119
static $$4t7_8ef04ac119 : System.Delegate = delegate $$4t7_8ef04ac
field $$4t8_8ef056c120
static $$4t8_8ef056c120 : Mpl.Object = delegate $$4t8_8ef056c
expand_labels labels expression = case labels of null -> expression | Cons pair -> case pair.Field2 of null -> tail expand_lab pair.Field1 (make_scope (new Cons(pair.Field1, null))) expression | _ -> expression
map_spec predicate list = case list of Cons pair -> if appDepth predicate pair.Field1 != null then Mpl.Run.True.singleton else tail map_spec predicate pair.Field2 | null -> null
emitAsId format text = case format of Axiom | MuPad | RL | Mathcad -> tail emitString text | _ -> if EfiSymbolicsLabels.values.labels_in_symbolics(null) != null then tail emitTaggedInl "ml:id" (new Cons(object_array(["labels", "*"]), null)) (emitString text) else tail emitAsXMLIdUnlabeled text
emitMuPadRange2 range = case range of null -> tail AppException.Raise "illegal range" | Cons first -> case first.Field2 of null -> tail AppException.Raise "illegal range" | Cons second -> case second.Field2 of Cons _ -> tail AppException.Raise "illegal range" | null -> tail emitParenthesized (eThree (emitExpr EfiSymbolicsLexer.MuPad.singleton first.Field1) (emitString "..") (emitExpr EfiSymbolicsLexer.MuPad.singleton second.Field1))
