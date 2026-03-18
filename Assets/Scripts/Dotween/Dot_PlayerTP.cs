using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Rendering;

public class Dot_PlayerTP : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private float fadeTime;
    [SerializeField] private float moveTime;
    bool isOnTp = false;
    Vector3 targetTp;
    Sequence sequences;
    Material runtimeMat;
    private ShadowCastingMode defaultShadowCastingMode;
    private bool defaultReceiveShadows;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        defaultShadowCastingMode = meshRenderer.shadowCastingMode;
        defaultReceiveShadows = meshRenderer.receiveShadows;
        runtimeMat = meshRenderer.material;
    }

    private void Update()
    {
        if (isOnTp) return;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isOnTp = true;
            float randomTpX = UnityEngine.Random.Range(-5f, 5f);
            float randomTpZ = UnityEngine.Random.Range(-5f, 5f);
            targetTp = new Vector3(randomTpX, transform.position.y, randomTpZ);
            TPExecute();
        }
    }

    private void TPExecute()
    {
        if (runtimeMat == null)
            return;

        if (sequences != null && sequences.IsActive())
        {
            sequences.Kill();
        }

        sequences = DOTween.Sequence();
        sequences.AppendCallback(() => SetShadowVisible(false));
        sequences.Append(runtimeMat.DOFade(0f, fadeTime).SetEase(Ease.Linear));
        sequences.Append(transform.DOMove(targetTp, moveTime).SetEase(Ease.Linear));
        sequences.Append(runtimeMat.DOFade(1f, fadeTime).SetEase(Ease.Linear));
        sequences.AppendCallback(() => SetShadowVisible(true));
        sequences.OnComplete(() => isOnTp = false);
        sequences.OnKill(() =>
        {
            SetShadowVisible(true);
            isOnTp = false;
        });
    }

    private void SetShadowVisible(bool visible)
    {
        if (meshRenderer == null)
            return;

        if (visible)
        {
            meshRenderer.shadowCastingMode = defaultShadowCastingMode;
            meshRenderer.receiveShadows = defaultReceiveShadows;
            return;
        }

        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
    }


    private void OnDisable()
    {
        if (sequences != null && sequences.IsActive())
        {
            sequences.Kill();
        }
    }
}
