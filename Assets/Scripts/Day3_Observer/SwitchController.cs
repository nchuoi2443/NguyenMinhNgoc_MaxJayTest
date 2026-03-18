using UnityEngine;
using UnityEngine.UI;
using TMPro;

public struct SwitchStateInfo
{
    public bool isOn;

    public SwitchStateInfo(bool isOn)
    {
        this.isOn = isOn;
    }
}

public class SwitchController : MonoBehaviour
{
    [SerializeField] private Button switchButton;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private bool startOn = false;
    [SerializeField] private string lightOnText = "Light On";
    [SerializeField] private string lightOffText = "Light Off";

    private bool isOn;

    private void Start()
    {
        if (switchButton != null)
        {
            switchButton.onClick.AddListener(ToggleSwitch);
        }

        isOn = startOn;
        NotifyAndUpdateUI();
    }

    private void OnDestroy()
    {
        if (switchButton != null)
        {
            switchButton.onClick.RemoveListener(ToggleSwitch);
        }
    }

    public void ToggleSwitch()
    {
        isOn = !isOn;
        NotifyAndUpdateUI();
    }

    private void NotifyAndUpdateUI()
    {
        if (statusText != null)
        {
            statusText.text = isOn ? lightOnText : lightOffText;
        }

        Subject<SwitchStateInfo>.Notify(new SwitchStateInfo(isOn));
    }
}
