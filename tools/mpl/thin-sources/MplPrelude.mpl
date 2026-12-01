-- Authored Mpl source for the initial list and identity functions.
module MplPrelude (Mpl.Real(..),Mpl.Bool(False),Mpl.Bool(..),Mpl.Bool(True),Mpl.Char(..),Mpl.throw,(Mpl.||),Mpl.Macro(..),Mpl.Int(..),(Mpl.&&),MplPrelude.Maybe(Nothing),MplPrelude.Maybe(Just),MplPrelude.Maybe(..),MplPrelude.Either(Left),MplPrelude.Either(Right),MplPrelude.Either(..),Mpl.error,Mpl.String(..),Mpl.Vector(..),Mpl.Exception(..),Mpl.List(..),Mpl.List((:)),MplPrelude.sum,MplPrelude.reverse,MplPrelude.and,MplPrelude.or,MplPrelude.product,MplPrelude.zip,MplPrelude.zip3,MplPrelude.unzip3,MplPrelude.unzip,MplPrelude.UniTup10(..),MplPrelude.UniTup11(..),MplPrelude.UniTup12(..),MplPrelude.UniTup2(..),MplPrelude.UniTup3(..),MplPrelude.UniTup4(..),MplPrelude.UniTup5(..),MplPrelude.UniTup6(..),MplPrelude.UniTup16(..),MplPrelude.UniTup17(..),MplPrelude.UniTup7(..),MplPrelude.UniTup8(..),MplPrelude.UniTup9(..),MplPrelude.UniTup13(..),MplPrelude.UniTup14(..),MplPrelude.UniTup15(..),MplPrelude.UniTup20(..),MplPrelude.UniTup21(..),MplPrelude.UniTup24(..),MplPrelude.UniTup18(..),MplPrelude.UniTup19(..),MplPrelude.UniTup22(..),MplPrelude.UniTup23(..),MplPrelude.UniTup25(..),MplPrelude.UniTup26(..),MplPrelude.UniTup29(..),MplPrelude.UniTup30(..),MplPrelude.tup2vec_2,MplPrelude.UniTup27(..),MplPrelude.UniTup28(..),MplPrelude.tup2vec_15,MplPrelude.tup2vec_16,MplPrelude.tup2vec_17,MplPrelude.tup2vec_18,MplPrelude.tup2vec_19,MplPrelude.tup2vec_20,MplPrelude.tup2vec_27,MplPrelude.tup2vec_28,MplPrelude.tup2vec_29,MplPrelude.tup2vec_30,MplPrelude.Assign((:=)),MplPrelude.Assign(..),MplPrelude.MplVec(MplVec),MplPrelude.MplVec(..),MplPrelude.tup2vec_9,MplPrelude.tup2vec_10,MplPrelude.tup2vec_11,MplPrelude.tup2vec_12,MplPrelude.tup2vec_13,MplPrelude.tup2vec_14,MplPrelude.tup2vec_3,MplPrelude.tup2vec_4,MplPrelude.tup2vec_5,MplPrelude.tup2vec_6,MplPrelude.tup2vec_7,MplPrelude.tup2vec_8,MplPrelude.tup2vec_21,MplPrelude.tup2vec_22,MplPrelude.tup2vec_23,MplPrelude.tup2vec_24,MplPrelude.tup2vec_25,MplPrelude.tup2vec_26,MplPrelude.tlength,MplPrelude.seq,MplPrelude.seq_void,MplPrelude.id,MplPrelude.const,MplPrelude.fst,MplPrelude.abs',MplPrelude.ir,MplPrelude.ri,MplPrelude.acos,MplPrelude.asin,MplPrelude.atan,MplPrelude.atan2,MplPrelude.cos,MplPrelude.exp,MplPrelude.floor,MplPrelude.log,MplPrelude.logb,MplPrelude.log10,MplPrelude.pow,MplPrelude.round,MplPrelude.sign,MplPrelude.sin,MplPrelude.sinh,MplPrelude.sqrt,MplPrelude.tan,MplPrelude.tanh,(MplPrelude.++),MplPrelude.map,MplPrelude.filter,MplPrelude.concat,MplPrelude.concat_map,MplPrelude.head,MplPrelude.tail,MplPrelude.last,MplPrelude.init,MplPrelude.null,MplPrelude.length,(MplPrelude.!!),MplPrelude.foldl,MplPrelude.foldl0,MplPrelude.foldl1,MplPrelude.scanl,MplPrelude.scanl1,MplPrelude.foldr,MplPrelude.foldr1,MplPrelude.scanr,MplPrelude.scanr1,MplPrelude.replicate,MplPrelude.take,MplPrelude.snd,MplPrelude.swap,MplPrelude.flip,(MplPrelude..),MplPrelude.curry,MplPrelude.uncurry,MplPrelude.as_type_of,MplPrelude.until,MplPrelude.not,MplPrelude.xor,MplPrelude.maybe,MplPrelude.either,(MplPrelude.*),(MplPrelude./),(MplPrelude.+),(MplPrelude.-),(MplPrelude.%),(MplPrelude.==),(MplPrelude.!=),(MplPrelude.>),(MplPrelude.<),(MplPrelude.>=),(MplPrelude.<=),MplPrelude.neg,MplPrelude.abs,MplPrelude.max,MplPrelude.min,MplPrelude.even,MplPrelude.odd,MplPrelude.gcd,MplPrelude.lcm,(MplPrelude.*.),(MplPrelude./.),(MplPrelude.+.),(MplPrelude.-.),(MplPrelude.==.),(MplPrelude.!=.),(MplPrelude.>.),(MplPrelude.<.),(MplPrelude.>=.),(MplPrelude.<=.),MplPrelude.max',MplPrelude.min',MplPrelude.neg',MplPrelude.drop,MplPrelude.split_at,MplPrelude.take_while,MplPrelude.drop_while,MplPrelude.span,MplPrelude.break,MplPrelude.any,MplPrelude.all,MplPrelude.elem,MplPrelude.not_elem,MplPrelude.lookup,MplPrelude.maximum,MplPrelude.minimum,MplPrelude.zip_with,MplPrelude.zip_with3,MplPrelude.tup2vec_0,MplPrelude.tup2vec_1,MplPrelude.vector,MplPrelude.valloc,MplPrelude.vlength,MplPrelude.assign,MplPrelude.ld,MplPrelude.st,MplPrelude.set,MplPrelude.update,MplPrelude.clr_vec,MplPrelude.array,MplPrelude.vector_i4,MplPrelude.vector_f8,MplPrelude.vfrom,MplPrelude.replicateV,MplPrelude.loop_1) where
{
 data Maybe a = Nothing | Just a;
 data Either a b = Left a | Right b;
 sum :: [Mpl.Int]->Mpl.Int @ "MplPrelude.sum";
 reverse :: [a]->[a] @ "MplPrelude.reverse";
 and :: [Mpl.Bool]->Mpl.Bool @ "MplPrelude.and";
 or :: [Mpl.Bool]->Mpl.Bool @ "MplPrelude.or";
 product :: [Mpl.Int]->Mpl.Int @ "MplPrelude.product";
 zip :: [a]->[b]->[(a,b)] @ "MplPrelude.zip";
 zip3 :: [a]->[b]->[c]->[(a,b,c)] @ "MplPrelude.zip3";
 unzip3 :: [(a,b,c)]->([a],[b],[c]) @ "MplPrelude.unzip3";
 unzip :: [(a,b)]->([a],[b]) @ "MplPrelude.unzip";
 type UniTup10 a = (a,a,a,a,a,a,a,a,a,a);
 type UniTup11 a = (a,a,a,a,a,a,a,a,a,a,a);
 type UniTup12 a = (a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup2 a = (a,a);
 type UniTup3 a = (a,a,a);
 type UniTup4 a = (a,a,a,a);
 type UniTup5 a = (a,a,a,a,a);
 type UniTup6 a = (a,a,a,a,a,a);
 type UniTup16 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup17 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup7 a = (a,a,a,a,a,a,a);
 type UniTup8 a = (a,a,a,a,a,a,a,a);
 type UniTup9 a = (a,a,a,a,a,a,a,a,a);
 type UniTup13 a = (a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup14 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup15 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup20 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup21 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup24 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup18 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup19 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup22 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup23 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup25 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup26 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup29 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup30 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 tup2vec_2 :: MplPrelude.UniTup2 a->Mpl.Vector a @ 46;
 type UniTup27 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 type UniTup28 a = (a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a,a);
 tup2vec_15 :: MplPrelude.UniTup15 a->Mpl.Vector a @ 46;
 tup2vec_16 :: MplPrelude.UniTup16 a->Mpl.Vector a @ 46;
 tup2vec_17 :: MplPrelude.UniTup17 a->Mpl.Vector a @ 46;
 tup2vec_18 :: MplPrelude.UniTup18 a->Mpl.Vector a @ 46;
 tup2vec_19 :: MplPrelude.UniTup19 a->Mpl.Vector a @ 46;
 tup2vec_20 :: MplPrelude.UniTup20 a->Mpl.Vector a @ 46;
 tup2vec_27 :: MplPrelude.UniTup27 a->Mpl.Vector a @ 46;
 tup2vec_28 :: MplPrelude.UniTup28 a->Mpl.Vector a @ 46;
 tup2vec_29 :: MplPrelude.UniTup29 a->Mpl.Vector a @ 46;
 tup2vec_30 :: MplPrelude.UniTup30 a->Mpl.Vector a @ 46;
 infixl 5 :=;
 data Assign a = (:=) Mpl.I4 a;
 data MplVec a = MplVec Mpl.I4 (Mpl.Vector a);
 tup2vec_9 :: MplPrelude.UniTup9 a->Mpl.Vector a @ 46;
 tup2vec_10 :: MplPrelude.UniTup10 a->Mpl.Vector a @ 46;
 tup2vec_11 :: MplPrelude.UniTup11 a->Mpl.Vector a @ 46;
 tup2vec_12 :: MplPrelude.UniTup12 a->Mpl.Vector a @ 46;
 tup2vec_13 :: MplPrelude.UniTup13 a->Mpl.Vector a @ 46;
 tup2vec_14 :: MplPrelude.UniTup14 a->Mpl.Vector a @ 46;
 tup2vec_3 :: MplPrelude.UniTup3 a->Mpl.Vector a @ 46;
 tup2vec_4 :: MplPrelude.UniTup4 a->Mpl.Vector a @ 46;
 tup2vec_5 :: MplPrelude.UniTup5 a->Mpl.Vector a @ 46;
 tup2vec_6 :: MplPrelude.UniTup6 a->Mpl.Vector a @ 46;
 tup2vec_7 :: MplPrelude.UniTup7 a->Mpl.Vector a @ 46;
 tup2vec_8 :: MplPrelude.UniTup8 a->Mpl.Vector a @ 46;
 tup2vec_21 :: MplPrelude.UniTup21 a->Mpl.Vector a @ 46;
 tup2vec_22 :: MplPrelude.UniTup22 a->Mpl.Vector a @ 46;
 tup2vec_23 :: MplPrelude.UniTup23 a->Mpl.Vector a @ 46;
 tup2vec_24 :: MplPrelude.UniTup24 a->Mpl.Vector a @ 46;
 tup2vec_25 :: MplPrelude.UniTup25 a->Mpl.Vector a @ 46;
 tup2vec_26 :: MplPrelude.UniTup26 a->Mpl.Vector a @ 46;
 tlength :: a->Mpl.I4 @ "[mplrun]Mpl.Run.Tuple::tuple_length";
 seq :: a->b->b @ 75;
 seq_void :: Mpl.IoVoid->b->b @ 74;
 id :: a->a @ "MplPrelude.id";
 const :: a->b->a @ "MplPrelude.const";
 fst :: (a,b)->a @ "MplPrelude.fst";
 abs' :: Mpl.Real {a}->Mpl.Real {a} @ "MplPrelude.abs'";
 ir :: Mpl.Int->Mpl.Real {} @ "MplPrelude.ir";
 ri :: Mpl.Real {a}->Mpl.Int @ "MplPrelude.ri";
 acos :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.acos";
 asin :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.asin";
 atan :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.atan";
 atan2 :: Mpl.Real {}->Mpl.Real {}->Mpl.Real {} @ "MplPrelude.atan2";
 cos :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.cos";
 exp :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.exp";
 floor :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.floor";
 log :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.log";
 logb :: Mpl.Real {}->Mpl.Real {}->Mpl.Real {} @ "MplPrelude.logb";
 log10 :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.log10";
 pow :: Mpl.Real {}->Mpl.Real {}->Mpl.Real {} @ "MplPrelude.pow";
 round :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.round";
 sign :: Mpl.Real {}->Mpl.Int @ "MplPrelude.sign";
 sin :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.sin";
 sinh :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.sinh";
 sqrt :: Mpl.Real {a 2}->Mpl.Real {a} @ "MplPrelude.sqrt";
 tan :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.tan";
 tanh :: Mpl.Real {}->Mpl.Real {} @ "MplPrelude.tanh";
 infixr 5 ++;
 (++) :: [a]->[a]->[a] @ "MplPrelude.++";
 map :: (a->b)->[a]->[b] @ "MplPrelude.map";
 filter :: (a->Mpl.Bool)->[a]->[a] @ "MplPrelude.filter";
 concat :: [[a]]->[a] @ "MplPrelude.concat";
 concat_map :: (a->[b])->[a]->[b] @ "MplPrelude.concat_map";
 head :: [a]->a @ "MplPrelude.head";
 tail :: [a]->[a] @ "MplPrelude.tail";
 last :: [a]->a @ "MplPrelude.last";
 init :: [a]->[a] @ "MplPrelude.init";
 null :: [a]->Mpl.Bool @ "MplPrelude.null";
 length :: [a]->Mpl.Int @ "MplPrelude.length";
 $length'_8505280 :: Mpl.Object->Mpl.I4->Mpl.I4;
 (!!) :: [a]->Mpl.Int->a @ "MplPrelude.!!";
 foldl :: (a->b->a)->a->[b]->a @ "MplPrelude.foldl";
 foldl0 :: (Mpl.I4->b->Mpl.I4)->Mpl.I4->[b]->Mpl.I4 @ "MplPrelude.foldl0";
 foldl1 :: (a->a->a)->[a]->a @ "MplPrelude.foldl1";
 scanl :: (a->b->a)->a->[b]->[a] @ "MplPrelude.scanl";
 scanl1 :: (a->a->a)->[a]->[a] @ "MplPrelude.scanl1";
 foldr :: (a->b->b)->b->[a]->b @ "MplPrelude.foldr";
 foldr1 :: (a->a->a)->[a]->a @ "MplPrelude.foldr1";
 scanr :: (a->b->b)->b->[a]->[b] @ "MplPrelude.scanr";
 scanr1 :: (a->a->a)->[a]->[a] @ "MplPrelude.scanr1";
 replicate :: Mpl.Int->a->[a] @ "MplPrelude.replicate";
 take :: Mpl.Int->[a]->[a] @ "MplPrelude.take";
 snd :: (a,b)->b @ "MplPrelude.snd";
 swap :: (a,b)->(b,a) @ "MplPrelude.swap";
 flip :: (a->b->c)->b->a->c @ "MplPrelude.flip";
 infixr 9 .;
 inline 1 (.);
 (.) :: (b->c)->(a->b)->a->c @ "MplPrelude.." = (\z13_ z14_ z15_->z13_ (z14_ z15_));
 curry :: ((a,b)->c)->a->b->c @ "MplPrelude.curry";
 uncurry :: (a->b->c)->(a,b)->c @ "MplPrelude.uncurry";
 as_type_of :: a->a->a @ "MplPrelude.as_type_of";
 until :: (a->Mpl.Bool)->(a->a)->a->a @ "MplPrelude.until";
 not :: Mpl.Bool->Mpl.Bool @ "MplPrelude.not";
 xor :: Mpl.Bool->Mpl.Bool->Mpl.Bool @ "MplPrelude.xor";
 maybe :: b->(a->b)->MplPrelude.Maybe a->b @ "MplPrelude.maybe";
 either :: (a->c)->(b->c)->MplPrelude.Either a b->c @ "MplPrelude.either";
 infixl 7 *;
 (*) :: Mpl.Int->Mpl.Int->Mpl.Int @ "MplPrelude.*";
 infixl 7 /;
 (/) :: Mpl.Int->Mpl.Int->Mpl.Int @ "MplPrelude./";
 infixl 6 +;
 (+) :: Mpl.Int->Mpl.Int->Mpl.Int @ "MplPrelude.+";
 infixl 6 -;
 (-) :: Mpl.Int->Mpl.Int->Mpl.Int @ "MplPrelude.-";
 (%) :: Mpl.Int->Mpl.Int->Mpl.Int @ "MplPrelude.%";
 infix 4 ==;
 (==) :: Mpl.Int->Mpl.Int->Mpl.Bool @ "MplPrelude.==";
 infix 4 !=;
 (!=) :: Mpl.Int->Mpl.Int->Mpl.Bool @ "MplPrelude.!=";
 infix 4 >;
 (>) :: Mpl.Int->Mpl.Int->Mpl.Bool @ "MplPrelude.>";
 infix 4 <;
 (<) :: Mpl.Int->Mpl.Int->Mpl.Bool @ "MplPrelude.<";
 infix 4 >=;
 (>=) :: Mpl.Int->Mpl.Int->Mpl.Bool @ "MplPrelude.>=";
 infix 4 <=;
 (<=) :: Mpl.Int->Mpl.Int->Mpl.Bool @ "MplPrelude.<=";
 neg :: Mpl.Int->Mpl.Int @ "MplPrelude.neg";
 abs :: Mpl.Int->Mpl.Int @ "MplPrelude.abs";
 max :: Mpl.Int->Mpl.Int->Mpl.Int @ "MplPrelude.max";
 min :: Mpl.Int->Mpl.Int->Mpl.Int @ "MplPrelude.min";
 even :: Mpl.Int->Mpl.Bool @ "MplPrelude.even";
 odd :: Mpl.Int->Mpl.Bool @ "MplPrelude.odd";
 gcd :: Mpl.Int->Mpl.Int->Mpl.Int @ "MplPrelude.gcd";
 lcm :: Mpl.Int->Mpl.Int->Mpl.Int @ "MplPrelude.lcm";
 infixl 7 *.;
 (*.) :: Mpl.Real {a}->Mpl.Real {b}->Mpl.Real {a b} @ "MplPrelude.*.";
 infixl 7 /.;
 (/.) :: Mpl.Real {a}->Mpl.Real {b}->Mpl.Real {a b-1} @ "MplPrelude./.";
 infixl 6 +.;
 (+.) :: Mpl.Real {a}->Mpl.Real {a}->Mpl.Real {a} @ "MplPrelude.+.";
 infixl 6 -.;
 (-.) :: Mpl.Real {a}->Mpl.Real {a}->Mpl.Real {a} @ "MplPrelude.-.";
 infix 4 ==.;
 (==.) :: Mpl.Real {a}->Mpl.Real {a}->Mpl.Bool @ "MplPrelude.==.";
 infix 4 !=.;
 (!=.) :: Mpl.Real {a}->Mpl.Real {a}->Mpl.Bool @ "MplPrelude.!=.";
 infix 4 >.;
 (>.) :: Mpl.Real {a}->Mpl.Real {a}->Mpl.Bool @ "MplPrelude.>.";
 infix 4 <.;
 (<.) :: Mpl.Real {a}->Mpl.Real {a}->Mpl.Bool @ "MplPrelude.<.";
 infix 4 >=.;
 (>=.) :: Mpl.Real {a}->Mpl.Real {a}->Mpl.Bool @ "MplPrelude.>=.";
 infix 4 <=.;
 (<=.) :: Mpl.Real {a}->Mpl.Real {a}->Mpl.Bool @ "MplPrelude.<=.";
 max' :: Mpl.Real {a}->Mpl.Real {a}->Mpl.Real {a} @ "MplPrelude.max'";
 min' :: Mpl.Real {a}->Mpl.Real {a}->Mpl.Real {a} @ "MplPrelude.min'";
 neg' :: Mpl.Real {a}->Mpl.Real {a} @ "MplPrelude.neg'";
 drop :: Mpl.Int->[a]->[a] @ "MplPrelude.drop";
 split_at :: Mpl.Int->[a]->([a],[a]) @ "MplPrelude.split_at";
 take_while :: (a->Mpl.Bool)->[a]->[a] @ "MplPrelude.take_while";
 drop_while :: (a->Mpl.Bool)->[a]->[a] @ "MplPrelude.drop_while";
 span :: (a->Mpl.Bool)->[a]->([a],[a]) @ "MplPrelude.span";
 break :: (a->Mpl.Bool)->[a]->([a],[a]) @ "MplPrelude.break";
 any :: (a->Mpl.Bool)->[a]->Mpl.Bool @ "MplPrelude.any";
 all :: (a->Mpl.Bool)->[a]->Mpl.Bool @ "MplPrelude.all";
 infix 4 `elem`;
 elem :: Mpl.Int->[Mpl.Int]->Mpl.Bool @ "MplPrelude.elem";
 infix 4 `not_elem`;
 not_elem :: Mpl.Int->[Mpl.Int]->Mpl.Bool @ "MplPrelude.not_elem";
 lookup :: Mpl.Int->[(Mpl.Int,b)]->MplPrelude.Maybe b @ "MplPrelude.lookup";
 maximum :: [Mpl.Int]->Mpl.Int @ "MplPrelude.maximum";
 minimum :: [Mpl.Int]->Mpl.Int @ "MplPrelude.minimum";
 zip_with :: (a->b->c)->[a]->[b]->[c] @ "MplPrelude.zip_with";
 zip_with3 :: (a->b->c->d)->[a]->[b]->[c]->[d] @ "MplPrelude.zip_with3";
 tup2vec_0 :: ()->Mpl.Vector a @ "MplPrelude.tup2vec_0";
 tup2vec_1 :: a->Mpl.Vector a @ "MplPrelude.tup2vec_1";
 vector :: [a]->Mpl.Vector a @ "MplPrelude.vector";
 valloc :: Mpl.Int->Mpl.Vector a @ "MplPrelude.valloc";
 vlength :: Mpl.Vector a->Mpl.Int @ "MplPrelude.vlength";
 assign :: Mpl.Vector a->MplPrelude.Assign a->Mpl.Vector a @ "MplPrelude.assign";
 ld :: Mpl.Vector a->Mpl.Int->a @ "MplPrelude.ld";
 st :: Mpl.Vector a->Mpl.Int->a->Mpl.Vector a @ "MplPrelude.st";
 set :: Mpl.Vector a->[MplPrelude.Assign a]->Mpl.Vector a @ "MplPrelude.set";
 update :: Mpl.Vector a->[a]->Mpl.I4 @ "MplPrelude.update";
 clr_vec :: Mpl.I4->[a]->Mpl.Vector a @ "MplPrelude.clr_vec";
 array :: Mpl.I4->[MplPrelude.Assign a]->Mpl.Vector a @ "MplPrelude.array";
 vector_i4 :: [Mpl.Int]->Mpl.Vector Mpl.I4 @ "MplPrelude.vector_i4";
 vector_f8 :: [Mpl.Real {a}]->Mpl.Vector (Mpl.F8 {a}) @ "MplPrelude.vector_f8";
 vfrom :: Mpl.Vector a->[a] @ "MplPrelude.vfrom";
 replicateV :: a->Mpl.I4->Mpl.Vector a @ "MplPrelude.replicateV";
 loop_1 :: (e->a->(Mpl.NullOr ee,a))->a->Mpl.Vector e->(MplPrelude.MplVec ee,a) @ "MplPrelude.loop_1";
 import Mpl;
}
-- implementation
-- [MirrorBlocked] Update/.cctor still require generated delegate fields; the Assign `:=` type currently fails MirrorOf identity.
id value = value
const value ignored = value
as_type_of value ignored = value
head values = case values of Cons pair -> pair.Field1 | null -> tail AppException.Raise "MplPrelude.head: empty list"
tail values = case values of Cons pair -> pair.Field2 | null -> tail AppException.Raise "MplPrelude.tail: empty list"
fst pair = let tuple : Mpl.ObjectArray = pair in tuple[0]
snd pair = let tuple : Mpl.ObjectArray = pair in tuple[1]
null values = case values of Cons _ -> null | null -> True.singleton
not value = if value then null else True.singleton
maybe fallback function option = case option of null -> fallback | Just value -> tail function.Call_1(value)
swap pair = let tuple : Mpl.ObjectArray = pair in object_array([tuple[1], tuple[0]])
uncurry function pair = let tuple : Mpl.ObjectArray = pair in let saved_function : Mpl.Object = function in tail saved_function.Call_2(tuple[0], tuple[1])
curry function first second = let saved_function : Mpl.Object = function in tail saved_function.Call_1(object_array([first, second]))
flip function second first = let saved_function : Mpl.Object = function in tail saved_function.Call_2(first, second)
either left right choice = case choice of Left value -> let saved_left : Mpl.Object = left in tail saved_left.Call_1(value.Field1) | _ -> let right_value : MplPrelude.Right = choice in let saved_right : Mpl.Object = right in tail saved_right.Call_1(right_value.Field1)
abs' value = if value <. 0.0 then tail neg' value else value
min' left right = if left <. right then left else right
max' left right = if left >. right then left else right
xor left right = if left == null then if right != null then True.singleton else null else if right == null then True.singleton else null
drop_while predicate values = case values of Cons pair -> let saved_predicate : Mpl.Object = predicate in if saved_predicate.Call_1(pair.Field1) then tail drop_while predicate pair.Field2 else values | null -> null
take_while predicate values = case values of Cons pair -> let saved_predicate : Mpl.Object = predicate in if saved_predicate.Call_1(pair.Field1) != null then new Cons(pair.Field1, take_while predicate pair.Field2) else null | null -> null
length values = $length'_8505280 values 0
$length'_8505280 values count = case values of Cons pair -> tail $length'_8505280 pair.Field2 (count +. 1) | null -> count
last values = case values of Cons pair -> if pair.Field2 then tail last pair.Field2 else pair.Field1 | null -> tail AppException.Raise "MplPrelude.last: empty list"
init values = case values of Cons pair -> if pair.Field2 then new Cons(pair.Field1, init pair.Field2) else null | null -> tail AppException.Raise "MplPrelude.init: empty list"
filter predicate values = case values of Cons pair -> let saved_predicate : Mpl.Object = predicate in if saved_predicate.Call_1(pair.Field1) != null then new Cons(pair.Field1, filter predicate pair.Field2) else tail filter predicate pair.Field2 | null -> null
map function values = case values of Cons pair -> let saved_function : Mpl.Object = function in new Cons(saved_function.Call_1(pair.Field1), map function pair.Field2) | null -> null
foldl function seed values = case values of Cons pair -> tail foldl function (let saved_function : Mpl.Object = function in saved_function.Call_2(seed, pair.Field1)) pair.Field2 | null -> seed
drop count values = if count <= 0 then values else case values of Cons pair -> tail drop (count - 1) pair.Field2 | null -> null
take count values = if count <= 0 then null else case values of Cons pair -> new Cons(pair.Field1, take (count - 1) pair.Field2) | null -> null
