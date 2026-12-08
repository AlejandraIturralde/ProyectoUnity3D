using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 15f;
    public float turnSpeed = 60f;

    private float horizontalInput;
    private float forwardInput;

    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");

        // Avanza en la direccion hacia la que mira el vehiculo.
        transform.Translate(Vector3.forward * speed * forwardInput * Time.deltaTime);
        transform.Rotate(Vector3.up, turnSpeed * horizontalInput * Time.deltaTime);
    }
}
