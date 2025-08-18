using Leopotam.EcsLite;
using TMPro;
using UnityEngine;

public class AmmoDropSpawnSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<AmmoTag>().Inc<AmmoAmountComponent>()
            .Inc<AmmoPositionComponent>().Exc<AmmoDropSpawnedEvent>().End();

        foreach (var entity in filter)
        {
            SpawnAmmoDrop(systems, world, entity);
        }
    }

    private void SpawnAmmoDrop(IEcsSystems systems, EcsWorld world, int entity)
    {
        GameObject ammoObject = GetAmmoObjectFromPool(systems);
        ammoObject.SetActive(false);

        SetupAmmoObjectComponents(world, entity, ammoObject);
        SetAmmoObjectPosition(world, entity, ammoObject);

        int ammoAmount = CalculateRandomAmmoAmount(systems);
        SetAmmoAmount(world, entity, ammoObject, ammoAmount);

        MarkAsSpawned(world, entity);
        ammoObject.SetActive(true);
    }

    private GameObject GetAmmoObjectFromPool(IEcsSystems systems)
    {
        return systems.GetShared<SharedData>().AmmoDropPool.Get();
    }

    private void SetupAmmoObjectComponents(EcsWorld world, int entity, GameObject ammoObject)
    {
        AmmoDropView view = ammoObject.TryGetComponent(out AmmoDropView ammoView) ? ammoView : null;
        var collider = ammoObject.GetComponent<Collider2D>();
        var entityView = ammoObject.GetComponent<EntityView>() ?? ammoObject.AddComponent<EntityView>();

        entityView.Init(world, entity);

        world.GetPool<ColliderComponent>().Get(entity).Value = collider;
        world.GetPool<ViewComponent>().Get(entity).Object = ammoObject;
    }

    private void SetAmmoObjectPosition(EcsWorld world, int entity, GameObject ammoObject)
    {
        ammoObject.transform.position = world.GetPool<AmmoPositionComponent>().Get(entity).Value;
    }

    private int CalculateRandomAmmoAmount(IEcsSystems systems)
    {
        int minimumDrop = systems.GetShared<SharedData>().StaticData.AmmoDropData.MinimumDropValue;
        int maximumDrop = systems.GetShared<SharedData>().StaticData.AmmoDropData.MaximumDropValue;

        return Random.Range(minimumDrop, maximumDrop);
    }

    private void SetAmmoAmount(EcsWorld world, int entity, GameObject ammoObject, int ammoAmount)
    {
        world.GetPool<AmmoAmountComponent>().Get(entity).Value = ammoAmount;
        world.GetPool<AmmoDropDisplayComponent>().Get(entity).Text = ammoObject.GetComponentInChildren<TextMeshProUGUI>();
        world.GetPool<AmmoDropDisplayComponent>().Get(entity).Text.SetText(ammoAmount.ToString());

        if (ammoObject.TryGetComponent(out AmmoDropView view))
        {
            view.Text.text = ammoAmount.ToString();
        }
    }

    private void MarkAsSpawned(EcsWorld world, int entity)
    {
        world.GetPool<AmmoDropSpawnedEvent>().Add(entity);
    }
}