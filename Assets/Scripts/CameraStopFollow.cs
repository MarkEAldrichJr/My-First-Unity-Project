using UnityEngine;
public class CameraStopFollow : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private FollowPlayer follow;
    private void Update()
    {
        if (playerTransform.position.y <= 0) follow.enabled = false;
    }
}