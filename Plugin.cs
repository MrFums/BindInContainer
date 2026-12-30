using BepInEx;
using BepInEx.Configuration;
#if SPT5
using BepInEx.Unity.IL2CPP;
#endif

namespace BindInContainer;

[BepInPlugin("com.fums.bindincontainer", "Fums-BindInContainer", "1.1.0")]
#if SPT5
[BepInDependency("com.sptushonka.core")]
public class Plugin : BasePlugin
#else
[BepInDependency("com.SPT.core")]
public class Plugin : BaseUnityPlugin
#endif
{
    internal static ConfigEntry<bool> Enabled;

#if SPT5
    public override void Load()
#else
    private void Awake()
#endif
    {
        Enabled = Config.Bind("General", "Bind in secure container and pouches", true, "Allow binding items kept in the secure container, or in a pouch inside the secure container, rig or pockets.");

        new BindablePlacePatch().Enable();
        new ReachablePlacePatch().Enable();
    }
}
