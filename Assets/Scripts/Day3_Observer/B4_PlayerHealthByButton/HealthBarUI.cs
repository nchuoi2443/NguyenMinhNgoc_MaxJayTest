using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour, IObserver<HealthChangedInfo>
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private float smoothDuration = 0.25f;

    private Tween fillTween;

    private void Awake()
    {
        if (healthSlider == null)
        {
            healthSlider = GetComponent<Slider>();
        }
    }

    private void OnEnable()
    {
        Subject<HealthChangedInfo>.Subscribe(this);
    }

    private void OnDisable()
    {
        Subject<HealthChangedInfo>.Unsubscribe(this);
        fillTween?.Kill();
    }

    public void OnNotify(HealthChangedInfo data)
    {
        if (healthSlider == null || data.maxHealth <= 0f)
            return;

        float targetValue = data.currentHealth / data.maxHealth;
        fillTween?.Kill();
        fillTween = DOTween.To(() => healthSlider.value, x => healthSlider.value = x, targetValue, smoothDuration)
            .SetEase(Ease.OutCubic);
    }
}
