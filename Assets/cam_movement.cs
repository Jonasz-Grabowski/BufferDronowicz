
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Rigidbody player;

    public float distance = 6f;
    public float height = 3f;
    public float smoothness = 5f;

    void LateUpdate()
    {
        Vector3 velocity = player.linearVelocity;

        // Kierunek ruchu w poziomie
        Vector3 direction = new Vector3(velocity.x, 0f, velocity.z);

        if (direction.magnitude > 0.1f)
        {
            direction.Normalize();

            // Pozycja kamery za kulką
            Vector3 targetPosition = player.position
                - direction * distance
                + Vector3.up * height;

            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                smoothness * Time.deltaTime
            );

            // Kamera patrzy na kulkę
            transform.LookAt(player.position);
        }
    }
}

