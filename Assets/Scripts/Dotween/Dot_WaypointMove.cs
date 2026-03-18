using DG.Tweening;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dot_WaypointMove : MonoBehaviour
{
    [SerializeField] private List<Transform> waypointInput = new List<Transform>();
    [SerializeField] private float moveDuration = 5f;
    private Vector3[] waypoints;
    private Transform target;

    private void Start()
    {
        StartToMove();
    }

    void StartToMove()
    {
        waypoints = new Vector3[waypointInput.Count];
        foreach (var waypoint in waypointInput)
        {
            waypoints[waypointInput.IndexOf(waypoint)] = waypoint.position;
        }
        transform.position = waypoints[0];
        transform
            .DOPath(waypoints, moveDuration)
            .SetEase(Ease.Linear)
            .SetLookAt(0.01f)
            .SetLoops(-1, LoopType.Restart);
    }
}
