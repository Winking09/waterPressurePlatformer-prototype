using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class testTriangleMove : MonoBehaviour
{
    private Vector2 moveInput = Vector2.zero;
    [SerializeField] private float moveSpeed = 5;
    [SerializeField] private Animator animator;
    [SerializeField] private PressureGunRotateOnY _pGRY;
    [SerializeField] private List<string> LayersToExclude;
    private Rigidbody2D _rB2d;
    private bool CurrentlyFalling = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        _rB2d = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputValue _inVal)
    {
        moveInput = _inVal.Get<Vector2>();
        moveInput.Normalize();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!IsTagIncluded(collision.collider.tag))
        {
            CurrentlyFalling = false;
        }
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        CurrentlyFalling = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        _rB2d.linearVelocity = moveInput * moveSpeed;
        gameObject.GetComponent<SpriteRenderer>().flipX = !_pGRY.ShouldFlipY;

        if (moveInput == Vector2.zero) // for animator
        {
            animator.SetBool("Walking", false);
        }
        else
        {
            animator.SetBool("Walking", true);
        }
    }
    private bool IsTagIncluded(string layerTag)
    {
        foreach(string _lT in LayersToExclude)
        {
            if(layerTag == _lT)
            {
                Debug.Log("Matching tag found");
                return true;
            }
        }
        return false;
    }
}
