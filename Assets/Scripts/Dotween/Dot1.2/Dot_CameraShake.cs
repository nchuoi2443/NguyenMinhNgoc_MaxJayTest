using UnityEngine;
using DG.Tweening;

public class Dot_CameraShake : MonoBehaviour
{
    [SerializeField] private KeyCode triggerKey = KeyCode.Space;
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private float strength = 0.3f;
    [SerializeField] private int vibrato = 20;
    [SerializeField] private float randomness = 90f;

    private Tween shakeTween;

    private void Update()
    {
        if (Input.GetKeyDown(triggerKey))
            TriggerShake();
    }

    private void TriggerShake()
    {
        shakeTween?.Kill();
        shakeTween = transform.DOShakePosition(duration, strength, vibrato, randomness);
    }

    private void OnDisable()
    {
        shakeTween?.Kill();
    }
}
