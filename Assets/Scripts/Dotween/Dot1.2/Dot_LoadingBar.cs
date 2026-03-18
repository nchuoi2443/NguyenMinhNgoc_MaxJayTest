using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Dot_LoadingBar : MonoBehaviour
{
    [SerializeField] private Slider loadingSlider;
    [SerializeField] private float fillDuration = 2f;
    [SerializeField] private float resetDuration = 0.8f;

    private Sequence loadingSequence;

    private void Start()
    {
        if (loadingSlider == null)
            loadingSlider = GetComponent<Slider>();

        if (loadingSlider == null)
            return;

        loadingSlider.value = loadingSlider.minValue;

        loadingSequence = DOTween.Sequence();
        loadingSequence.Append(loadingSlider.DOValue(loadingSlider.maxValue, fillDuration).SetEase(Ease.Linear));
        loadingSequence.AppendCallback(() => Debug.Log("Loading bar đã đầy!"));
        loadingSequence.Append(loadingSlider.DOValue(loadingSlider.minValue, resetDuration).SetEase(Ease.Linear));
        loadingSequence.SetLoops(-1, LoopType.Restart);
    }

    private void OnDisable()
    {
        loadingSequence?.Kill();
    }
}
