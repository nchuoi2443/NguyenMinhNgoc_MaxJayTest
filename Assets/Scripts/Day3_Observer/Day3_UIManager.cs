using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Day3_UIManager : MonoBehaviour, IObserver<CoinInfo>
{
    [SerializeField] private Button btnNoti;
    [SerializeField] private TextMeshProUGUI scalingTxt;
    Sequence sequences;
    float defValue = 0f;

    private void Start()
    {
        scalingTxt.text = defValue.ToString();
        Subject<CoinInfo>.Subscribe(this);
    }

    private void OnDestroy()
    {
        Subject<CoinInfo>.Unsubscribe(this);
    }

    void IObserver<CoinInfo>.OnNotify(CoinInfo data)
    {
        sequences.Kill();
        sequences = DOTween.Sequence();
        defValue += data.coinValue;
        scalingTxt.text = defValue.ToString();
        sequences.Append(scalingTxt.transform.DOScale(Vector3.one * 1.2f, .5f).SetEase(Ease.Linear));
        sequences.Append(scalingTxt.transform.DOScale(Vector3.one, .5f).SetEase(Ease.Linear)).OnComplete(() => sequences.Kill());
    }
}
