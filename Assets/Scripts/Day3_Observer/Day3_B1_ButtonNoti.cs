using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

struct ButnotiInfo
{
    public string butNotiName;
    public ButnotiInfo(string butNotiName)
    {
        this.butNotiName = butNotiName;
    }
}

public class Day3_B1_ButtonNoti : MonoBehaviour, IObserver<ButnotiInfo>
{
    
    [SerializeField] private Button btnNoti;
    [SerializeField] private TextMeshProUGUI scalingTxt;
    Sequence sequences;
    float defValue = 0f;

    private void Start()
    {
        Subject<ButnotiInfo>.Subscribe(this);
        scalingTxt.text = defValue.ToString();
        btnNoti.onClick.AddListener(() =>
        {
            Subject<ButnotiInfo>.Notify(new ButnotiInfo(btnNoti.name));
        });
    }

    private void OnDestroy()
    {
        Subject<ButnotiInfo>.Unsubscribe(this);
    }

    void IObserver<ButnotiInfo>.OnNotify(ButnotiInfo data)
    {
        sequences.Kill();
        sequences = DOTween.Sequence();
        defValue++;
        scalingTxt.text = defValue.ToString();
        sequences.Append(scalingTxt.transform.DOScale(Vector3.one * 1.2f, .5f).SetEase(Ease.Linear));
        sequences.Append(scalingTxt.transform.DOScale(Vector3.one, .5f).SetEase(Ease.Linear)).OnComplete(() => sequences.Kill());
    }


}
