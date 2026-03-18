using DG.Tweening;
using UnityEngine;

public class Day2_BounceFall : MonoBehaviour
{
    [SerializeField] private float startHeight = 5f;
    [SerializeField] private float duration = 1.2f;

    private void Start()
    {
        Vector3 targetPosition = transform.position;
        transform.position = targetPosition + Vector3.up * startHeight;
        transform.DOMoveY(targetPosition.y, duration).SetEase(Ease.OutBounce);
    }
}
