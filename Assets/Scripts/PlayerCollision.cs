using UnityEngine;

public class PlayerCollision : MonoBehaviour
{

    public Playermovement movement;
    public Rigidbody rb;

    void OnCollisionEnter(Collision collisionInfo)
    {
        if(collisionInfo.collider.tag == "Obstacles")
        {
            movement.enabled = false;
            FindObjectOfType<GameManager>().Endgame();
        }
    }
}
