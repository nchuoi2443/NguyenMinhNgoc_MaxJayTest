using DG.Tweening;
using UnityEngine;

public class Day2_MoveRight : MonoBehaviour
{
    [SerializeField] private float moveDistance = 5f;
    [SerializeField] private float duration = 1f;

    private void Start()
    {
        transform.DOMoveX(transform.position.x + moveDistance, duration).SetEase(Ease.Linear);
    }
}
