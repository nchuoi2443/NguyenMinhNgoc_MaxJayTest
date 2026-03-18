using DG.Tweening;
using UnityEngine;

public class Day2_DelayMove : MonoBehaviour
{
    [SerializeField] private float delay = 2f;
    [SerializeField] private float moveDistance = 5f;
    [SerializeField] private float duration = 1f;

    private void Start()
    {
        transform.DOMoveX(transform.position.x + moveDistance, duration)
            .SetDelay(delay)
            .SetEase(Ease.Linear);
    }
}
