using DG.Tweening;
using UnityEngine;

public class Day2_SequenceScaleMove : MonoBehaviour
{
    [SerializeField] private float scaleUpMultiplier = 1.5f;
    [SerializeField] private float scaleDuration = 0.3f;
    [SerializeField] private float moveDistance = 3f;
    [SerializeField] private float moveDuration = 0.6f;

    private void Start()
    {
        Vector3 originalScale = transform.localScale;

        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOScale(originalScale * scaleUpMultiplier, scaleDuration));
        sequence.Append(transform.DOMoveX(transform.position.x + moveDistance, moveDuration));
        sequence.Append(transform.DOScale(originalScale, scaleDuration));
    }
}
