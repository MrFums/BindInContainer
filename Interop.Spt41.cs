global using SPT.Reflection.Patching;

using System.Linq;
using EFT.InventoryLogic;

namespace BindInContainer;

internal static class Interop
{
    public static T TryCast<T>(this object obj) where T : class => obj as T;

    public static bool Is<T>(this object obj) where T : class => obj is T;

    public static bool Same(object a, object b) => a == b;

    public static bool HasMissingParts(CompoundItem item) => item.MissingVitalParts.Any();
}
