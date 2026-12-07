using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine;

public class PressureGunShootingHandler : MonoBehaviour
{
    private InputAction holdAction;
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private ParticleSystem waterEffect;
    [SerializeField] private GameObject PressureGun;
    [SerializeField] private GameObject nuzzle;
    [Header("Related to the scripts actions")]
    [SerializeField] private float flowRate = 0.2f;
    //[SerializeField] private float waterForce;
    [SerializeField] private float recoil;
    [Header("Visual recoil related")]
    [SerializeField] private float visualGunRecoil = 0.3f; // gun kickback in local units
    [SerializeField] private float recoilSmoothTime = 0.08f; // lower for snappier kickback
    
    private Vector3 OriginalLocalPos
    {
        get
        {
            return PressureGun.transform.localPosition;
        }
    }
    private float currentRecoilOffset = 0f;
    private float currentVelo = 0f; // velocity tracker for MathF.SmoothDamp
    /*--------------------------*/
    [HideInInspector]
    public bool canSpray = false;
    private bool spraying = false;
    private void Awake()
    {
        SetupSystems();
    }
    private void SetupSystems()
    {
        waterEffect.Stop();
        holdAction =  InputSystem.actions.FindAction("Attack");
        if(playerMovement == null)
        {
            playerMovement = gameObject.GetComponent<PlayerMovement>();
        }
        StartCoroutine(nameof(SprayWater)); // kickstart the loop
    }
    void OnEnable()
    {
        holdAction.started += StartedAttack; // add holdaction to the respective func
        holdAction.performed += HoldingAttack; // add holdaction to the respective func
        holdAction.canceled += ReleaseAttack; // add holdaction to the respective func
        canSpray = true;
        StartCoroutine(SprayWater());
    }
    void OnDisable()
    {
        holdAction.started -= StartedAttack; // add holdaction to the respective func
        holdAction.performed -= HoldingAttack; // remove holdaction to the respective func 
        holdAction.canceled -= ReleaseAttack; // remove holdaction to the respective func 
        canSpray = false;
        StopCoroutine(SprayWater());
        waterEffect.Clear();
    }

    private void StartedAttack(InputAction.CallbackContext _inCalCon)
    {
        SoundManager.Instance.PlaySound3D("Spraying", PressureGun);
    }
    private void HoldingAttack(InputAction.CallbackContext _inCalCon)
    {
        spraying = true;
    }
    private void ReleaseAttack(InputAction.CallbackContext _inCalCon)
    {
        spraying = false;
        SoundManager.Instance.FadeOutLooping3D("Spraying", 0.2f);
    }
    private void LateUpdate()
    {
        CalculateOffset();
    }
    private void CalculateOffset()
    {
        // calculate offset. push back when spraying, none when resting
        float targetOffset = spraying ? visualGunRecoil : 0f;

        //smooth damp towards offset
        currentRecoilOffset = Mathf.SmoothDamp(currentRecoilOffset, targetOffset, ref currentVelo, recoilSmoothTime);

        //apply the offset in opposite dir of nozzle aim
        Vector3 recoilDirection = PressureGun.transform.localRotation * Vector3.right;
        PressureGun.transform.localPosition = OriginalLocalPos + (recoilDirection * currentRecoilOffset);
    }
    private IEnumerator SprayWater()
    {
        //Debug.Log("Entered SprayWater IEnumerator");
        while(true)
        {
            if (spraying && canSpray)
            {
                waterEffect.Play();
                ApplyForce();
            }
            else
            {
                waterEffect.Stop();
            }
            yield return Awaitable.WaitForSecondsAsync(flowRate); // Change to get more water
        }
    }
    private void ApplyForce()
    {
        if (playerMovement == null) return;

        float zAngle = PressureGun.transform.eulerAngles.z;

        if (zAngle > 45 && zAngle < 135 && playerMovement.jumped)
        {
            // rocket-jump upward boost
            playerMovement.AddThrust(new Vector2(0f, recoil)*1.75f);
        }
        else if (zAngle > 45 && zAngle < 135)
        {
            // ditto, but start losing height
            playerMovement.AddThrust(new Vector2(0f, recoil));
        }
        else
        {
            // Directional knockback opposite to where the nozzle aims
            Vector2 knockback = -nuzzle.transform.up * (recoil / 2);
            playerMovement.AddThrust(knockback);
        }
    }
}
