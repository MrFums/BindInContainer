using System.Linq;
using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;

namespace BindInContainer;

internal static class ContainerBinding
{
    private static readonly string[] Slots = ["SecuredContainer", "TacticalVest", "Pockets"];

    public static bool CanBind(InventoryController controller, Item item)
    {
        if (!Plugin.Enabled.Value)
        {
            return false;
        }

        if (!item.Is<Meds>() && !item.Is<FoodDrink>() && !item.Is<ThrowWeap>() && !item.Is<Weapon>()
            && !item.Is<Compass>() && !item.Is<PortableRangeFinder>() && !item.Is<RadioTransmitter>()
            && item.GetItemComponent<KnifeComponent>() == null)
        {
            return false;
        }

        var compound = item.TryCast<CompoundItem>();
        if (compound != null && Interop.HasMissingParts(compound))
        {
            return false;
        }

        var address = item.CurrentAddress;
        while (address != null && !address.Is<OwnerItself>())
        {
            var parent = address.Container.ParentItem;
            if (Interop.Same(parent, controller.Inventory.Equipment))
            {
                var slot = address.Container.TryCast<Slot>();
                return slot != null
                    && !Interop.Same(slot.ContainedItem, item)
                    && Slots.Contains(slot.ID)
                    && controller.Examined(item);
            }

            address = parent.CurrentAddress;
        }

        return false;
    }
}

internal class BindablePlacePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(InventoryController), nameof(InventoryController.IsAtBindablePlace));

    [PatchPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(InventoryController __instance, Item item, ref bool __result)
    {
        __result = __result || ContainerBinding.CanBind(__instance, item);
    }
}

internal class ReachablePlacePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(InventoryController), nameof(InventoryController.IsAtReachablePlace));

    [PatchPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(InventoryController __instance, Item item, ref bool __result)
    {
        __result = __result || ContainerBinding.CanBind(__instance, item);
    }
}
