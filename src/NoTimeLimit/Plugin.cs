using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace NoTimeLimit;

// Here are some basic resources on code style and naming conventions to help
// you in your first CSharp plugin!
// https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions
// https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/identifier-names
// https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/names-of-namespaces

// This BepInAutoPlugin attribute comes from the Hamunii.BepInEx.AutoPlugin
// NuGet package, and it will generate the BepInPlugin attribute for you!
// For more info, see https://github.com/Hamunii/BepInEx.AutoPlugin
[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    // This creates a Harmony instance that will handle all our patches.
    // It's important to use your mod's unique GUID here.
    private readonly Harmony harmony = new Harmony("PeakNoTimeLimit");
    internal static ManualLogSource Log { get; private set; } = null!;

    private void Awake()
    {
        // This method is called by BepInEx when your mod is loaded.
            
            // 1. We log a message to the console to show that our mod has started.
            Logger.LogInfo("Mod 'No Time Limit' is loaded!");

            // 2. We tell Harmony to find and apply all the patches in our mod.
            harmony.PatchAll();
            Logger.LogInfo("Applying 'No Time Limit' patches.");
    }
}


// This class holds our patches for the 'Ascents' class in the game.
[HarmonyPatch]
internal class NoFogPatch
{
    // This tells Harmony we want to patch the 'get_fogEnabled' method inside the 'Ascents' class.
    // A property's "get" method is always named "get_PROPERTYNAME".
    [HarmonyPatch(typeof(Ascents), "get_fogEnabled")]
    
    // This specifies that our patch should run *after* the original method has finished.
    [HarmonyPostfix]
    
    // This is our patch method.
    // It takes the final result of the original method as a parameter.
    // The 'ref' keyword allows us to change the value of '__result'.
    static void DisableFog(ref bool __result)
    {
        // We simply change the final result to 'false', no matter what it was before.
        __result = false;
    }
}