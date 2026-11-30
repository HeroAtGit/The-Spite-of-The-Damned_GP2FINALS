using UnityEngine;

public class HorizontalMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");

        transform.Translate(Vector3.right * moveInput * speed * Time.deltaTime);
    }
}
