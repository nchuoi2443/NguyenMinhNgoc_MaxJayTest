using UnityEngine;
using DG.Tweening;
using System.Collections;

public class Dotween1_1 : MonoBehaviour 
{
    [SerializeField] private Transform loopMoveGO;
    [SerializeField] private Transform loopScaleGO;
    [SerializeField] private float loopMoveDuration = 2f;
    private Tween loopMoveTween;
    private Vector3 loopMoveStartPos;
    private Vector3 loopMoveEndPos;
    private Vector3 loopMoveSpeed;
    private Vector3 currentDirection;
    private bool isDone = false;

    void Start()
    {
        
        if (loopMoveGO) StartCoroutine(StartLoopMove());
        if (loopScaleGO) StartCoroutine(ScaleDouble());
    }

    private IEnumerator StartLoopMove()
    {
        loopMoveStartPos = loopMoveGO.position;
        loopMoveEndPos = loopMoveStartPos + new Vector3(0, 5, 0);
        currentDirection = loopMoveStartPos;
        while (true)
        {
            yield return loopMoveGO
                .DOMove(currentDirection, loopMoveDuration)
                .SetEase(Ease.Linear)
                .WaitForCompletion();

            if (currentDirection == loopMoveEndPos)
            {
                currentDirection = loopMoveStartPos;
            }
            else
            {
                currentDirection = loopMoveEndPos;
            }
        }
    }

    private IEnumerator ScaleDouble()
    {
        Vector3 scaleDouble = loopScaleGO.localScale * 2;
        Vector3 scaleNormal = Vector3.one;
        Vector3 currentScale = scaleNormal;
        while (true)
        {
            yield return loopScaleGO
                .DOScale(currentScale, loopMoveDuration)
                .SetEase(Ease.Linear)
                .WaitForCompletion();


            if (currentScale == scaleNormal)
            {
                currentScale = scaleDouble;
            }
            else
            {
                currentScale = scaleNormal;
            }
        }
    }
}
