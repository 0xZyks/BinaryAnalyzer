using System;
using System.IO;

namespace Kitchensink.Exceptions
{
    // Exception custom (sérialisation, ctor chaînés)
    public class FixtureException : Exception
    {
        public int Code { get; }
        public FixtureException() { }
        public FixtureException(string msg) : base(msg) { }
        public FixtureException(string msg, int code, Exception? inner = null) : base(msg, inner) { Code = code; }
    }

    public sealed class SpecificException : FixtureException
    {
        public SpecificException(string msg) : base(msg, 2) { }
    }

    // ---- Exception handling clauses : catch / filter / finally / fault (via using/foreach) ----
    public static class Handlers
    {
        public static int TryCatch(int x)
        {
            try { return 100 / x; }
            catch (DivideByZeroException) { return -1; }           // clause typée (TypeRef)
        }

        public static string MultiCatch(int which)
        {
            try
            {
                switch (which)
                {
                    case 0: throw new SpecificException("specific");
                    case 1: throw new FixtureException("fixture", 1);
                    case 2: throw new InvalidOperationException();
                    case 3: throw new IOException("io");
                    default: return "none";
                }
            }
            catch (SpecificException e) { return "S:" + e.Message; }        // clause TypeDef locale
            catch (FixtureException e) when (e.Code == 1) { return "F1"; }  // FILTER clause
            catch (Exception e) when (Log(e)) { return "never"; }
            catch (InvalidOperationException) { return "IOE"; }
            catch { return "other"; }                                        // catch(object)
        }

        private static bool Log(Exception e) => false;

        public static int TryFinally()
        {
            int x = 0;
            try { x = 1; }
            finally { x += 10; }                                    // FINALLY clause
            return x;
        }

        public static int Nested()
        {
            int r = 0;
            try
            {
                try
                {
                    try { throw new FixtureException("deep"); }
                    finally { r += 1; }
                }
                catch (FixtureException) { r += 10; throw; }        // rethrow
                finally { r += 100; }
            }
            catch (Exception) { r += 1000; }
            return r;
        }

        public static void UsingAndLock(object gate)
        {
            using (var ms = new MemoryStream()) { ms.WriteByte(1); }  // try/finally + Dispose
            using var ms2 = new MemoryStream();                       // using declaration
            lock (gate) { ms2.WriteByte(2); }                         // Monitor.Enter/Exit
        }

        public static void ThrowExpression(string? s)
        {
            var len = (s ?? throw new ArgumentNullException(nameof(s))).Length;
        }

        public static int LeaveFromLoop()
        {
            int i = 0;
            while (true)
            {
                try { if (++i > 5) break; }                          // leave sortant d'un try
                finally { i++; }
            }
            return i;
        }
    }
}
