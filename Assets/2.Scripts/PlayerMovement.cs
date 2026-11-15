using UnityEngine.InputSystem;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerMovement : MonoBehaviour
{
    private static readonly int FallingHash = Animator.StringToHash("Falling");
    private static readonly int WalkingHash = Animator.StringToHash("Walking");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private Vector2 moveInput = Vector2.zero;
    [Header("Recoil & Momentum")]
    [SerializeField] private float groundFriction = 25f;
    [SerializeField] private float airDrag = 8f;
    private Vector2 externalVelocity = Vector2.zero;
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5;
    [SerializeField] private float jumpForce = 5;
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private PressureGunRotateOnY _pGRY;
    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float extraHeight;
    private Rigidbody2D _rB2d;
    private Collider2D _col;
    private bool CurrentlyFalling = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        _rB2d = GetComponent<Rigidbody2D>();
        _col = GetComponent<Collider2D>();
        if (_pGRY == null)
        {
            _pGRY = FindAnyObjectByType<PressureGunRotateOnY>();
        }
    }
    public void OnMove(InputValue _inVal)
    {
        moveInput = _inVal.Get<Vector2>();
    }
    public void OnJump()
    {
        animator.SetTrigger(JumpHash);
        Jump();
    }
    public void Jump()
    {
        Debug.Log("JUMPER MF");
        //var mass = _rB2d.mass;
        _rB2d.linearVelocityY = 0;
        _rB2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        CurrentlyFalling = true;
        //rB2d.mass = mass;
    }
    public void AddRecoil(Vector2 recoilForce)
    {
        externalVelocity.x += recoilForce.x;

        if(Mathf.Abs(recoilForce.y) > 0.01f)
        {
            _rB2d.linearVelocity = new Vector2(_rB2d.linearVelocity.x, recoilForce.y);
            CurrentlyFalling = true;
        }
    }
    void FixedUpdate()
    {
        HandleMovement();

        //combines player walk-speed with horizontal recoil
        float totalX = (moveInput.x * moveSpeed) + externalVelocity.x;
        _rB2d.linearVelocity = new Vector2(totalX, _rB2d.linearVelocity.y);

        //decay for horizontal recoil, floaty in air, but more friction on ground
        float decayRate = CurrentlyFalling ? airDrag : groundFriction; //compact if/else statement
        externalVelocity.x = Mathf.MoveTowards(externalVelocity.x, 0, decayRate * Time.deltaTime);

        animator.SetBool(FallingHash, CurrentlyFalling);
        animator.SetBool(WalkingHash, Mathf.Abs(moveInput.x) > 0.01f);
    }
    private void HandleMovement()
    {
        gameObject.GetComponent<SpriteRenderer>().flipX = !_pGRY.ShouldFlipY;
        CheckGroundWithRay();

        _rB2d.linearVelocityX = moveInput.x * moveSpeed;
        animator.SetBool(FallingHash, CurrentlyFalling);
        //Debug.Log(CurrentlyFalling);
        if (moveInput == Vector2.zero) // for animator
        {
            animator.SetBool(WalkingHash, false);
        }
        else
        {
            animator.SetBool(WalkingHash, true);
        }
        
    }
    private void CheckGroundWithRay()
    {
        Vector2 boxSize = new Vector2(_col.bounds.size.x * 0.9f, _col.bounds.size.y);
        RaycastHit2D hit = Physics2D.BoxCast(_col.bounds.center, boxSize, 0f, Vector2.down, extraHeight, groundLayer);

        CurrentlyFalling = hit.collider == null;
    }
    private void OnDrawGizmosSelected()
    {
        if (_col == null) _col = GetComponent<Collider2D>();
        if (_col == null) return;

        Gizmos.color = CurrentlyFalling ? Color.red : Color.green;
        Vector3 boxSize = new Vector3(_col.bounds.size.x * 0.9f, _col.bounds.size.y, 0f);
        Gizmos.DrawWireCube(_col.bounds.center + Vector3.down * extraHeight, boxSize);
    }
}
