using Il2CppInterop.Runtime;
using Il2CppQuantum;

namespace WickedTools.GameIntegration;

// Use the registered, non-generic Quantum API. Only copy data during this verified tick.
// Some generic TryGet<T> specializations are absent from the shipped AOT player.
internal static unsafe class ComponentReader
{
    private static class Component<T>
    {
        internal static readonly int Index = Resolve();

        private static int Resolve()
        {
            var type = Il2CppType.Of<T>();
            int index = ComponentTypeId.GetComponentIndex(type);
            if (index <= 0 || ComponentTypeId.GetComponentType(index).FullName != type.FullName)
                throw new NotSupportedException(typeof(T).Name);
            return index;
        }
    }

    internal static bool Has<T>(Frame frame, EntityRef entity) =>
        frame.IsVerified && frame.Exists(entity) && frame.Has(entity, Component<T>.Index);

    internal static bool Read<T>(Frame frame, EntityRef entity, out T value) where T : unmanaged
    {
        value = default;
        if (!Has<T>(frame,entity)) return false;
        int index = Component<T>.Index;
        if (ComponentTypeId.GetComponentSize(index) != sizeof(T)) throw new NotSupportedException(typeof(T).Name);
        void* component = frame.GetPointer(entity,index);
        if (component == null) return false;
        value = *(T*)component;
        return true;
    }

    internal static void Set<T>(Frame frame, EntityRef entity, T value) where T : unmanaged
    {
        int index = Component<T>.Index;
        if (!frame.IsVerified || !frame.Exists(entity) || ComponentTypeId.GetComponentSize(index) != sizeof(T))
            throw new InvalidOperationException($"Cannot update {typeof(T).Name}");
        frame.Set(entity, index, &value);
    }

    internal static void RemoveEffects(Frame frame, EntityRef entity)
    {
        if (Has<ItemEnchantmentComponent>(frame, entity))
            frame.Remove(entity, Component<ItemEnchantmentComponent>.Index);
    }

    // Interop only generates the first field of some inline arrays. Use the complete
    // native length confirmed by both the generated game constant and Quantum.
    private static int BufferIndex<T>(int size) where T : unmanaged
    {
        int index = Component<T>.Index;
        if (size <= 0 || size < sizeof(T) || ComponentTypeId.GetComponentSize(index) != size)
            throw new NotSupportedException($"Layout {typeof(T).Name}, managed {sizeof(T)}, game {size}, registered {ComponentTypeId.GetComponentSize(index)}");
        return index;
    }

    internal static byte[]? ReadBuffer<T>(Frame frame, EntityRef entity, int size) where T : unmanaged
    {
        if (!Has<T>(frame, entity)) return null;
        void* source = frame.GetPointer(entity, BufferIndex<T>(size));
        if (source == null) throw new InvalidOperationException(typeof(T).Name);
        return new ReadOnlySpan<byte>(source, size).ToArray();
    }

    internal static void SetWeaponRune(Frame frame, EntityRef entity, int slot, RuneDataRef rune)
    {
        // SetRune takes a native component pointer. Never marshal the inline slots by value.
        if (!Has<WeaponComponent>(frame,entity)) throw new InvalidOperationException("Missing weapon");
        int index=BufferIndex<WeaponComponent>(WeaponComponent.SIZE);
        var weapon=(WeaponComponent*)frame.GetPointer(entity,index);
        if (weapon==null) throw new InvalidOperationException("Missing weapon component");
        RunesAPI.Weapon.SetRune(frame,weapon,slot,rune);
    }

    internal static void SetWeapon(Frame frame, EntityRef entity, byte[] snapshot)
    {
        int size=WeaponComponent.SIZE;
        if (snapshot.Length!=size || !Has<WeaponComponent>(frame,entity))
            throw new InvalidOperationException("Invalid weapon snapshot");
        int index=BufferIndex<WeaponComponent>(size);
        fixed (byte* data=snapshot) frame.Set(entity,index,data);
    }

    internal static void SetEffects(Frame frame, EntityRef entity, byte[] snapshot)
    {
        int size = ItemEnchantmentComponent.SIZE;
        if (!frame.IsVerified || !frame.Exists(entity) || snapshot.Length != size)
            throw new InvalidOperationException("Invalid effects snapshot");
        int index = BufferIndex<ItemEnchantmentComponent>(size);
        fixed (byte* data = snapshot) frame.Set(entity, index, data);
    }

    // Refresh on the same verified tick, before applying temporary base offsets.
    internal static bool Recalculate(Frame frame,EntityRef entity)
    {
        if (!Read<ItemComponent>(frame,entity,out _) || !Has<ItemStatsComponent>(frame,entity)) return false;
        bool enchanted=Has<ItemEnchantmentComponent>(frame,entity);
        var item=(ItemComponent*)frame.GetPointer(entity,Component<ItemComponent>.Index);
        var stats=(ItemStatsComponent*)frame.GetPointer(entity,BufferIndex<ItemStatsComponent>(ItemStatsComponent.SIZE));
        var effects=enchanted ? (ItemEnchantmentComponent*)frame.GetPointer(entity,
            BufferIndex<ItemEnchantmentComponent>(ItemEnchantmentComponent.SIZE)) : null;
        if (item==null || stats==null || (enchanted && effects==null)) return false;
        ItemStatsSystem.UpdateItemStats(frame,entity,item,stats,effects);
        return true;
    }

    internal static void SetStats(Frame frame, EntityRef entity, byte[] snapshot)
    {
        int size = ItemStatsComponent.SIZE;
        if (snapshot.Length != size || !Has<ItemStatsComponent>(frame, entity))
            throw new InvalidOperationException("Invalid stats snapshot");
        int index = BufferIndex<ItemStatsComponent>(size);
        fixed (byte* data = snapshot) frame.Set(entity, index, data);
        if (!Has<ItemStatsComponent>(frame, entity)) throw new InvalidOperationException("Missing stats");
        var current = (ItemStatsComponent*)frame.GetPointer(entity, index);
        if (current == null) throw new InvalidOperationException("Missing stats");
        ItemStatsSystem.OnItemStatsUpdated(frame, entity, current);
    }

    internal static T? Copy<T>(Frame frame, EntityRef entity, int size, Func<nint,T> wrap)
        where T : Il2CppSystem.ValueType
    {
        if (!Has<T>(frame,entity)) return null;
        int index = Component<T>.Index;
        if (size <= 0 || ComponentTypeId.GetComponentSize(index) != size) return null;
        void* component = frame.GetPointer(entity,index);
        if (component == null) return null;
        nint boxed = IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<T>.NativeClassPtr, (nint)component);
        return boxed == 0 ? null : wrap(boxed);
    }
}
