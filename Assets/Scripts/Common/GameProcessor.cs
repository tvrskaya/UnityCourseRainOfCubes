using UnityEngine;

public class GameProcessor : MonoBehaviour
{
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private BombSpawner _bombSpawner;

    private void OnEnable()
    {
        _cubeSpawner.ObjectRemoved += ProcessCubeDestroyed;
    }

    private void OnDisable()
    {
        _cubeSpawner.ObjectRemoved -= ProcessCubeDestroyed;
    }

    private void ProcessCubeDestroyed(Vector3 position)
    {
        _bombSpawner.SpawnInPosition(position);
    }
}
