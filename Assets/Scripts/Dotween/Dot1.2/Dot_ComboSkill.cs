using UnityEngine;
using DG.Tweening;

public class Dot_ComboSkill : MonoBehaviour
{
    [SerializeField] private Transform pointB;
    [SerializeField] private float moveDuration = 1.2f;
    [SerializeField] private float scaleMultiplier = 1.4f;
    [SerializeField] private Color hitColor = Color.cyan;
    [SerializeField] private float colorDuration = 0.25f;

    private Vector3 originalScale;
    private Color originalColor;
    private MeshRenderer meshRenderer;

    private void Start()
    {
        originalScale = transform.localScale;
        meshRenderer = GetComponent<MeshRenderer>();

        if (meshRenderer != null)
            originalColor = meshRenderer.material.color;

        PlayCombo();
    }

    public void PlayCombo()
    {
        if (pointB == null)
            return;

        Sequence comboSequence = DOTween.Sequence();

        comboSequence.Append(transform.DOMove(pointB.position, moveDuration).SetEase(Ease.OutQuad));
        comboSequence.Join(transform.DOScale(originalScale * scaleMultiplier, moveDuration * 0.8f).SetEase(Ease.OutBack));
        comboSequence.Append(transform.DOScale(originalScale, 0.2f));

        if (meshRenderer != null)
        {
            comboSequence.Append(meshRenderer.material.DOColor(hitColor, colorDuration));
            comboSequence.Append(meshRenderer.material.DOColor(originalColor, colorDuration));
        }

        comboSequence.OnComplete(() => Debug.Log("Combo skill hoàn thành!"));
    }
}
