using UnityEngine;

public class BombProcessor : MonoBehaviour
{
    [SerializeField] private BombSpawner _bombSpawner;

    private void OnEnable()
    {
        _bombSpawner.ObjectSpawned += ProcessBombSpawned;
    }

    private void OnDisable()
    {
        _bombSpawner.ObjectSpawned -= ProcessBombSpawned;
    }

    private void ProcessBombSpawned(Bomb bomb)
    {
        bomb.BombExploded += ProcessBombExploded;
    }

    private void ProcessBombExploded(Bomb bomb)
    {
        bomb.BombExploded -= ProcessBombExploded;
        _bombSpawner.Remove(bomb);
    }
}
