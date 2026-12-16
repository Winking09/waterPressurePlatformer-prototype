using UnityEngine;
using UnityEngine.SceneManagement;
[RequireComponent(typeof(Collider2D))]
public class TriggerForTransitions : MonoBehaviour
{
    [SerializeField] private SpawnCamConfiner targetDestination;
    [SerializeField] private bool endOfStage = false;
    [SerializeField] private int sceneToLoad = 0;
    [SerializeField] private string songName = "";
    private Collider2D col2D;

    void Awake()
    {
        col2D = gameObject.GetComponent<Collider2D>();
        col2D.isTrigger = true;
        if(gameObject.GetComponent<SpriteRenderer>()!=null) gameObject.GetComponent<SpriteRenderer>().enabled = false;
    }
    /*private void Update()
    {
        RaycastHit2D _rH2D = Physics2D.Raycast(targetDestination.transform.position, Vector2.down, Mathf.Infinity, 6);
        if (_rH2D)
        {
            Debug.DrawRay(targetDestination.transform.position, Vector2.down, Color.green, _rH2D.distance);
            Debug.Log(_rH2D.distance);
        }
        else Debug.DrawRay(targetDestination.transform.position, Vector2.down, Color.tomato);
    }*/

    public void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            SetNewRoom();
        }
    }
    private void SetNewRoom()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (endOfStage)
        {
            if (songName != "")
            {
                MusicManager.Instance.PlayMusic(songName);
                //MusicManager.Instance.StopMusic();
            }
            //else MusicManager.Instance.StopMusic();
            SceneManager.LoadScene(sceneToLoad);
            //PlayerStatus.Instance.GetComponentInParent<GameObject>().SetActive(false);
            player.GetComponent<PlayerStatus>().Retry();
            player.transform.position = Vector2.zero;

            player.transform.position = Vector2.zero;
            return;
        }
        //targetDestination.ChangeCamBounds();
        /*RaycastHit2D _rH2D = Physics2D.Raycast(targetDestination.transform.position, Vector2.down, Mathf.Infinity, 6);
        if (_rH2D)
        {
            Debug.DrawRay(targetDestination.transform.position, Vector2.down, Color.green, _rH2D.distance);
        }
        else Debug.DrawRay(targetDestination.transform.position, Vector2.down, Color.tomato);*/
        GameObject.FindGameObjectWithTag("HandlingVar").GetComponent<PlayerStatus>().currentLevel = targetDestination.currentLevel;
        GameObject.FindGameObjectWithTag("HandlingVar").GetComponent<PlayerStatus>().lastScene = targetDestination.fromWhichSceneSpawn;
        player.transform.position = targetDestination.transform.position;
    }
}
