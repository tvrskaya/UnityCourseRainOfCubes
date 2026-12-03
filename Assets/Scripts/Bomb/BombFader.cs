using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class BombFader : MonoBehaviour
{
    private static readonly float MinAlpha = 0f;

    private Material _material;
    private Coroutine _fadeCoroutine;
    private float _initialAlpha;
    
    private void Awake()
    {
        _material = GetComponent<Renderer>().material;
        _initialAlpha = _material.color.a;
    }

    private void OnDisable()
    {
        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = null;
        }

        SetAlpha(_initialAlpha);
    }

    public void StartFade(float time)
    {
        if (_fadeCoroutine != null)
            StopCoroutine(_fadeCoroutine);

        _fadeCoroutine = StartCoroutine(FadingRoutine(time));
    }

    private IEnumerator FadingRoutine(float entireTime)
    {
        float initialAlpha = _material.color.a;
        float elapsedTime = 0f;

        while (elapsedTime < entireTime)
        {
            yield return null;

            elapsedTime += Time.deltaTime;
            SetAlpha(Mathf.Lerp(initialAlpha, MinAlpha, elapsedTime / entireTime));
        }

        _fadeCoroutine = null;
    }

    private void SetAlpha(float alpha)
    {
        Color color = _material.color;
        color.a = alpha;
        _material.color = color;
    }
}
