using TMPro;
using UnityEngine;

public class ObjectsCount<PrefabT> : MonoBehaviour where PrefabT: Component 
{
    [SerializeField] private TMP_Text _spawnedCountLabel;
    [SerializeField] private TMP_Text _createdCountLabel;
    [SerializeField] private TMP_Text _activeCountLabel;
    [SerializeField] private Objectpawner<PrefabT> _spawner;

    private int _spawnedObjects;
    private int _createdObjects;
    private int _activeObjects;

    private void OnEnable()
    {
        _spawner.ObjectCreated += ProcessObjectCreated;
        _spawner.ObjectRemoved += ProcessObjectRemoved;
        _spawner.ObjectSpawned += ProcessObjectSpawned;
    }

    private void OnDisable()
    {
        _spawner.ObjectCreated -= ProcessObjectCreated;
        _spawner.ObjectSpawned -= ProcessObjectSpawned;
        _spawner.ObjectRemoved -= ProcessObjectRemoved;  
    }

    private void ProcessObjectCreated()
    {
        _createdCountLabel.text = $"{_createdObjects++}";
    }

    private void ProcessObjectSpawned(PrefabT _)
    {
        _spawnedCountLabel.text = $"{_spawnedObjects++}";
        _activeCountLabel.text = $"{_activeObjects++}";
    }

    private void ProcessObjectRemoved(Vector3 _)
    {
        _activeCountLabel.text = $"{_activeObjects--}";
    }
}
