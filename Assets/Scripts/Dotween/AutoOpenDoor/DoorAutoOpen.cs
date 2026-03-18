using DG.Tweening;
using UnityEngine;

public class DoorAutoOpen : MonoBehaviour, IObserver<CollisionDetected>, IObserver<ExitCollision>
{
    public float openDuration = 1f;
    public Transform doorRotateTrans;
    public float openAngle = 90f;

    private void Start()
    {
        Subject<CollisionDetected>.Subscribe(this);
        Subject<ExitCollision>.Subscribe(this);
    }

    private void OnDestroy()
    {
        Subject<CollisionDetected>.Unsubscribe(this);
        Subject<ExitCollision>.Unsubscribe(this);
    }

    public void OpenDoor(Player player)
    {
        float zDif = transform.position.z - player.transform.position.z;
        float angle = openAngle;
        if (zDif > 0)
            angle = -openAngle;

        doorRotateTrans.DORotate(new Vector3(0, angle, 0), openDuration).SetEase(Ease.Linear);
    }

    public void CloseDoor(Player player)
    {
        doorRotateTrans.DORotate(Vector3.zero, openDuration).SetEase(Ease.Linear);
    }

    public void OnNotify(CollisionDetected data)
    {
        OpenDoor(data.player);
    }

    public void OnNotify(ExitCollision data)
    {
        CloseDoor(data.player);
    }
}
