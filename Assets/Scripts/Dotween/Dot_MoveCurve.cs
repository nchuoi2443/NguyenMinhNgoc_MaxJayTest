using UnityEngine;
using DG.Tweening;

public class Dot_MoveCurve : MonoBehaviour
{
    [SerializeField] private float duration = 4f;
    [SerializeField] private Vector3[] waypoints =
    {
        new Vector3(0f, 0f, 0f),
        new Vector3(3f, 5f, 0f),
        new Vector3(-2f, 4f, 0f),
        new Vector3(0f, 0f, 0f)
    };

    private void Start()
    {
        if (waypoints == null || waypoints.Length < 2)
            return;

        transform.position = waypoints[0];

        transform
            .DOPath(waypoints, duration, PathType.CatmullRom)
            .SetEase(Ease.Linear)
            .SetLookAt(0.01f)
            .SetLoops(-1, LoopType.Restart);
    }
}
