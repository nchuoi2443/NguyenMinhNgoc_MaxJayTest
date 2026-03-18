using DG.Tweening;
using UnityEngine;

public class Day2_EnemySpawnEffect : MonoBehaviour
{
    [SerializeField] private float spawnHeight = 4f;
    [SerializeField] private float scaleDuration = 0.25f;
    [SerializeField] private float fallDuration = 0.8f;

    private void Start()
    {
        Vector3 groundPosition = transform.position;
        transform.localScale = Vector3.zero;
        transform.position = groundPosition + Vector3.up * spawnHeight;

        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOScale(Vector3.one, scaleDuration).SetEase(Ease.OutBack));
        sequence.Append(transform.DOMoveY(groundPosition.y, fallDuration).SetEase(Ease.OutBounce));
    }
}
