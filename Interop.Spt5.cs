global using SPTushonka.Reflection.Patching;

using EFT.InventoryLogic;
using Il2CppInterop.Runtime.InteropTypes;

namespace BindInContainer;

internal static class Interop
{
    public static bool Is<T>(this Il2CppObjectBase obj) where T : Il2CppObjectBase => obj?.TryCast<T>() is not null;

    public static bool Same(Il2CppObjectBase a, Il2CppObjectBase b) => a?.Pointer == b?.Pointer;

    public static bool HasMissingParts(CompoundItem item) =>
        item.MissingVitalParts.GetEnumerator().Cast<Il2CppSystem.Collections.IEnumerator>().MoveNext();
}
