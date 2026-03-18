using DG.Tweening;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour, IObserver<ScoreChangedInfo>
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private float jumpPower = 25f;
    [SerializeField] private float jumpDuration = 0.35f;

    private Vector3 basePos;
    private Tween jumpTween;

    private void Awake()
    {
        if (scoreText == null)
        {
            scoreText = GetComponent<TextMeshProUGUI>();
        }

        if (scoreText != null)
        {
            basePos = scoreText.rectTransform.anchoredPosition;
        }
    }

    private void OnEnable()
    {
        Subject<ScoreChangedInfo>.Subscribe(this);
    }

    private void OnDisable()
    {
        Subject<ScoreChangedInfo>.Unsubscribe(this);
        jumpTween?.Kill();
    }

    public void OnNotify(ScoreChangedInfo data)
    {
        if (scoreText == null)
            return;

        scoreText.text = $"Score: {data.totalScore}";

        jumpTween?.Kill();
        scoreText.rectTransform.anchoredPosition = basePos;
        jumpTween = scoreText.rectTransform
            .DOJumpAnchorPos(basePos, jumpPower, 1, jumpDuration)
            .SetEase(Ease.OutQuad);
    }
}
