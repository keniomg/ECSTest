using Leopotam.EcsLite;
using UnityEngine;

public class EntityView : MonoBehaviour
{
    public EcsPackedEntity PackedEntity { get; private set; }

    public void Init(EcsWorld world, int entity)
    {
        PackedEntity = world.PackEntity(entity);
    }
}
