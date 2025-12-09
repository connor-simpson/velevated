using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using VElevated.Player;
using VampireCommandFramework;

namespace VElevated;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("gg.deca.VampireCommandFramework")]
[BepInDependency("trodi.Bloody.Core")]

public class Plugin : BasePlugin
{

    Harmony _harmony;


    public override void Load()
    {

        // Plugin startup logic
        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} version {MyPluginInfo.PLUGIN_VERSION} is loaded!");

        // Harmony patching
        _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        _harmony.PatchAll(System.Reflection.Assembly.GetExecutingAssembly());

        // Listen for player events
        PlayerEvents.Listen();

        // Register all commands in the assembly with VCF
        CommandRegistry.RegisterAll();
    }


    public override bool Unload()
    {

        PlayerEvents.Unlisten();
        CommandRegistry.UnregisterAssembly();
        _harmony?.UnpatchSelf();
        return true;
    }

}
