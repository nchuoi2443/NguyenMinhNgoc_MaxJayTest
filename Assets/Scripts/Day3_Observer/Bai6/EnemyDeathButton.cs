using UnityEngine;
using UnityEngine.UI;

public struct ScoreChangedInfo
{
    public int totalScore;
    public int addedScore;

    public ScoreChangedInfo(int totalScore, int addedScore)
    {
        this.totalScore = totalScore;
        this.addedScore = addedScore;
    }
}

public struct EnemyDieInfo
{
    public int scorePerKill;

    public EnemyDieInfo(int scorePerKill)
    {
        this.scorePerKill = scorePerKill;
    }
}


public class EnemyDeathButton : MonoBehaviour, IObserver<EnemyDieInfo>
{
    [SerializeField] private Button enemyDieButton;
    [SerializeField] private int scorePerKill = 10;

    private int totalScore;

    private void Start()
    {
        if (enemyDieButton != null)
        {
            enemyDieButton.onClick.AddListener(OnEnemyDieButtonClick);
        }

        Subject<EnemyDieInfo>.Subscribe(this);
        Subject<ScoreChangedInfo>.Notify(new ScoreChangedInfo(totalScore, 0));
    }

    private void OnDestroy()
    {
        enemyDieButton.onClick.RemoveListener(OnEnemyDieButtonClick);
        Subject<EnemyDieInfo>.Unsubscribe(this);
    }

    private void OnEnemyDieButtonClick()
    {
        Subject<EnemyDieInfo>.Notify(new EnemyDieInfo(scorePerKill));
    }

    public void OnNotify(EnemyDieInfo data)
    {
        totalScore += data.scorePerKill;
        Subject<ScoreChangedInfo>.Notify(new ScoreChangedInfo(totalScore, data.scorePerKill));
    }
}
