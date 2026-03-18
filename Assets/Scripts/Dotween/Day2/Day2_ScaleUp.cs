using DG.Tweening;
using UnityEngine;

public class Day2_ScaleUp : MonoBehaviour
{
    [SerializeField] private float scaleMultiplier = 2f;
    [SerializeField] private float duration = 0.5f;

    private void Start()
    {
        transform.DOScale(transform.localScale * scaleMultiplier, duration).SetEase(Ease.Linear);
    }
}
