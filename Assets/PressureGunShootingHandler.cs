using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine;

public class PressureGunShootingHandler : MonoBehaviour
{
    private InputAction holdAction;
    [SerializeField] private GameObject PressureGun;
    [SerializeField] private GameObject nuzzle;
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
            return nuzzle.transform.rotation;
        }
    }
    private Vector3 PointToShoot
    {
        get
        {
            return gameObject.GetComponent<TestTriangleRotate>().PubTarPos;
        }
    }
    private void Awake()
    {
        holdAction =  InputSystem.actions.FindAction("Attack");
        StartCoroutine(nameof(SprayWater));
    }
    void OnEnable()
    {
        holdAction.performed += HoldingAttack;
        holdAction.canceled += ReleaseAttack;
    }
    void OnDisable()
    {
        holdAction.performed -= HoldingAttack;
        holdAction.canceled -= ReleaseAttack;
        canSpray = false;
    }
    private void HoldingAttack(InputAction.CallbackContext _inCalCon)
    {
        if (!canSpray)
        {
            Invoke(nameof(KickstartSprayWater), 0.02f);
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
            GameObject _bO = Instantiate(boolet, nuzzle.transform.position, Aim);
            _bO.GetComponent<Rigidbody2D>().AddForce(_bO.transform.up * waterForce, ForceMode2D.Impulse);
            ApplyForce();
            Destroy(_bO, timeTillDestruction);
            yield return Awaitable.WaitForSecondsAsync(flowRate);
        }
    }
    private void ApplyForce()
    {

        Debug.Log(PressureGun.transform.eulerAngles.z > 45 && PressureGun.transform.eulerAngles.z < 135);
        for (int i = 0; i < 5; i++)
        {

            if (PressureGun.transform.eulerAngles.z > 45 && PressureGun.transform.eulerAngles.z < 135)
            {
                Debug.Log("Pointing down");
                gameObject.GetComponent<Rigidbody2D>().AddForce(Vector3.up * recoil);
                gameObject.GetComponent<Rigidbody2D>().AddForce(PointToShoot * -recoil);
            }
            else
            {
                Debug.Log("!Pointing down");

                gameObject.GetComponent<Rigidbody2D>().AddForce(PointToShoot * -recoil/4);
            }
            //yield return Awaitable.WaitForSecondsAsync(flowRate);
        }
    }
}
