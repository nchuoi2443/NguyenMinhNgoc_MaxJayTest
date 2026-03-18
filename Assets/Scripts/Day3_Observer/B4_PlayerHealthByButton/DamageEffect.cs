using DG.Tweening;
using UnityEngine;

public class DamageEffect : MonoBehaviour, IObserver<HealthChangedInfo>
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeStrength = 0.15f;
    [SerializeField] private int vibrato = 12;

    private float previousHealth = -1f;
    private Tween shakeTween;

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void OnEnable()
    {
        Subject<HealthChangedInfo>.Subscribe(this);
    }

    private void OnDisable()
    {
        Subject<HealthChangedInfo>.Unsubscribe(this);
        shakeTween?.Kill();
    }

    public void OnNotify(HealthChangedInfo data)
    {
        if (previousHealth >= 0f && data.currentHealth < previousHealth)
        {
            if (cameraTransform != null)
            {
                shakeTween?.Kill();
                shakeTween = cameraTransform.DOShakePosition(shakeDuration, shakeStrength, vibrato);
            }
        }

        previousHealth = data.currentHealth;
    }
}
