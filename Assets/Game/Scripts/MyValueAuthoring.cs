using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

public class MyValueAuthoring : MonoBehaviour
{
    public class Baker : Baker<MyValueAuthoring>
    {
        public override void Bake(MyValueAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new MyValue());
        }
    }
}

// [GhostComponent]
public struct MyValue : IComponentData
{
    [GhostField] public int value;
}