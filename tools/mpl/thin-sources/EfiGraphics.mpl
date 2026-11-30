-- Authored Mpl source for EfiGraphics.
module EfiGraphics (EfiGraphics.mc_map3d,EfiGraphics.mc_PolyLookup,EfiGraphics.mc_CreateMesh,EfiGraphics.mc_CreateSpace,EfiGraphics.sph2xyz,EfiGraphics.cyl2xyz,EfiGraphics.createMesh3,EfiGraphics.createSpace3,EfiGraphics.mc_pol2xy,EfiGraphics.mc_xy2pol,EfiGraphics.mc_cyl2xyz,EfiGraphics.mc_xyz2cyl,EfiGraphics.mc_sph2xyz,EfiGraphics.mc_xyz2sph,EfiGraphics.mc_CreateMesh3,EfiGraphics.mc_CreateSpace3,EfiGraphics.mc_Polyhedron) where
{
 mc_map3d :: McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {}->McdRun.V {} @ "[efigraphics_]Efi.Graphics::map2Dpoints";
 mc_PolyLookup :: McdRun.V {}->McdRun.V {} @ "[efigraphics_]Efi.Graphics::LookupPolyhedron";
 mc_CreateMesh :: McdRun.I Mpl.I4->(McdRun.V {}->McdRun.V {}->McdRun.V {})->Mpl.NullOr (McdRun.V {}->a)->McdRun.N (McdRun.V {})->McdRun.V {} @ "[efigraphics_]Efi.Graphics::CreateMesh";
 mc_CreateSpace :: McdRun.I Mpl.I4->(McdRun.V {}->McdRun.V {})->Mpl.NullOr (McdRun.V {}->a)->McdRun.N (McdRun.V {})->McdRun.V {} @ "[efigraphics_]Efi.Graphics::CreateSpace";
 sph2xyz :: McdRun.V {}->McdRun.D {}->McdRun.D {}->McdRun.V {} @ "EfiGraphics.sph2xyz";
 cyl2xyz :: McdRun.V {}->McdRun.D {}->McdRun.D {}->McdRun.V {} @ "EfiGraphics.cyl2xyz";
 createMesh3 :: (McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->Mpl.NullOr (McdRun.V {}->a)->McdRun.N (McdRun.V {})->McdRun.V {} @ "EfiGraphics.createMesh3";
 createSpace3 :: (McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {})->Mpl.NullOr (McdRun.V {}->a)->McdRun.N (McdRun.V {})->McdRun.V {} @ "EfiGraphics.createSpace3";
 mc_pol2xy :: McdRun.V {}->McdRun.D {}->McdRun.V {} @ "EfiGraphics.mc_pol2xy";
 mc_xy2pol :: McdRun.V {}->McdRun.D {}->McdRun.V {} @ "EfiGraphics.mc_xy2pol";
 mc_cyl2xyz :: McdRun.V {}->McdRun.D {}->McdRun.D {}->McdRun.V {} @ "EfiGraphics.mc_cyl2xyz";
 mc_xyz2cyl :: McdRun.V {}->McdRun.D {}->McdRun.D {}->McdRun.V {} @ "EfiGraphics.mc_xyz2cyl";
 mc_sph2xyz :: McdRun.V {}->McdRun.D {}->McdRun.D {}->McdRun.V {} @ "EfiGraphics.mc_sph2xyz";
 mc_xyz2sph :: McdRun.V {}->McdRun.D {}->McdRun.D {}->McdRun.V {} @ "EfiGraphics.mc_xyz2sph";
 mc_CreateMesh3 :: (McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {}->McdRun.V {})->Mpl.NullOr (McdRun.V {}->a)->McdRun.N (McdRun.V {})->McdRun.V {} @ "EfiGraphics.mc_CreateMesh3";
 mc_CreateSpace3 :: (McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {})->(McdRun.V {}->McdRun.V {})->Mpl.NullOr (McdRun.V {}->a)->McdRun.N (McdRun.V {})->McdRun.V {} @ "EfiGraphics.mc_CreateSpace3";
 mc_Polyhedron :: McdRun.V {a}->McdRun.V {a} @ "EfiGraphics.mc_Polyhedron";
 import McdRun;
 import MplPrelude;
 import Mpl;
}
-- implementation
-- Coordinate functions use small three-element arrays as the shared intermediate form.
field $$6n_85a3ef00
field mc_CreateSpace31
field createSpace3
field $$6m_85a3e342
field mc_CreateMesh33
field createMesh3
field mc_cyl2xyz4
field cyl2xyz
field mc_sph2xyz5
field sph2xyz
static $$6n_85a3ef00 : System.Delegate = delegate $$6n_85a3ef0
static mc_CreateSpace31 : System.Object = DelegateFunction.make (delegate mc_CreateSpace3) 5
createSpace3 = mc_CreateSpace31
static $$6m_85a3e342 : System.Delegate = delegate $$6m_85a3e34
static mc_CreateMesh33 : System.Object = DelegateFunction.make (delegate mc_CreateMesh3) 5
createMesh3 = mc_CreateMesh33
static mc_cyl2xyz4 : System.Object = DelegateFunction.make (delegate mc_cyl2xyz) 3
cyl2xyz = mc_cyl2xyz4
static mc_sph2xyz5 : System.Object = DelegateFunction.make (delegate mc_sph2xyz) 3
sph2xyz = mc_sph2xyz5

$$6n_85a3ef0 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object;
mc_CreateSpace3 x y z mapper data = let captures = [x,y,z] in tail Efi.Graphics.CreateSpace 3 (Function.closure $$6n_85a3ef00 captures 2) mapper data
$$6n_85a3ef0 captures value = tail McdRun.init_vector 3 (new Cons((let first = captures[0] in first.Call_1 value),new Cons((let second = captures[1] in second.Call_1 value),new Cons((let third = captures[2] in third.Call_1 value),null))))

$$6m_85a3e34 :: Mpl.ObjectArray->Mpl.Object->Mpl.Object->Mpl.Object;
mc_CreateMesh3 x y z mapper data = let captures = [x,y,z] in tail Efi.Graphics.CreateMesh 3 (Function.closure $$6m_85a3e342 captures 3) mapper data
$$6m_85a3e34 captures first second = tail McdRun.init_vector 3 (new Cons((let fx = captures[0] in fx.Call_2 first second),new Cons((let fy = captures[1] in fy.Call_2 first second),new Cons((let fz = captures[2] in fz.Call_2 first second),null))))

$!_64affe8 :: Mcd.MatVal->Mpl.I4->Mpl.Real;
$!_64affe8 values index = values.get_real index

$vxyz_64b00a0 :: Mpl.Object->Mpl.Object->Mpl.Object->Mpl.Object;
$vxyz_64b00a0 value y z = if y == null then if z == null then let vector : Mpl.Object = McdRun.as_real_vector_a 1 value in if McdRun.rows vector == 3 then [($!_64affe8 vector 0),($!_64affe8 vector 1),($!_64affe8 vector 2)] else tail AppException.Raise "must be a 3 element vector" 1u else tail AppException.Raise "too_few_arguments\t3\t2" 0u else if z == null then tail AppException.Raise "too_few_arguments\t3\t2" 0u else [McdRun.as_real_a 1 value,McdRun.as_real_a 2 y,McdRun.as_real_a 3 z]

mc_cyl2xyz :: Mpl.Object->Mpl.Object->Mpl.Object->Mpl.Object;
mc_cyl2xyz radius angle height = let coordinates : Mpl.ObjectArray = $vxyz_64b00a0 radius angle height in tail McdRun.rvec (new Cons(coordinates[0] *. (MplPrelude.cos coordinates[1]),new Cons(coordinates[0] *. (MplPrelude.sin coordinates[1]),new Cons(coordinates[2],null))))

mc_sph2xyz :: Mpl.Object->Mpl.Object->Mpl.Object->Mpl.Object;
mc_sph2xyz radius angle elevation = let coordinates : Mpl.ObjectArray = $vxyz_64b00a0 radius angle elevation in let radial = coordinates[0] *. (MplPrelude.sin coordinates[2]) in tail McdRun.rvec (new Cons(radial *. (MplPrelude.cos coordinates[1]),new Cons(radial *. (MplPrelude.sin coordinates[1]),new Cons(coordinates[0] *. (MplPrelude.cos coordinates[2]),null))))

mc_Polyhedron :: Mpl.Object->Mpl.Object;
mc_Polyhedron value = new StrVal (McdRun.as_string_a 1 value)

$norm_64b00fc :: Mpl.Object->Mpl.Object->Mpl.Object->Mpl.Object;
$norm_64b00fc x y z = tail MplPrelude.sqrt (((x *. x) +. (y *. y)) +. (z *. z))

mc_xyz2sph :: Mpl.Object->Mpl.Object->Mpl.Object->Mpl.Object;
mc_xyz2sph x y z = let coordinates : Mpl.ObjectArray = $vxyz_64b00a0 x y z in let radius = $norm_64b00fc coordinates[0] coordinates[1] coordinates[2] in tail McdRun.rvec (new Cons(radius,new Cons(MplPrelude.atan2 coordinates[1] coordinates[0],new Cons(MplPrelude.acos (coordinates[2] /. radius),null))))

mc_xyz2cyl :: Mpl.Object->Mpl.Object->Mpl.Object->Mpl.Object;
mc_xyz2cyl x y z = let coordinates : Mpl.ObjectArray = $vxyz_64b00a0 x y z in tail McdRun.rvec (new Cons($norm_64b00fc coordinates[0] coordinates[1] 0.0,new Cons(MplPrelude.atan2 coordinates[1] coordinates[0],new Cons(coordinates[2],null))))

$vxy_64b0044 :: Mpl.Object->Mpl.Object->Mpl.Object;
$vxy_64b0044 value y = if y == null then let vector : Mpl.Object = McdRun.as_real_vector_a 1 value in if McdRun.rows vector == 2 then [($!_64affe8 vector 0),($!_64affe8 vector 1)] else tail AppException.Raise "must be a 2 element vector" 1u else [McdRun.as_real_a 1 value,McdRun.as_real_a 2 y]

mc_xy2pol :: Mpl.Object->Mpl.Object->Mpl.Object;
mc_xy2pol x y = let coordinates : Mpl.ObjectArray = $vxy_64b0044 x y in let angle = MplPrelude.atan2 coordinates[1] coordinates[0] in let normalized = if angle <. 0.0 then (angle +. 3.141592653589793) +. 3.141592653589793 else angle in tail McdRun.rvec (new Cons($norm_64b00fc coordinates[0] coordinates[1] 0.0,new Cons(normalized,null)))

mc_pol2xy :: Mpl.Object->Mpl.Object->Mpl.Object;
mc_pol2xy radius angle = let coordinates : Mpl.ObjectArray = $vxy_64b0044 radius angle in tail McdRun.rvec (new Cons(coordinates[0] *. (MplPrelude.cos coordinates[1]),new Cons(coordinates[0] *. (MplPrelude.sin coordinates[1]),null)))


