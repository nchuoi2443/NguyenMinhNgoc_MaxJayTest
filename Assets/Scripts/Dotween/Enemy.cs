using UnityEngine;
using DG.Tweening;

public class Enemy : MonoBehaviour
{
    [Header("Detect Collision")]
    [SerializeField] private string playerTag = "Player";

    [Header("Flash")]
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float flashDuration = 0.12f;
    [SerializeField] private int flashLoopCount = 2;

    [Header("Camera Shake")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeStrength = 0.12f;

    [Header("Knockback")]
    [SerializeField] private float knockbackDistance = 1.2f;
    [SerializeField] private float knockbackDuration = 0.2f;

    private MeshRenderer enemyRenderer;
    private Sequence hitSequence;
    private bool isReacting;

    private void Awake()
    {
        enemyRenderer = GetComponent<MeshRenderer>();
        cameraTransform = Camera.main.transform;
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryReact(collision.transform);
    }

    private void TryReact(Transform playerTransform)
    {
        Player player = playerTransform.GetComponent<Player>();
        if (isReacting || playerTransform == null || player == null)
        {
            return;
        }

        isReacting = true;
        hitSequence?.Kill();

        Vector3 knockbackDirection = transform.position - playerTransform.position;
        knockbackDirection.y = 0f;
        if (knockbackDirection.sqrMagnitude < 0.001f)
        {
            knockbackDirection = transform.forward;
        }

        Vector3 targetPosition = transform.position + knockbackDirection.normalized * knockbackDistance;

        hitSequence = DOTween.Sequence();
        Color defaultColor = enemyRenderer.material.color;
        hitSequence.Append(enemyRenderer.material.DOColor(hitColor, flashDuration).SetLoops(flashLoopCount * 2, LoopType.Yoyo));

        hitSequence.Join(cameraTransform.DOShakePosition(shakeDuration, shakeStrength));

        hitSequence.Join(transform.DOMove(targetPosition, knockbackDuration).SetEase(Ease.OutQuad));
        hitSequence.Append(enemyRenderer.material.DOColor(defaultColor, 0.01f));
        hitSequence.OnComplete(() => isReacting = false);
        hitSequence.OnKill(() => isReacting = false);
    }

    private void OnDisable()
    {
        hitSequence?.Kill();
    }
}
