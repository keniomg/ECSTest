using Leopotam.EcsLite;

public class PlayerAmmoDisplaySystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<PlayerTag>().Inc<AmmoDisplayComponent>().Inc<CurrentAmmoComponent>().End();

        foreach (int entity in filter)
        {
            ref AmmoDisplayComponent display = ref world.GetPool<AmmoDisplayComponent>().Get(entity);
            ref CurrentAmmoComponent ammo = ref world.GetPool<CurrentAmmoComponent>().Get(entity);

            display.Text.text = $"Ammo: {ammo.Value}";
        }
    }
}
