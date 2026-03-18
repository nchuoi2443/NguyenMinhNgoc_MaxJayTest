using DG.Tweening;
using UnityEngine;

public class LightController : MonoBehaviour, IObserver<SwitchStateInfo>
{
    [SerializeField] private Light targetLight;
    [SerializeField] private float onIntensity = 1.2f;
    [SerializeField] private float offIntensity = 0f;
    [SerializeField] private float fadeDuration = 0.4f;

    private Tween lightTween;

    private void Awake()
    {
        if (targetLight == null)
        {
            targetLight = GetComponent<Light>();
        }
    }

    private void OnEnable()
    {
        Subject<SwitchStateInfo>.Subscribe(this);
    }

    private void OnDisable()
    {
        Subject<SwitchStateInfo>.Unsubscribe(this);
        lightTween?.Kill();
    }

    public void OnNotify(SwitchStateInfo data)
    {
        if (targetLight == null)
            return;

        float targetIntensity = data.isOn ? onIntensity : offIntensity;
        lightTween?.Kill();

        lightTween = DOTween.To(() => targetLight.intensity, x => targetLight.intensity = x, targetIntensity, fadeDuration)
            .SetEase(Ease.InOutSine)
            .OnStart(() => targetLight.enabled = true)
            .OnComplete(() =>
            {
                if (Mathf.Approximately(targetIntensity, 0f))
                {
                    targetLight.enabled = false;
                }
            });
    }
}
