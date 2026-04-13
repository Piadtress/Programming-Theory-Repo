using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    InputSystem_Actions controls;
    public Rigidbody rb;
    public MenuManager mm;
    Vector2 input;

    private void OnEnable()
    {
        controls = new InputSystem_Actions();
        controls.Enable();
    }
    void FixedUpdate()
    {
        input = controls.Player.Move.ReadValue<Vector2>();
        rb.linearVelocity = new Vector3(input.x, 0, input.y) * 10;
    }
    private void OnTriggerEnter(Collider other)
    {
        mm.UpdateLive();
    }
    private void OnDisable()
    {
        controls.Disable();
    }
}
