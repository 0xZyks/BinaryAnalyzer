// Fixture IL pur : couvre ce que C# ne sait pas (ou rarement) émettre.
// Assemblé avec Mono ilasm -> référence mscorlib (style .NET Framework).
// NB: Mono ilasm ignore .permissionset ; DeclSecurity est couvert par Legacy.exe.

.assembly extern mscorlib { .publickeytoken = (B7 7A 5C 56 19 34 E0 89) .ver 4:0:0:0 }

.assembly IlOnly
{
    .ver 1:0:0:0
    .hash algorithm 0x00008004
    .custom instance void [mscorlib]System.Reflection.AssemblyDescriptionAttribute::.ctor(string) = ( 01 00 0B 49 4C 20 66 69 78 74 75 72 65 00 00 )
}
.module IlOnly.dll
.module extern native.dll
.imagebase 0x10000000
.subsystem 0x0003
.corflags 0x00000001                              // ILONLY

// ---------- Données RVA (section .data / .sdata) ----------
.data RawBytes = bytearray (01 02 03 04 05 06 07 08 09 0A 0B 0C 0D 0E 0F 10)
.data RawInt  = int32(0x12345678)

// ---------- Champs et méthodes GLOBAUX (membres de <Module>) ----------
.field public static int32 GlobalCounter
.field public static valuetype Blob16 GlobalData at RawBytes     // FieldRVA
.field public static int32 GlobalInt at RawInt

.class public explicit sealed Blob16 extends [mscorlib]System.ValueType
{
    .pack 1
    .size 16
}

.method public static int32 GlobalAdd(int32 a, int32 b) cil managed
{
    .maxstack 2
    ldarg.0
    ldarg.1
    add
    ret
}

.method private static void .cctor() cil managed    // <Module>::.cctor
{
    ldc.i4 7
    stsfld int32 GlobalCounter
    ret
}

// P/Invoke vers le ModuleRef déclaré
.method public static pinvokeimpl("native.dll" as "native_fn" cdecl lasterr) int32 NativeFn(int32) cil managed preservesig { }

