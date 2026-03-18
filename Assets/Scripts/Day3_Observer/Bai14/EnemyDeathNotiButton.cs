using UnityEngine;
using UnityEngine.UI;


public class EnemyDeathNotiButton : MonoBehaviour
{
    [SerializeField] private Button enemyDieButton;
    [SerializeField] private int scorePerKill = 10;

    private void Start()
    {
        enemyDieButton.onClick.AddListener(OnEnemyDieClicked);
       
    }

    private void OnDestroy()
    {
        enemyDieButton.onClick.RemoveListener(OnEnemyDieClicked);
    }

    private void OnEnemyDieClicked()
    {
        Subject<EnemyDieInfo>.Notify(new EnemyDieInfo(scorePerKill));
    }
}

