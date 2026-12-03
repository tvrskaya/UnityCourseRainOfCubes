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
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private BombFader _bombFader;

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

    public void ResetVelocity()
    {
        _rigidbody.linearVelocity = Vector3.zero;
    }

    public void SetColor(Color color)
    {
        _renderer.material.color = color;
    }

    public Color GetColor()
    {
        return _renderer.sharedMaterial.color;
    }

    private void Explode()
    {
        Exploder.Explode(transform.position,
                        ExplosionRadius,
                        Physics.AllLayers,
                        _explosionForce,
                        _rigidbody);

        BombExploded?.Invoke(this);
    }

    private IEnumerator DetonationRoutine()
    {
        _bombFader.StartFade(_explosionTime);

        yield return new WaitForSeconds(_explosionTime);

        Explode();

        _coroutine = null;
    }
}
