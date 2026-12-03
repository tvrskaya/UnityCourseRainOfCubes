using UnityEngine;
using System;

public class Cube : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Rigidbody _rigidbody;

    public event Action<Cube> PlatformTouched;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Platform>(out _))
        {
            PlatformTouched?.Invoke(this);
        }
    }

    public bool IsTouched { get; private set; } = false;

    public void MakeTouched()
    {
        IsTouched = true;
    }

    public void MakeUntouched()
    {
        IsTouched = false;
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
}
