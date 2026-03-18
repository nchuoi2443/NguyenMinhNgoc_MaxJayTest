using TMPro;
using UnityEngine;
using DG.Tweening;

public class Dot_TimerCountDown : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txtCounter;
    [SerializeField] private float countDownFrom = 10f;

    [SerializeField] private float fadeDuration = 0.6f;

    private void Awake()
    {
        if (txtCounter == null)
        {
            txtCounter = GetComponent<TextMeshProUGUI>();
        }
    }

    private void Start()
    {
        if (txtCounter == null)
            return;

        txtCounter.alpha = 1f;
        txtCounter.text = Mathf.CeilToInt(countDownFrom).ToString();

        Sequence sequence = DOTween.Sequence();
        sequence.Append(DOVirtual.Float(countDownFrom, 0f, countDownFrom, value =>
        {
            txtCounter.text = Mathf.CeilToInt(value).ToString();
        }).SetEase(Ease.Linear));

        sequence.Append(txtCounter.DOFade(0f, fadeDuration));
        sequence.OnComplete(() => txtCounter.gameObject.SetActive(false));
    }

    private void OnDisable()
    {
        DOTween.Kill(txtCounter);
    }
}
