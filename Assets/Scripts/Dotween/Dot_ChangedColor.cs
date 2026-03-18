using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting;
using System.Collections;
public class Dot_ChangedColor : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private int timeLoop = 3;
    [SerializeField] private float duration = 1f;
    [SerializeField] private Color color;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        StartCoroutine(ChangeColor());
    }

    IEnumerator ChangeColor()
    {
        Color red = Color.red;
        Color green = Color.green;
        Color defColor = red;

        while (true)
        {
            yield return meshRenderer.material
                .DOColor(defColor, duration)
                .SetEase(Ease.Linear)
                .WaitForCompletion();
            if (defColor == red)
                defColor = green;
            else 
                defColor = red;
            timeLoop--;
            Debug.Log("Time Loop Remaining: " + timeLoop);
            if (timeLoop <= 0) break;
        }
    }
}
