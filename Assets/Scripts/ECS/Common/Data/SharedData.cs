using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class SharedData
{
    public ObjectPool<GameObject> BulletPool;
    public List<IObjectPool<GameObject>> ZombiePools;
    public ObjectPool<GameObject> AmmoDropPool;
    public StaticData StaticData;
    public SceneData SceneData;
}
