using UnityEngine;
using UnityEngine.InputSystem;

public class RocketMove : MonoBehaviour
{
    [SerializeField] InputAction forward;
    [SerializeField] InputAction turn;
    [SerializeField] float moveForce = 50f;
    [SerializeField] float turnSpeed = 60f;
    Rigidbody rb;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    void OnEnable()
    {
        forward.Enable();
        turn.Enable();
    }

    void Update()
    {
        Move();
        Turn();
    }
    void Move()
    {
        rb.AddRelativeForce(Vector3.forward * forward.ReadValue<float>() * moveForce * Time.deltaTime);
    }
    void Turn()
    {
        transform.Rotate(Vector3.up * turn.ReadValue<float>() * turnSpeed * Time.deltaTime);
    }
}
