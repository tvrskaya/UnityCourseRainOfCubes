using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class BombFader : MonoBehaviour
{
    private static readonly float InitialAlpha = 255f;
    private static readonly float MinAlpha = 0f;

    private Material _material;
    private Coroutine _fadeCoroutine;
    private float _fadeTime = 5f;
    
    private void Awake()
    {
        _material = GetComponent<Renderer>().material;
    }

    private void Start()
    {
        _fadeCoroutine = StartCoroutine(FadingRoutine(_fadeTime));
    }

    private void OnDisable()
    {
        SetAlpha(InitialAlpha);
    }

    public void Initialize(float fadeTime)
    {
        _fadeTime = fadeTime;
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
