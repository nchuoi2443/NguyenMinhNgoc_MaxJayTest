using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Dot_FirePartical : MonoBehaviour
{
    [SerializeField] private float defPosY;
    Sequence sequence;
    private void Start()
    {
        sequence = DOTween.Sequence();
        defPosY = transform.position.y;
        StartFire();
    }

    void StartFire()
    {
        float movePos = defPosY + 0.5f;

        Sequence sequence = DOTween.Sequence();

        sequence.Append(transform.DOMoveY(movePos, 3f).SetEase(Ease.Linear));
        sequence.Append(transform.DOMoveY(defPosY, 3f).SetEase(Ease.Linear));

        sequence.SetLoops(-1);
    }
}
