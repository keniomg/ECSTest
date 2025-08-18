using Leopotam.EcsLite;

public struct CollisionEvent
{
    public EcsPackedEntity OwnEntity;
    public EcsPackedEntity OtherEntity;
    public CollisionType Type;
}
