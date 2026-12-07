using System.Threading;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnCamConfiner : MonoBehaviour
{
    /*-----
    attatch this script to a spawn position object
    -----*/

    private CinemachineConfiner2D essentialCam;
    [SerializeField] private Collider2D confiner;
    public int fromWhichSceneSpawn;
    public int currentLevel;
    public void Awake()
    {
        GameObject camObj = GameObject.FindGameObjectWithTag("CinemachineCam");
        essentialCam = camObj.GetComponent<CinemachineConfiner2D>();
        if (confiner == null) GameObject.FindGameObjectWithTag("Confiner").GetComponent<Collider2D>();
    }
    public void ChangeCamBounds()
    {
        CinemachineCamera camObj = GameObject.FindGameObjectWithTag("CinemachineCam").GetComponent<CinemachineCamera>();
        

        essentialCam.BoundingShape2D = confiner;
        FindAnyObjectByType<PlayerStatus>().currentLevel = currentLevel;
        essentialCam.InvalidateBoundingShapeCache(); // Ensures new bounds apply immediately
        camObj.LookAt = null;
    }

}
