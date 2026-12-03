using System.Collections;
using System;
using UnityEngine;
using UnityEngine.Pool;

public class ObjectSpawner<TPrefab> : MonoBehaviour where TPrefab : Component
{
    [SerializeField] private TPrefab _prefab;
    [SerializeField] private int _poolCapacity = 10;
    [SerializeField] private int _poolMaxSize = 10;

    private ObjectPool<TPrefab> _objectsPool;

    public event Action ObjectCreated;
    public event Action<TPrefab> ObjectSpawned;
    public event Action<Vector3> ObjectRemoved;

    private void Awake()
    {
        _objectsPool = new ObjectPool<TPrefab>(
            createFunc: () => CreateObject(),
            actionOnGet: ActionOnGet,
            actionOnRelease: (TPrefab obj) => ProcessOnRelease(obj),
            actionOnDestroy: (TPrefab obj) => ProcessOnDestroy(obj),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize
        );
    }

    public int SpawnedObjects { get; private set; }
    public int CreatedObjects { get; private set; }
    public int ActiveObjects { get; private set; }

    public TPrefab SpawnInPosition(Vector3 position)
    {
        var obj = _objectsPool.Get();
        obj.transform.position = position;

        ProcessObjectSpawned(obj);

        return obj;
    }   

    public void Remove(TPrefab instance)
    {
        Vector3 position = instance.transform.position;

        _objectsPool.Release(instance);
        ProcessObjectRemoved(position);
    }

    public void RemoveDelayed(TPrefab obj, float delay)
    {
        StartCoroutine(RemoveDelayedRoutine(obj, delay));
    }

    private IEnumerator RemoveDelayedRoutine(TPrefab obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        Remove(obj);
    }

    protected TPrefab Prefab => _prefab;

    protected virtual void ActionOnGet(TPrefab instance)
    {
        instance.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        instance.gameObject.SetActive(true);
    }

    protected virtual void ProcessOnRelease(TPrefab obj)
    {
        obj.gameObject.SetActive(false);
    }

    private void ProcessOnDestroy(TPrefab obj)
    {
        Destroy(obj.gameObject);
    }

    private TPrefab CreateObject()
    {
        TPrefab instance = Instantiate(_prefab);

        ProcessObjectCreated();

        return instance;
    }

    private void ProcessObjectCreated()
    {
        ++CreatedObjects;
        ObjectCreated?.Invoke();
    }

    private void ProcessObjectSpawned(TPrefab obj)
    {
        ++SpawnedObjects;
        ++ActiveObjects;

        ObjectSpawned?.Invoke(obj);
    }

    private void ProcessObjectRemoved(Vector3 position)
    {
        --ActiveObjects;

        ObjectRemoved?.Invoke(position);
    }
}
