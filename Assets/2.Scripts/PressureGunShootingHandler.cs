using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine;

public class PressureGunShootingHandler : MonoBehaviour
{
    private InputAction holdAction;
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private GameObject PressureGun;
    [SerializeField] private GameObject nuzzle;
    [Header("Related to the scripts actions")]
    [SerializeField] private GameObject boolet;
    [SerializeField] private float flowRate = 0.2f;
    [SerializeField] private float timeTillDestruction = 0.2f;
    [SerializeField] private float waterForce;
    [SerializeField] private float recoil;
    private bool canSpray = false;
    private Quaternion Aim
    {
        get
        {
            return nuzzle.transform.rotation; // the point where it sprays water from
        }
    }
    private Vector3 PointToShoot
    {
        get
        {
            return gameObject.GetComponent<PlayerAimRotation>().PubTarPos;
        }
    }
    private void Awake()
    {
        holdAction =  InputSystem.actions.FindAction("Attack");
        if(playerMovement == null)
        {
            playerMovement = gameObject.GetComponent<PlayerMovement>();
        }
        StartCoroutine(nameof(SprayWater)); // kickstart the loop
    }
    void OnEnable()
    {
        holdAction.performed += HoldingAttack; // add holdaction to the respective func
        holdAction.canceled += ReleaseAttack; // add holdaction to the respective func
    }
    void OnDisable()
    {
        holdAction.performed -= HoldingAttack; // remove holdaction to the respective func 
        holdAction.canceled -= ReleaseAttack; // remove holdaction to the respective func 
        canSpray = false;
    }
    private void HoldingAttack(InputAction.CallbackContext _inCalCon)
    {
        if (!canSpray)
        {
            Invoke(nameof(KickstartSprayWater), 0.02f); // kickstart the Coroutine when starting to hold the wash
        }
        canSpray = true;
    }
    private void ReleaseAttack(InputAction.CallbackContext _inCalCon)
    {
        StopCoroutine(nameof(SprayWater));
        canSpray = false;
    }
    private void KickstartSprayWater()
    {
        StartCoroutine(nameof(SprayWater));
    }
    private IEnumerator SprayWater()
    {
        while(canSpray)
        {
            GameObject _bO = Instantiate(boolet, nuzzle.transform.position, Aim); // spawn gameobject
            _bO.GetComponent<Rigidbody2D>().AddForce(_bO.transform.up * waterForce, ForceMode2D.Impulse);
            ApplyForce();
            Destroy(_bO, timeTillDestruction); // could change to make it destroy on impact
            yield return Awaitable.WaitForSecondsAsync(flowRate); // Change to get more water
        }
    }
    private void ApplyForce()
    {
        if (playerMovement == null) return;

        float zAngle = PressureGun.transform.eulerAngles.z;

        if (zAngle > 45 && zAngle < 135)
        {
            // Rocket-jump upward boost
            playerMovement.AddRecoil(new Vector2(0f, recoil));
        }
        else
        {
            // Directional knockback opposite to where the nozzle aims
            Vector2 knockback = -nuzzle.transform.up * (recoil / 2f);
            playerMovement.AddRecoil(knockback);
        }
        /*if (PressureGun.transform.eulerAngles.z > 45 && PressureGun.transform.eulerAngles.z < 135) // if it points downwards
        {
            //Debug.Log("Pointing down");
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector3.up * recoil;
            gameObject.GetComponent<Rigidbody2D>().AddForce(PointToShoot * -recoil/16);
            // half of the recoil when down
        }
        else
        {
            //Debug.Log("!Pointing down");
            gameObject.GetComponent<Rigidbody2D>().AddForce(PointToShoot * -recoil/4,ForceMode2D.Impulse);
            // a half-quarter of the recoil when not down
        }*/
    }
}
