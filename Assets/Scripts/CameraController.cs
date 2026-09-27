using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Reference to the Player GameObject
    public GameObject player;

    // Stores the distance/offset between camera and player
    private Vector3 offset;

    void Start()
    {
        // Calculate the initial offset distance based on editor positions
        offset = transform.position - player.transform.position;
    }

    // LateUpdate runs after Update and FixedUpdate, preventing jittery camera movement
    void LateUpdate()
    {
        // Update the camera position while maintaining the initial offset
        transform.position = player.transform.position + offset;
    }
}