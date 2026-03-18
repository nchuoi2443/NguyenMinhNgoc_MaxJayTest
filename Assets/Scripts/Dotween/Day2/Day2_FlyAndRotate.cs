using DG.Tweening;
using UnityEngine;

public class Day2_FlyAndRotate : MonoBehaviour
{
    [SerializeField] private float moveUpDistance = 3f;
    [SerializeField] private float duration = 1f;

    private void Start()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Join(transform.DOMoveY(transform.position.y + moveUpDistance, duration).SetEase(Ease.OutSine));
        sequence.Join(transform.DORotate(new Vector3(0f, 360f, 0f), duration, RotateMode.FastBeyond360).SetEase(Ease.Linear));
    }
}
