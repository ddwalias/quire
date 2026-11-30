-- Authored from EfiDiffEQ's exported Mpl contract.
module EfiDiffEQ (EfiDiffEQ.mc_Adams,EfiDiffEQ.Unary(..),EfiDiffEQ.Binary(..),EfiDiffEQ.Func6(..),EfiDiffEQ.mc_dlsodi,EfiDiffEQ.mc_BDF,EfiDiffEQ.mc_AdamsBDF,EfiDiffEQ.mc__AdamsBDF,EfiDiffEQ.mc_statespace,EfiDiffEQ.mc__radau,EfiDiffEQ.mc_Bulstoer,EfiDiffEQ.mc_Rkadapt,EfiDiffEQ.mc_dlsodij,EfiDiffEQ.mc_Rkadapt2,EfiDiffEQ.mc_Radau,EfiDiffEQ.mc_Radau2,EfiDiffEQ.mc_rkfixed,EfiDiffEQ.mc_Stiffb,EfiDiffEQ.mc_bulstoer,EfiDiffEQ.mc_stiffb,EfiDiffEQ.mc_stiffr,EfiDiffEQ.mc_Stiffr,EfiDiffEQ.mc_rkadapt,EfiDiffEQ.mc_pdeinterp,EfiDiffEQ.mc_radau,EfiDiffEQ.mc_relax,EfiDiffEQ.mc_multigrid,EfiDiffEQ.pdesolve,EfiDiffEQ.mc_bvalfit,EfiDiffEQ.mc_sbval,EfiDiffEQ.mc_numol,EfiDiffEQ.mc_numol_alt) where
{
 mc_Adams :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.D {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::adams";
 type Unary = McdRun.V {}->McdRun.V {};
 type Binary = McdRun.V {}->McdRun.V {}->McdRun.V {};
 type Func6 = McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {};
 mc_dlsodi :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.D {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::odepackM";
 mc_BDF :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.N Mpl.Object->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::dlsode";
 mc_AdamsBDF :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.N Mpl.Object->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::dlsoda";
 mc__AdamsBDF :: McdRun.T->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::_dlsoda";
 mc_statespace :: McdRun.T->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.N Mpl.Object->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::stateSpace";
 mc__radau :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::radau5_SB";
 mc_Bulstoer :: McdRun.T->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::Bulstoer";
 mc_Rkadapt :: McdRun.T->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::Rkadapt";
 mc_dlsodij :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.D {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::odepackMJ";
 mc_Rkadapt2 :: McdRun.T->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::tom504";
 mc_Radau :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.D {}->McdRun.D {}->McdRun.D {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::radau5";
 mc_Radau2 :: McdRun.T->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::Radau";
 mc_rkfixed :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::rkfixed";
 mc_Stiffb :: McdRun.T->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::Stiffb";
 mc_bulstoer :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::bulstoer";
 mc_stiffb :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::stiffb";
 mc_stiffr :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::stiffr";
 mc_Stiffr :: McdRun.T->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::Stiffr";
 mc_rkadapt :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::rkadapt";
 mc_pdeinterp :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::pdeinterp";
 mc_radau :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::radau";
 mc_relax :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::relax";
 mc_multigrid :: McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::multigrid";
 pdesolve :: (Mpl.I4->Mpl.Vector Mpl.Object)->Mpl.I4->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {})->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->Mpl.Vector (McdRun.V {}) @ "[efidiffeq_]Efi.DiffEq::PdeSolve";
 mc_bvalfit :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::bvalfit";
 mc_sbval :: McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->McdRun.V {} @ "[efidiffeq_]Efi.DiffEq::sbval";
 mc_numol :: (Mpl.I4->Mpl.Vector Mpl.Object)->Mpl.I4->McdRun.V {}->McdRun.V {}->Mpl.Matrix (Mpl.Value {})->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {})->EfiDiffEQ.Unary->(Mpl.Value {}->McdRun.V {})->Mpl.Matrix (Mpl.Value {}) @ "EfiDiffEQ.mc_numol";
 mc_numol_alt :: McdRun.V {}->McdRun.V {}->Mpl.Matrix (Mpl.Value {})->McdRun.V {}->McdRun.V {}->McdRun.V {}->(McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {})->EfiDiffEQ.Unary->a->McdRun.V {}->Mpl.Matrix (Mpl.Value {}) @ "EfiDiffEQ.mc_numol_alt";
 import McdRun;
 import Mpl;
}
-- implementation
static $$4b_64c672c0 : System.Delegate = delegate $$4b_64c672c
static $$4c_64c67ec1 : System.Delegate = delegate $$4c_64c67ec
static $$4d_64c68ac2 : System.Delegate = delegate $$4d_64c68ac
static $$4e_64c696c3 : System.Delegate = delegate $$4e_64c696c
static $$4f_64c6a2c4 : System.Delegate = delegate $$4f_64c6a2c
static $$46_64c614c5 : System.Delegate = delegate $$46_64c614c
static $$47_64c620c6 : System.Delegate = delegate $$47_64c620c
static $$48_64c62cc7 : System.Delegate = delegate $$48_64c62cc
static $$49_64c638c8 : System.Delegate = delegate $$49_64c638c
static $$4a_64c644c9 : System.Delegate = delegate $$4a_64c644c
$$4b_64c672c :: Mpl.Run.Function->a->a->a->a->a->a->a;
$$4c_64c67ec :: Mpl.Run.Function->a->a->a;
$$4d_64c68ac :: Mpl.Run.Function->a->a->a;
$$4e_64c696c :: Mpl.Run.Function->a->a->a;
$$4f_64c6a2c :: Mpl.Run.Function->a->a->a;
$$46_64c614c :: Mpl.Run.Function->a->a->a->a->a->a->a;
$$47_64c620c :: Mpl.Run.Function->a->a->a;
$$48_64c62cc :: Mpl.Run.Function->a->a->a;
$$49_64c638c :: Mpl.Run.Function->a->a->a;
$$4a_64c644c :: Mpl.Run.Function->a->a->a;
mc_numol_alt tolerance1 tolerance2 initial stateA stateB stateC derivative solver scaleRule starting =
 let normalized : object = McdRun.as_function_a 9 scaleRule in
 let derivativeValue : object = derivative in
 let capturedA : object = normalized in
 let capturedB : object = normalized in
 let capturedC : object = normalized in
 let capturedD : object = normalized in
 tail Efi.Matrix.augment (Efi.DiffEq.numol_alt starting tolerance1 tolerance2 initial stateA stateB stateC (Mpl.Run.Function.closure $$4b_64c672c0 derivativeValue 7) solver (Efi.DiffEq.numol_help1 (let initialScale : object = normalized in initialScale.Call_1 ((McdRun.as_vector_a 3 initial).mcd_get_1 0u))) (Mpl.Run.Function.closure $$4c_64c67ec1 capturedA 3) (Mpl.Run.Function.closure $$4d_64c68ac2 capturedB 3) (Mpl.Run.Function.closure $$4e_64c696c3 capturedC 3) (Mpl.Run.Function.closure $$4f_64c6a2c4 capturedD 3))
$$4b_64c672c f a b c d e unused = tail f.Call_5 a b c d e
$$4c_64c67ec f x unused = tail Efi.DiffEq.numol_help2 0 "D" (f.Call_1 x)
$$4d_64c68ac f x unused = tail Efi.DiffEq.numol_help2 1 "D" (f.Call_1 x)
$$4e_64c696c f x unused = tail Efi.DiffEq.numol_help2 0 "N" (f.Call_1 x)
$$4f_64c6a2c f x unused = tail Efi.DiffEq.numol_help2 1 "N" (f.Call_1 x)
mc_numol function iterations parameter1 parameter2 initial state1 state2 state3 derivative solver scaleRule =
 let derivativeValue : object = derivative in
 let capturedA : object = scaleRule in
 let capturedB : object = scaleRule in
 let capturedC : object = scaleRule in
 let capturedD : object = scaleRule in
 tail Efi.Matrix.augment (Efi.DiffEq.numol_cpp function iterations parameter1 parameter2 initial state1 state2 state3 (Mpl.Run.Function.closure $$46_64c614c5 derivativeValue 7) solver (Efi.DiffEq.numol_help1 (let initialScale : object = scaleRule in initialScale.Call_1 ((McdRun.as_vector initial).mcd_get_1 0u))) (Mpl.Run.Function.closure $$47_64c620c6 capturedA 3) (Mpl.Run.Function.closure $$48_64c62cc7 capturedB 3) (Mpl.Run.Function.closure $$49_64c638c8 capturedC 3) (Mpl.Run.Function.closure $$4a_64c644c9 capturedD 3))
$$46_64c614c f a b c d e unused = tail f.Call_5 a b c d e
$$47_64c620c f x unused = tail Efi.DiffEq.numol_help2 0 "D" (f.Call_1 x)
$$48_64c62cc f x unused = tail Efi.DiffEq.numol_help2 1 "D" (f.Call_1 x)
$$49_64c638c f x unused = tail Efi.DiffEq.numol_help2 0 "N" (f.Call_1 x)
$$4a_64c644c f x unused = tail Efi.DiffEq.numol_help2 1 "N" (f.Call_1 x)
