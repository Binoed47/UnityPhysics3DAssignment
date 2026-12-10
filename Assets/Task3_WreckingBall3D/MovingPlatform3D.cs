using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform3D : MonoBehaviour
{
    public float horizontalAmplitude = 4f;
    public float horizontalSpeed = 1.5f;
    public float verticalAmplitude = 0.5f;
    public float verticalSpeed = 2f;

    Rigidbody rb;
    Vector3 startPos;
    float time;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        startPos = rb.position;
    }

    void FixedUpdate()
    {
        time += Time.fixedDeltaTime;
        float x = Mathf.Sin(time * horizontalSpeed) * horizontalAmplitude;
        float y = Mathf.Sin(time * verticalSpeed) * verticalAmplitude;
        rb.MovePosition(startPos + new Vector3(x, y, 0f));
    }
}
