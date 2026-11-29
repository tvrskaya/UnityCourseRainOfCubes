using UnityEngine;

public class CubeSpawner : Objectpawner<Cube>
{
    protected override void ActionOnGet(GameObject obj)
    {
        base.ActionOnGet(obj);
        if (obj.TryGetComponent<ProcessedCube>(out var component))
            Destroy(component);
    }
}
