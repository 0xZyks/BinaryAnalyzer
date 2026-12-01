using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Kitchensink.Structs;

namespace Kitchensink.UnsafeCode
{
    public unsafe class PointerFun
    {
        public int* RawField;                       // PTR dans la sig de champ
        public void** DoublePtr;
        public Point* StructPtr;
        public static delegate*<void> FnField;

        public static int SumWithPointers(int[] arr)
        {
            int sum = 0;
            fixed (int* p = arr)                    // pinned local
            {
                int* end = p + arr.Length;
                for (int* cur = p; cur < end; cur++)
                    sum += *cur;
            }
            return sum;
        }

        public static void StringFixed(string s)
        {
            fixed (char* c = s)                     // GetPinnableReference / OffsetToStringData
            {
                char first = c[0];
            }
        }

        public static int Stackalloc()
        {
            byte* buf = stackalloc byte[64];        // localloc
            for (int i = 0; i < 64; i++) buf[i] = (byte)i;
            return buf[63];
        }

        public static int SizeOfs() => sizeof(Point) + sizeof(Union) + sizeof(PackedStruct) + sizeof(FixedBuffers);

        public static void StructPointer()
        {
            Point pt = new(1, 2);
            Point* pp = &pt;                        // ldloca + conv.u
            pp->X = 10;                             // ->
            (*pp).Y = 20;
            nint n = (nint)pp;                      // native int
            nuint un = (nuint)n;
            void* v = pp;
            IntPtr ip = new IntPtr(v);
        }

        public static void FixedBuffer()
        {
            FixedBuffers fb = default;
            fb.Bytes[3] = 0xFF;
            fb.Chars[0] = 'x';
        }

        public static void Memory()
        {
            IntPtr mem = Marshal.AllocHGlobal(32);
            try
            {
                Unsafe.InitBlock((void*)mem, 0, 32);       // System.Runtime.CompilerServices.Unsafe
                *(long*)mem = 0x1122334455667788;
                ref byte r = ref Unsafe.AsRef<byte>((void*)mem);
                Span<byte> span = new Span<byte>((void*)mem, 32);
            }
            finally { Marshal.FreeHGlobal(mem); }
        }

        public static unsafe void ArgList(__arglist)       // vararg (VARARG calling convention)
        {
            var it = new ArgIterator(__arglist);
            while (it.GetRemainingCount() > 0) TypedReference.ToObject(it.GetNextArg());
        }

        public static void CallArgList() => ArgList(__arglist(1, "two", 3.0));   // MemberRef vararg

        public static int TypedRef()
        {
            int x = 5;
            TypedReference tr = __makeref(x);              // mkrefany
            Type t = __reftype(tr);                        // refanytype
            return __refvalue(tr, int);                    // refanyval
        }
    }

    // ---- P/Invoke : table ImplMap + ModuleRef ----
    public static class NativeMethods
    {
        [DllImport("libc", EntryPoint = "getpid", CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetPid();

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true)]
        public static extern IntPtr LoadLibraryW(string lpFileName);

        [DllImport("user32.dll", CharSet = CharSet.Auto, BestFitMapping = false, ThrowOnUnmappableChar = true)]
        public static extern int MessageBox(IntPtr hWnd, [MarshalAs(UnmanagedType.LPTStr)] string text,
                                            string caption, uint type);

        [DllImport("libc", CallingConvention = CallingConvention.StdCall, PreserveSig = false)]
        public static extern void WithMarshal(
            [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] int[] arr, int len,
            [In, Out] ref NativeInterop data,
            [MarshalAs(UnmanagedType.FunctionPtr)] Action cb,
            [MarshalAs(UnmanagedType.Interface)] object com,
            [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] string[] sa,
            [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(object), MarshalCookie = "cookie")] object custom);

        [DllImport("libc")]
        [return: MarshalAs(UnmanagedType.I1)]               // FieldMarshal sur le Param 0 (return)
        public static extern bool ReturnsBool();

        [DllImport("libc", EntryPoint = "#42")]             // import par ordinal
        public static extern void ByOrdinal();

        [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static int Callback(int x) => x;
    }

    public static partial class SourceGenInterop
    {
        [LibraryImport("libc", EntryPoint = "strlen", StringMarshalling = StringMarshalling.Utf8)]
        internal static partial nuint StrLen(string s);     // source-generated stub
    }

    // ---- MethodImplAttributes : InternalCall, NoInlining, AggressiveOptimization, Synchronized... ----
    public class ImplFlags
    {
        [MethodImpl(MethodImplOptions.NoInlining)] public void NoInline() { }
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public int Inline() => 1;
        [MethodImpl(MethodImplOptions.AggressiveOptimization)] public void Opt() { }
        [MethodImpl(MethodImplOptions.Synchronized)] public void Synced() { }
        [MethodImpl(MethodImplOptions.NoOptimization)] public void NoOpt() { }
        [MethodImpl(MethodImplOptions.InternalCall)] public extern void InternalCall();
        [SkipLocalsInit] public unsafe void SkipInit() { byte* b = stackalloc byte[16]; }
    }
}
