using System.Collections;
using System;
using UnityEngine;
using UnityEngine.Pool;

public class Objectpawner<PrefabT> : MonoBehaviour where PrefabT: Component 
{
    [SerializeField] private PrefabT _prefab;
    [SerializeField] private int _poolCapacity = 10;
    [SerializeField] private int _poolMaxSize = 10;

    private ObjectPool<PrefabT> _objectsPool;

    public event Action ObjectCreated;
    public event Action<PrefabT> ObjectSpawned;
    public event Action<Vector3> ObjectRemoved;

    private void Awake()
    {
        _objectsPool = new ObjectPool<PrefabT>(
            createFunc: () => CreateObject(),
            actionOnGet: (PrefabT obj) => ActionOnGet(obj.gameObject),
            actionOnRelease: (PrefabT obj) => ProcessOnRelease(obj.gameObject),
            actionOnDestroy: (PrefabT obj) => ProcessOnDestroy(obj.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize
        );
    }

    public PrefabT SpawnInPosition(Vector3 position)
    {
        var obj = _objectsPool.Get();
        obj.transform.position = position;

        ObjectSpawned?.Invoke(obj);

        return obj;
    }   

    public void Remove(PrefabT instance)
    {
        Vector3 position = instance.transform.position;

        _objectsPool.Release(instance);
        ObjectRemoved?.Invoke(position);
    }

    public void RemoveDelayed(PrefabT obj, float delay)
    {
        StartCoroutine(RemoveDelayedRoutine(obj, delay));
    }

    private IEnumerator RemoveDelayedRoutine(PrefabT obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        Remove(obj);
    }

    protected virtual void ActionOnGet(GameObject obj)
    {
        obj.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        obj.transform.position = Vector3.zero;
        obj.transform.rotation = Quaternion.identity;

        obj.SetActive(true);
        obj.GetComponent<Renderer>().material.color = _prefab.GetComponent<Renderer>().sharedMaterial.color;
    }

    private void ProcessOnRelease(GameObject obj)
    {
        obj.gameObject.SetActive(false);
    }

    private void ProcessOnDestroy(GameObject obj)
    {
        Destroy(obj);
    }

    private PrefabT CreateObject()
    {
        ObjectCreated?.Invoke();
        return Instantiate(_prefab);
    }
}
