using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class testTriangleMove : MonoBehaviour
{
    private Vector2 moveInput = Vector2.zero;
    [SerializeField] private float moveSpeed = 5;
    private Rigidbody2D _rB2d;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rB2d = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputValue _inVal)
    {
        moveInput = _inVal.Get<Vector2>();
        moveInput.Normalize();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        _rB2d.linearVelocity = moveInput * moveSpeed;
    }
}
