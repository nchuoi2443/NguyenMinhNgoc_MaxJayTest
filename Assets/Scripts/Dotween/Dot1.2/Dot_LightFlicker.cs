using UnityEngine;
using DG.Tweening;

public class Dot_LightFlicker : MonoBehaviour
{
    [SerializeField] private Light targetLight;
    [SerializeField] private float minIntensity = 0f;
    [SerializeField] private float maxIntensity = 5f;
    [SerializeField] private float minDuration = 0.08f;
    [SerializeField] private float maxDuration = 0.25f;
    [SerializeField] private float randomIntensityOffset = 0.4f;

    private Tween flickerTween;
    private bool moveToMax = true;

    private void Start()
    {
        if (targetLight == null)
            targetLight = GetComponent<Light>();

        if (targetLight == null)
            return;

        targetLight.intensity = minIntensity;
        PlayNextFlicker();
    }

    private void PlayNextFlicker()
    {
        float baseTarget = moveToMax ? maxIntensity : minIntensity;
        float target = Mathf.Clamp(baseTarget + Random.Range(-randomIntensityOffset, randomIntensityOffset), minIntensity, maxIntensity);
        float duration = Random.Range(minDuration, maxDuration);

        flickerTween = DOTween
            .To(() => targetLight.intensity, x => targetLight.intensity = x, target, duration)
            .SetEase(Ease.InOutSine)
            .OnComplete(() =>
            {
                moveToMax = !moveToMax;
                PlayNextFlicker();
            });
    }

    private void OnDisable()
    {
        flickerTween?.Kill();
    }
}
