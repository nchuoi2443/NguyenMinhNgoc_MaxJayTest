using DG.Tweening;
using UnityEngine;

public class Day2_LoopScale : MonoBehaviour
{
    [SerializeField] private float scaleMultiplier = 1.2f;
    [SerializeField] private float halfCycleDuration = 0.35f;

    private Vector3 baseScale;

    private void Start()
    {
        baseScale = transform.localScale;
        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOScale(baseScale * scaleMultiplier, halfCycleDuration));
        sequence.Append(transform.DOScale(baseScale, halfCycleDuration));
        sequence.SetLoops(-1, LoopType.Restart);
    }
}