.namespace IlOnly
{
    // ---------- Interface + classe avec .override sous un autre nom ----------
    .class interface public abstract auto ansi IThing
    {
        .method public hidebysig newslot abstract virtual instance int32 Get() cil managed { }
    }

    .class public auto ansi beforefieldinit Exotic extends [mscorlib]System.Object implements IlOnly.IThing
    {
        // modopt / modreq custom dans les signatures de champs
        .field public int32 modopt([mscorlib]System.Runtime.CompilerServices.IsConst) ConstLike
        .field public int32 modreq([mscorlib]System.Runtime.CompilerServices.IsVolatile) VolatileField
        .field public static literal int32 Literal = int32(1234)
        .field public static literal string LitStr = "il literal"
        .field public static literal float64 LitR8 = float64(2.5)
        .field public static literal bool LitBool = bool(true)
        .field public static literal char LitChar = char(0x41)
        .field public static literal object LitNull = nullref

        .method public hidebysig specialname rtspecialname instance void .ctor() cil managed
        {
            ldarg.0
            call instance void [mscorlib]System.Object::.ctor()
            ret
        }

        // Méthode avec un nom différent qui implémente IThing::Get (MethodImpl)
        .method private hidebysig newslot virtual final instance int32 RenamedGet() cil managed
        {
            .override IlOnly.IThing::Get
            ldc.i4.s 42
            ret
        }

        // Clause FAULT + clause FILTER écrite à la main
        .method public hidebysig static int32 FaultAndFilter(int32 x) cil managed
        {
            .maxstack 3
            .locals init (int32 r)
            .try
            {
                .try
                {
                    ldarg.0
                    ldc.i4.0
                    div
                    stloc.0
                    leave.s AFTER
                }
                fault
                {
                    ldloc.0
                    ldc.i4.1
                    add
                    stloc.0
                    endfault
                }
            }
            filter
            {
                isinst [mscorlib]System.DivideByZeroException
                ldnull
                cgt.un
                endfilter
            }
            {
                pop
                ldc.i4.m1
                stloc.0
                leave.s AFTER
            }
        AFTER:
            ldloc.0
            ret
        }

        // Opcodes/préfixes rares : tail., constrained., volatile., unaligned., readonly., jmp, cpblk, initblk, ckfinite...
        .method public hidebysig static int32 TailCall(int32 n) cil managed
        {
            ldarg.0
            brtrue.s REC
            ldc.i4.0
            ret
        REC:
            ldarg.0
            ldc.i4.1
            sub
            tail.
            call int32 IlOnly.Exotic::TailCall(int32)
            ret
        }

        .method public hidebysig static string ConstrainedCall<T>(!!T x) cil managed
        {
            ldarga.s x
            constrained. !!T
            callvirt instance string [mscorlib]System.Object::ToString()
            ret
        }

        .method public hidebysig static int32 Prefixes(int32* p, uint8* dst, uint8* src) cil managed
        {
            .maxstack 3
            ldarg.1
            ldarg.2
            ldc.i4.8
            unaligned. 1
            cpblk
            ldarg.1
            ldc.i4.0
            ldc.i4.4
            volatile.
            initblk
            ldarg.0
            volatile.
            ldind.i4
            ret
        }

        .method public hidebysig static float64 Finite(float64 d) cil managed
        {
            ldarg.0
            ckfinite
            ret
        }

        .method public hidebysig static int32& ReadonlyElem(int32[] arr) cil managed
        {
            ldarg.0
            ldc.i4.0
            readonly.
            ldelema int32
            ret
        }

        .method public hidebysig static int32 Jumper(int32 a, int32 b) cil managed
        {
            jmp int32 GlobalAdd(int32, int32)        // jmp vers une méthode globale
        }

        .method public hidebysig static native int FnPtr() cil managed
        {
            ldftn int32 GlobalAdd(int32, int32)
            ret
        }

        .method public hidebysig static int32 Calli(int32 a) cil managed
        {
            ldarg.0
            ldarg.0
            ldftn int32 GlobalAdd(int32, int32)
            calli int32(int32, int32)
            ret
        }

        // vararg natif
        .method public hidebysig static vararg int32 VarSum() cil managed
        {
            .locals init (valuetype [mscorlib]System.ArgIterator it)
            ldloca.s it
            arglist
            call instance void [mscorlib]System.ArgIterator::.ctor(valuetype [mscorlib]System.RuntimeArgumentHandle)
            ldloca.s it
            call instance int32 [mscorlib]System.ArgIterator::GetRemainingCount()
            ret
        }

        // Grosse méthode avec body "fat" + table de switch
        .method public hidebysig static int32 Switch(int32 x) cil managed
        {
            .maxstack 8
            ldarg.0
            switch (L0, L1, L2, L3)
            ldc.i4.m1
            ret
        L0: ldc.i4.0
            ret
        L1: ldc.i4.s 10
            ret
        L2: ldc.i4 1000
            ret
        L3: ldc.i8 0x7FFFFFFFFFFFFFFF
            conv.ovf.i4
            ret
        }

        .method public hidebysig static float32 Floats() cil managed
        {
            ldc.r4 1.5
            ldc.r8 2.25
            conv.r4
            add
            ret
        }

    }

    // ---------- Générique avec variance + contraintes spéciales ----------
    .class interface public abstract auto ansi IVariant`2<- TIn, + TOut>
    {
        .method public hidebysig newslot abstract virtual instance !TOut Map(!TIn) cil managed { }
    }

    .class public auto ansi beforefieldinit Constrained`1<class .ctor ([mscorlib]System.IDisposable) T> extends [mscorlib]System.Object
    {
    }

    // ---------- Event / Property "à la main" avec .other ----------
    .class public auto ansi beforefieldinit Manual extends [mscorlib]System.Object
    {
        .field private int32 _v
        .method public hidebysig specialname instance int32 get_V() cil managed { ldarg.0 ldfld int32 IlOnly.Manual::_v ret }
        .method public hidebysig specialname instance void set_V(int32) cil managed { ldarg.0 ldarg.1 stfld int32 IlOnly.Manual::_v ret }
        .method public hidebysig specialname instance void reset_V() cil managed { ret }
        .property instance int32 V()
        {
            .get instance int32 IlOnly.Manual::get_V()
            .set instance void IlOnly.Manual::set_V(int32)
            .other instance void IlOnly.Manual::reset_V()   // MethodSemantics Other
        }

        .method public hidebysig specialname instance void add_E(class [mscorlib]System.EventHandler) cil managed { ret }
        .method public hidebysig specialname instance void remove_E(class [mscorlib]System.EventHandler) cil managed { ret }
        .method public hidebysig specialname instance void raise_E(object, class [mscorlib]System.EventArgs) cil managed { ret }
        .event [mscorlib]System.EventHandler E
        {
            .addon instance void IlOnly.Manual::add_E(class [mscorlib]System.EventHandler)
            .removeon instance void IlOnly.Manual::remove_E(class [mscorlib]System.EventHandler)
            .fire instance void IlOnly.Manual::raise_E(object, class [mscorlib]System.EventArgs)   // MethodSemantics Fire
        }
    }
}
