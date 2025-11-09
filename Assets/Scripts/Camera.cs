using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] Vector3 offset = new Vector3(0, 5, -8);
    [SerializeField] float smoothTime = 0.15f;
    Vector3 currentVelocity;

    void LateUpdate()
    {
        if (!player) return;

        Vector3 targetPos = player.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref currentVelocity, smoothTime);

        transform.LookAt(player);
    }
}
