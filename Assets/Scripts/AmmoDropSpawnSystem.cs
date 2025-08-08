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
            GameObject ammoObject = systems.GetShared<SharedData>().AmmoDropPool.Get();
            ammoObject.SetActive(false);
            AmmoDropView view = ammoObject.TryGetComponent(out AmmoDropView ammoView) ? ammoView : null;
            var collider = ammoObject.GetComponent<Collider2D>();
            var entityView = ammoObject.GetComponent<EntityView>();

            if (entityView == null)
                entityView = ammoObject.AddComponent<EntityView>();

            entityView.Init(world, entity);

            world.GetPool<ColliderComponent>().Get(entity).Value = collider;
            world.GetPool<ViewComponent>().Get(entity).Object = ammoObject;
            ammoObject.transform.position = world.GetPool<AmmoPositionComponent>().Get(entity).Value;
            ammoObject.SetActive(true);
            int minimumDrop = systems.GetShared<SharedData>().StaticData.AmmoDropData.MinimumDropValue;
            int maximumDrop = systems.GetShared<SharedData>().StaticData.AmmoDropData.MaximumDropValue;
            int ammoAmount = Random.Range(minimumDrop, maximumDrop);

            world.GetPool<AmmoAmountComponent>().Get(entity).Value = ammoAmount;
            world.GetPool<AmmoDropDisplayComponent>().Get(entity).Text = ammoObject.GetComponentInChildren<TextMeshProUGUI>();
            world.GetPool<AmmoDropDisplayComponent>().Get(entity).Text.SetText(ammoAmount.ToString());
            view.Text.text = ammoAmount.ToString();

            world.GetPool<AmmoDropSpawnedEvent>().Add(entity);
        }
    }
}