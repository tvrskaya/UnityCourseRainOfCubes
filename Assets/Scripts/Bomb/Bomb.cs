using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using Random = UnityEngine.Random;

public class Bomb : MonoBehaviour
{
    private static readonly int MaxExplosionTime = 5;
    private static readonly int MinExplosionTime = 2;
    private const float ExplosionRadius = 5f;

    [SerializeField, Min(0f)] private float _explosionForce = 10f;

    private int _explosionTime;
    private Coroutine _coroutine;

    public event Action<Bomb> BombExploded;

    private void Awake()
    {
        _explosionTime = Random.Range(MinExplosionTime, MaxExplosionTime);
    }

    public void OnEnable()
    {
        _coroutine = StartCoroutine(DetonationRoutine());
    }

    public void OnDisable()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    private void Explode()
    {
        Vector3 explosionPosition = transform.position;
        Collider[] colliders = Physics.OverlapSphere(
            explosionPosition,
            ExplosionRadius,
            Physics.AllLayers,
            QueryTriggerInteraction.Ignore);
        HashSet<Rigidbody> affectedBodies = new HashSet<Rigidbody>();

        foreach (Collider collider in colliders)
        {
            Rigidbody body = collider.attachedRigidbody;

            if (body == null || body.isKinematic || body.transform == transform || !affectedBodies.Add(body))
            {
                continue;
            }

            body.AddExplosionForce(_explosionForce, explosionPosition, ExplosionRadius, 0f, ForceMode.Impulse);
        }

        BombExploded?.Invoke(this);
    }

    private IEnumerator DetonationRoutine()
    {
        var fader = gameObject.AddComponent<BombFader>();
        fader.Initialize(_explosionTime);

        yield return new WaitForSeconds(_explosionTime);

        Destroy(fader);
        
        Explode();

        _coroutine = null;
    }
}
