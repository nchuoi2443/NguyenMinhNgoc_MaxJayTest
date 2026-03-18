using DG.Tweening;
using UnityEngine;

public struct CoinInfo
{
    public float coinValue;
    public CoinInfo(float coinValue)
    {
        this.coinValue = coinValue;
    }
}

public class Coin : MonoBehaviour
{
    [SerializeField] private float coinValue = 1f;

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player == null) return;

        Subject<CoinInfo>.Notify(new CoinInfo(coinValue));
        gameObject.GetComponent<MeshRenderer>().material.DOFade(0f, .5f).SetEase(Ease.Linear).OnComplete(() => Destroy(gameObject));
    }
}
