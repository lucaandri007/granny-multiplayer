using MelonLoader;
using System.Reflection;
using System.Runtime.InteropServices;

// This is the core information Melon Loader looks for.
// The first parameter is the class in your mod that inherits from MelonMod.
// The second is the name of your mod.
[assembly: MelonInfo(typeof(GrannyMultiplayer.ModMain), "Granny Multiplayer", "1.0.0", "luca si regele david")]

// This tells Melon Loader that this mod is for the game "Granny: Legacy".
// This is optional but good practice.
[assembly: MelonGame("Omega Mega Gigal Intel", "Granny: Legacy")]

// General Assembly Information
[assembly: AssemblyTitle("GrannyMultiplayer")]
[assembly: AssemblyDescription("A multiplayer mod for Granny.")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("luca si regele david")]
[assembly: AssemblyProduct("GrannyMultiplayer")]
[assembly: AssemblyCopyright("Copyright © 2025")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible to COM components.
[assembly: ComVisible(false)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("8b1c4a25-38a4-470a-96da-638c9e519c6a")]

// Version information
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]