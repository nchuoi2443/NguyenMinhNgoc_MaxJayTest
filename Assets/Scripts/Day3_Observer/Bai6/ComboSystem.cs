using TMPro;
using UnityEngine;

public class ComboSystem : MonoBehaviour, IObserver<ScoreChangedInfo>
{
    [SerializeField] private TextMeshProUGUI comboText;

    private int comboCount;

    private void Awake()
    {
        if (comboText == null)
        {
            comboText = GetComponent<TextMeshProUGUI>();
        }

        UpdateComboUI();
    }

    private void OnEnable()
    {
        Subject<ScoreChangedInfo>.Subscribe(this);
    }

    private void OnDisable()
    {
        Subject<ScoreChangedInfo>.Unsubscribe(this);
    }

    public void OnNotify(ScoreChangedInfo data)
    {
        if (data.addedScore > 0)
        {
            comboCount++;
        }
        else
        {
            comboCount = 0;
        }

        UpdateComboUI();
    }

    private void UpdateComboUI()
    {
        if (comboText != null)
        {
            comboText.text = $"Combo: x{comboCount}";
        }
    }
}
