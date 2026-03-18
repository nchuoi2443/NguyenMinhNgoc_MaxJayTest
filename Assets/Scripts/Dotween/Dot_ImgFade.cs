using DG.Tweening;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Dot_ImgFade : MonoBehaviour
{
    private Image image;

    void Start()
    {
        image = GetComponent<Image>();
        StartCoroutine(fadeCoroutine(1f));
    }

    private IEnumerator fadeCoroutine(float fadeDuration)
    {
        float fade = 0f;
        float appear = 1f;
        float fadeMode = fade;

        while (true)
        {
            yield return image
                .DOFade(fadeMode, fadeDuration)
                .SetEase(Ease.Linear)
                .WaitForCompletion();
            if (fadeMode == fade)
                fadeMode = appear;
            else
                fadeMode = fade;
        }
    }
}
