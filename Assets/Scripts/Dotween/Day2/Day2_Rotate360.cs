using DG.Tweening;
using UnityEngine;

public class Day2_Rotate360 : MonoBehaviour
{
    [SerializeField] private float duration = 2f;

    private void Start()
    {
        transform.DORotate(new Vector3(0f, 360f, 0f), duration, RotateMode.FastBeyond360).SetEase(Ease.Linear);
    }
}
