using UnityEngine;

public class Rotator : MonoBehaviour
{
    // Adjust rotation speed along X, Y, and Z axes
    public Vector3 rotationSpeed = new Vector3(15, 30, 45);

    void Update()
    {
        // Rotate smoothly every frame independent of frame rate
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}