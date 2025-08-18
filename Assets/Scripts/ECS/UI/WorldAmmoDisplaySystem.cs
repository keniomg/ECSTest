using Leopotam.EcsLite;

public class WorldAmmoDisplaySystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<AmmoTag>().Inc<AmmoDropDisplayComponent>().Inc<AmmoAmountComponent>().End();

        foreach (int entity in filter)
        {
            ref AmmoDropDisplayComponent display = ref world.GetPool<AmmoDropDisplayComponent>().Get(entity);
            ref AmmoAmountComponent ammo = ref world.GetPool<AmmoAmountComponent>().Get(entity);

            display.Text.text = ammo.Value.ToString();
        }
    }
}
