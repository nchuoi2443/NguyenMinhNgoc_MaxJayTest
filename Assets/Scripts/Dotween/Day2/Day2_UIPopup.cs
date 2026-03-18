using DG.Tweening;
using UnityEngine;

public class Day2_UIPopup : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private float durationStep = 0.15f;
    [SerializeField] private float overshootScale = 1.1f;

    private void Awake()
    {
        if (panel == null)
        {
            panel = GetComponent<RectTransform>();
        }
    }

    private void Start()
    {
        if (panel == null)
            return;

        panel.localScale = Vector3.zero;

        Sequence sequence = DOTween.Sequence();
        sequence.Append(panel.DOScale(Vector3.one * overshootScale, durationStep).SetEase(Ease.OutBack));
        //sequence.Append(panel.DOScale(Vector3.one, durationStep).SetEase(Ease.Linear));
    }
}
