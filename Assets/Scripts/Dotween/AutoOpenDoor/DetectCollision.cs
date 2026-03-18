using UnityEngine;

public struct CollisionDetected
{
    public Player player;
    public CollisionDetected(Player player)
    {
        this.player = player;
    }
}

public struct ExitCollision
{
    public Player player;
    public ExitCollision(Player player)
    {
        this.player = player;
    }
}

public class DetectCollision : MonoBehaviour
{
    DoorAutoOpen doorAutoOpen;
    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            Subject<CollisionDetected>.Notify(new CollisionDetected(player));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            Subject<ExitCollision>.Notify(new ExitCollision(player));
        }
    }
}


