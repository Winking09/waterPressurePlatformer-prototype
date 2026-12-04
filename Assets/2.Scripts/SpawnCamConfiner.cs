using Unity.Cinemachine;
using UnityEngine;

public class SpawnCamConfiner : MonoBehaviour
{
    private CinemachineConfiner2D essentialCam;
    [SerializeField] private Collider2D confiner;
    public int fromWhichSceneSpawn;
    public void Awake()
    {
        if (confiner == null) confiner = GameObject.FindGameObjectWithTag("Confiner").GetComponent<Collider2D>();
        GameObject camObj = GameObject.FindGameObjectWithTag("CinemachineCam");
        essentialCam = camObj.GetComponent<CinemachineConfiner2D>();
        essentialCam.BoundingShape2D = confiner;
            //essentialCam.InvalidateBoundingShapeCache(); // Ensures new bounds apply immediately
        

        // Prevents the camera from smoothly gliding across the map to the new spawn
        /*if (camObj.TryGetComponent<CinemachineCamera>(out var vcam))
        {
            vcam.OnTargetObjectWarped(playerTransform, positionDelta);
        }*/
    }

}
