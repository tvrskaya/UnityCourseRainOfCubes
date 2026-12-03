using UnityEngine;

public class CubeSpawner : ObjectSpawner<Cube>
{
    [SerializeField] private CubeProcessor _cubeProcessor;

    protected override void ActionOnGet(Cube cube)
    {
        cube.ResetVelocity();
        cube.SetColor(Prefab.GetColor());
        cube.MakeUntouched();

        cube.PlatformTouched += _cubeProcessor.ProcessCubeTouched;

        base.ActionOnGet(cube);
    }

    protected override void ProcessOnRelease(Cube cube)
    {
        cube.PlatformTouched -= _cubeProcessor.ProcessCubeTouched;

        base.ProcessOnRelease(cube);
    }
}
