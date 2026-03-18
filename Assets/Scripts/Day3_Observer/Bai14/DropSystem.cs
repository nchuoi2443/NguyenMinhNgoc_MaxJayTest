using TMPro;
using UnityEngine;

namespace Bai14
{
    public class DropSystem : MonoBehaviour, IObserver<EnemyDieInfo>
    {
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private Transform dropPoint;
        [SerializeField] private int coinPerDrop = 1;
        [SerializeField] private float horizontalForceMin = 0.8f;
        [SerializeField] private float horizontalForceMax = 2.2f;
        [SerializeField] private float upForceMin = 1.2f;
        [SerializeField] private float upForceMax = 2.2f;
        [SerializeField] private float randomTorque = 4f;

        private int totalDrop;

        private void OnEnable()
        {
            Subject<EnemyDieInfo>.Subscribe(this);
        }

        private void OnDisable()
        {
            Subject<EnemyDieInfo>.Unsubscribe(this);
        }

        public void OnNotify(EnemyDieInfo data)
        {
            totalDrop++;
            SpawnCoin();
        }

        private void SpawnCoin()
        {
            if (coinPrefab == null || dropPoint == null)
                return;

            for (int i = 0; i < coinPerDrop; i++)
            {
                GameObject coin = Instantiate(coinPrefab, dropPoint.position, dropPoint.rotation);
                Rigidbody rb = coin.GetComponent<Rigidbody>();

                Vector2 random2D = Random.insideUnitCircle.normalized;
                float horizontalForce = Random.Range(horizontalForceMin, horizontalForceMax);
                float upForce = Random.Range(upForceMin, upForceMax);

                Vector3 force = new Vector3(random2D.x, 0f, random2D.y) * horizontalForce + Vector3.up * upForce;
                rb.AddForce(force, ForceMode.Impulse);

                Vector3 torque = new Vector3(
                    Random.Range(-randomTorque, randomTorque),
                    Random.Range(-randomTorque, randomTorque),
                    Random.Range(-randomTorque, randomTorque));
                rb.AddTorque(torque, ForceMode.Impulse);
            }
        }

    }
}
