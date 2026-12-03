// Fixture "style .NET Framework" : compilé contre mscorlib 4.x (Legacy.csproj, net48).
// Couvre DeclSecurity (permission sets binaires), mscorlib comme corlib, Win32 resources, etc.
using System;
using System.Reflection;
using System.Security;
using System.Security.Permissions;

[assembly: AssemblyTitle("Legacy fixture")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.0.1.0")]
[assembly: SecurityRules(SecurityRuleSet.Level1)]

namespace Legacy
{
    [SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]             // DeclSecurity sur TypeDef
    [FileIOPermission(SecurityAction.InheritanceDemand, Read = @"C:\temp")]
    public class SecuredType
    {
        [SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.Execution)]  // DeclSecurity sur MethodDef
        [ReflectionPermission(SecurityAction.LinkDemand, Unrestricted = true)]
        public void Secured() { }

        [PermissionSet(SecurityAction.Deny, Unrestricted = false)]
        public static int Other(int x) { return x + 1; }
    }

    public class Program
    {
        public static void Main()
        {
            Console.WriteLine(SecuredType.Other(41));
        }
    }
}
