using UnityEngine.InputSystem;
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    /*---- Animator referencess ----*/
    private static readonly int BackwardsHash = Animator.StringToHash("Backwards");
    private static readonly int FallingHash = Animator.StringToHash("Falling");
    private static readonly int WalkingHash = Animator.StringToHash("Walking");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    /*-------------------*/
    private Vector2 moveInput = Vector2.zero;
    [Header("Recoil & Momentum")]
    [SerializeField] private float maximumThrustVelo = Mathf.Infinity; // change in editor
    [SerializeField] private float groundFriction = 25;
    [SerializeField] private float airDrag = 8;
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
    [HideInInspector]
    public bool jumped = false;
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
        SoundManager.Instance.PlaySound3D("Tank ambience", gameObject);
        //MusicManager.Instance.PlayMusic("Waterboards diving", 0.2f); // only used for testing purposes, comment this later
    }
    private void OnDisable()
    {
        moveInput = Vector2.zero;
    }
    public void OnMove(InputValue _inVal)
    {
        moveInput = _inVal.Get<Vector2>();
    }
    public void OnJump()
    {
        animator.SetTrigger(JumpHash);
        if (!jumped && !CurrentlyFalling) jumped = true;
        Jump();
    }
    public void Jump()
    {
        if (!CurrentlyFalling && jumped)
        {
            if (CurrentlyFalling)
            {
                jumped = false;
                CancelInvoke(nameof(InvokeToTriggerJumpedBool));// cancells invoke if on ground and jumped
            }
            SoundManager.Instance.PlaySound3D("Jump" ,transform.position);

            // for upward boosts to not overlap
            //if(_rB2d.linearVelocityY < 0) _rB2d.linearVelocityY = 0;
            AddRecoil(Vector2.up * jumpForce);
            Invoke(nameof(InvokeToTriggerJumpedBool), 0.75f);
        }
    }
    private void InvokeToTriggerJumpedBool()
    {
        //Debug.Log("reseti");
        jumped = false;
        CancelInvoke(nameof(InvokeToTriggerJumpedBool));// cancells invoke if on ground and jumped
    }
    public void AddRecoil(Vector2 recoilForce)
    {
        externalVelocity.x += recoilForce.x;

        if(Mathf.Abs(recoilForce.y) > 0.01f)
        {
            _rB2d.linearVelocity = new Vector2(_rB2d.linearVelocity.x, _rB2d.linearVelocityY + recoilForce.y);
            //CurrentlyFalling = true;
        }
    }
    public void AddThrust(Vector2 thrustForce)
    { // only use with the gun!!!
        
        if (Mathf.Abs(thrustForce.x) > 0.01f && !IsHittingWall(Mathf.Sign(thrustForce.x)))
        {
            externalVelocity.x += thrustForce.x;
        }

        if (thrustForce.y > 0f)
        {
            float newY = Mathf.Max(_rB2d.linearVelocity.y, thrustForce.y);
            _rB2d.linearVelocity = new Vector2(_rB2d.linearVelocity.x, newY);
        }
        else if (thrustForce.y < 0f)
        {
            _rB2d.linearVelocity = new Vector2(_rB2d.linearVelocity.x, _rB2d.linearVelocity.y + thrustForce.y);
        }
    }
    void FixedUpdate()
    {
        FixedHandler();
    }
    private void FixedHandler()
    {
        CheckGroundWithRay();
        HandleMovement();

        if(externalVelocity.x > 0 && externalVelocity.x > maximumThrustVelo) externalVelocity.x = maximumThrustVelo;
        else if(externalVelocity.x < 0 && -externalVelocity.x > maximumThrustVelo) externalVelocity.x = -maximumThrustVelo;

        //combines player walk-speed with horizontal recoil
        float totalX = (moveInput.x * moveSpeed) + externalVelocity.x;
        if(Mathf.Abs(totalX) > 0.01f && IsHittingWall(Mathf.Sign(totalX)))
        {
            totalX = 0;
            externalVelocity.x = 0;
        }
        _rB2d.linearVelocity = new Vector2(totalX, _rB2d.linearVelocity.y);

        //decay for horizontal recoil, floaty in air, but more friction on ground
        float decayRate = CurrentlyFalling ? airDrag : groundFriction; //compact if/else statement
        externalVelocity.x = Mathf.MoveTowards(externalVelocity.x, 0, decayRate * Time.fixedDeltaTime);

        //animator.SetBool(FallingHash, CurrentlyFalling);
        animator.SetBool(WalkingHash, Mathf.Abs(moveInput.x) > 0.01f);
    }
    private void HandleMovement()
    {
        gameObject.GetComponent<SpriteRenderer>().flipX = !_pGRY.ShouldFlipY;

        //_rB2d.linearVelocityX = moveInput.x * moveSpeed;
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
        animator.SetBool(BackwardsHash, BackingUp());
    }
    private bool IsHittingWall(float direction)
    {
        // Slightly shrink height so the floor doesn't trigger a false wall hit
        Vector2 boxSize = new(_col.bounds.size.x, _col.bounds.size.y * 0.85f);
        float castDistance = 0.05f;

        RaycastHit2D hit = Physics2D.BoxCast
        (_col.bounds.center, 
        boxSize, 
        0f, 
        new Vector2(direction, 0f), 
        castDistance, 
        groundLayer);

        return hit.collider != null && hit.transform.root != transform.root;
    }

    private bool BackingUp() // this bool is only used for potential animator purposes
    {
        if(moveInput.x > 0 && !_pGRY.ShouldFlipY)
        {
            return true;
        }
        else if (moveInput.x < 0 && _pGRY.ShouldFlipY)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    private void CheckGroundWithRay()
    {
        /*float xVelo = _rB2d.linearVelocityX;
        if(xVelo > 0) xVelo *=-1;
        if (xVelo + _rB2d.linearVelocityY > 0.35f)
        {
            Debug.Log("Y "+_rB2d.linearVelocityY +" X "+ _rB2d.linearVelocityX);
            CurrentlyFalling = true;
            return;
        }*/
        Vector2 boxSize = new(_col.bounds.size.x * 0.85f, _col.bounds.size.y);
        Vector2 boxCent = new(_col.bounds.center.x, _col.bounds.min.y - (extraHeight * 0.5f));

        Collider2D hit = Physics2D.OverlapBox(boxCent, boxSize, 0f, groundLayer);

        // ignore own collider
        if (hit != null && hit.transform.root != transform.root)
        {
            CurrentlyFalling = false;
        }
        else
        {
            CurrentlyFalling = true;
        }
    }
    private void OnDrawGizmosSelected()
    {
        if (_col == null) _col = GetComponent<Collider2D>();
        if (_col == null) return;

        Gizmos.color = CurrentlyFalling ? Color.red : Color.green;
        Vector2 boxSize = new(_col.bounds.size.x * 0.85f, _col.bounds.size.y);
        Vector2 boxCent = new(_col.bounds.center.x, _col.bounds.min.y - (extraHeight * 0.5f));
        Gizmos.DrawWireCube(boxCent, boxSize);
    }
}
