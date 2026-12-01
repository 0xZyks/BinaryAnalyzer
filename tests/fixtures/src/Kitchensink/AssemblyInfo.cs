using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Custom attributes sur l'assembly et le module (Parent = Assembly / Module)
[assembly: InternalsVisibleTo("Kitchensink.Tests")]
[assembly: ComVisible(false)]
[assembly: Guid("6f1c3a2e-9b4d-4e8a-a1f2-0123456789ab")]
[assembly: AssemblyMetadata("Fixture", "odnlib")]
[assembly: ExternalLib.ExternalMarker("assembly-level", Level = 42)]
[module: Kitchensink.Attributes.ModuleTag("module-level")]
[module: DefaultCharSet(CharSet.Unicode)]
