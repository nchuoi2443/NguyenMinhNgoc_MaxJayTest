using UnityEngine;
using UnityEngine.UI;

public class UIIndicator : MonoBehaviour, IObserver<SwitchStateInfo>
{
    [SerializeField] private RectTransform icon;
    [SerializeField] private Image iconImage;
    [SerializeField] private Color onColor = Color.green;
    [SerializeField] private Color offColor = Color.red;
    [SerializeField] private float rotateDuration = 0.3f;

    private void Awake()
    {
        if (icon == null)
        {
            icon = GetComponent<RectTransform>();
        }

        if (iconImage == null)
        {
            iconImage = GetComponent<Image>();
        }
    }

    private void OnEnable()
    {
        Subject<SwitchStateInfo>.Subscribe(this);
    }

    private void OnDisable()
    {
        Subject<SwitchStateInfo>.Unsubscribe(this);
        if (icon != null)
        {
            LeanTween.cancel(icon.gameObject);
        }
    }

    public void OnNotify(SwitchStateInfo data)
    {
        if (iconImage != null)
        {
            iconImage.color = data.isOn ? onColor : offColor;
        }

        if (icon == null)
            return;

        LeanTween.cancel(icon.gameObject);
        float direction = data.isOn ? 1f : -1f;
        LeanTween.rotateAroundLocal(icon.gameObject, Vector3.forward, 180f * direction, rotateDuration)
            .setEaseOutBack();
    }
}
