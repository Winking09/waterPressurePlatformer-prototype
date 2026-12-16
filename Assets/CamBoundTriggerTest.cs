using UnityEngine;
using Unity.Cinemachine;
[RequireComponent(typeof(Collider2D))]
public class CamBoundTriggerTest : MonoBehaviour
{
    private Collider2D _iC2D;
    private CinemachineConfiner2D essentialCam;
    void Awake()
    {
        _iC2D = gameObject.GetComponent<Collider2D>();
        
        GameObject camObj = GameObject.FindGameObjectWithTag("CinemachineCam");
        essentialCam = camObj.GetComponent<CinemachineConfiner2D>();
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            Debug.Log("Changin' bounds");
            CinemachineCamera camObj = GameObject.FindGameObjectWithTag("CinemachineCam").GetComponent<CinemachineCamera>();
        
            essentialCam.BoundingShape2D = _iC2D;
            essentialCam.InvalidateBoundingShapeCache(); // Ensures new bounds apply immediately
            camObj.LookAt = null;
        }
    }
}
