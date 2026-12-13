using Unity.Cinemachine;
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
        if(gameObject.GetComponent<SpriteRenderer>() != null) gameObject.GetComponent<SpriteRenderer>().enabled = false;
        essentialCam = camObj.GetComponent<CinemachineConfiner2D>();
        if (confiner == null) GameObject.FindGameObjectWithTag("Confiner").GetComponent<Collider2D>();
    }
    public void ChangeCamBounds()
    {
        /*List<GameObject> allConf = GameObject.FindGameObjectsWithTag("Confiner").ToList();

        string forNumbs = "";
        int numOfNumbs = 0;
        
        foreach (GameObject currConf in allConf)
        {
            string nameOConf = currConf.name;
            char[] indChars = nameOConf.ToCharArray();
            for(int i = 0; i < indChars.Length; i++)
            {
                if (char.IsNumber(indChars[i]))
                {
                    Debug.Log("Found a numbah JSON!!!");
                    Debug.Log($"Its {indChars[i]} on {numOfNumbs}");
                    
                    if(indChars[i].ConvertTo<int>() ==  PlayerStatus.Instance.currentLevel)
                    {
                        forNumbs += indChars[i];
                        break;
                    }
                    numOfNumbs++;
                }
                else
                {
                    Debug.Log(forNumbs);
                    forNumbs = "";
                }
            }

            
            confiner = currConf.GetComponent<Collider2D>();
        }*/
        
        PlayerStatus.Instance.currentLevel = currentLevel;
        PlayerStatus.Instance.lastScene = fromWhichSceneSpawn;
        CinemachineCamera camObj = GameObject.FindGameObjectWithTag("CinemachineCam").GetComponent<CinemachineCamera>();
        
        essentialCam.BoundingShape2D = confiner;
        FindAnyObjectByType<PlayerStatus>().currentLevel = currentLevel;
        essentialCam.InvalidateBoundingShapeCache(); // Ensures new bounds apply immediately
        camObj.LookAt = null;
    }

}
