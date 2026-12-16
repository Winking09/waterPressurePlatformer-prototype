using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;


public class PlayerStatus : MonoBehaviour
{
    [SerializeField] private string songOnStart = "";
    public int currentLevel = 0;
    public int lastScene = -1;
    private int currentScene = 0;
    public static PlayerStatus Instance;
    [SerializeField] private TMP_Text deathCounter;
    [SerializeField] private GameObject pausePanel;
    private InputAction pauseAction;
    private int playerDeaths = 0;
    private GameObject player;
    private List<GameObject> audSources;
    void Start()
    {
        //Debug.Log("Start");
        SetupSystems();
    }
    private void SetupSystems()
    {

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
            player = GameObject.FindGameObjectWithTag("Player");
        }
        pauseAction = InputSystem.actions.FindAction("Pause");
        pausePanel.SetActive(false);

        if(songOnStart != "") MusicManager.Instance.PlayMusic(songOnStart);
        //player.transform.position = GameObject.FindGameObjectWithTag("Spawn").transform.position;
        
        List<GameObject> temp;
        temp = GameObject.FindGameObjectsWithTag("Spawn").ToList();
        foreach(GameObject spawn in temp)
        {
            if (spawn.GetComponent<SpawnCamConfiner>().fromWhichSceneSpawn < 0)
            { // the starting spawn position will be from the one who is lower then 0
                player.transform.position = spawn.transform.position;
                spawn.GetComponent<SpawnCamConfiner>().ChangeCamBounds();
            }
        }
        temp.Clear();
    }
    void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    void Update()
    {
        if (pauseAction.WasPressedThisFrame())
        {
            OnPause();
        }
    }
    public void OnPause()
    {
        Debug.Log("entered the pause");
        if (pausePanel.activeSelf)
        {
            Time.timeScale = 1;
            pausePanel.SetActive(false);
        }
        else
        {
            Time.timeScale = 0;
            pausePanel.SetActive(true);
        }
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        currentScene = SceneManager.GetActiveScene().buildIndex;

        if(GameObject.FindGameObjectsWithTag("Spawn") != null)
        { // find any object with the "Spawn" tag, and put the player there
            Debug.Log("Looking for a spawn");
            if (true)
            {
                List<GameObject> temp;
                bool found = false;
                temp = GameObject.FindGameObjectsWithTag("Spawn").ToList();
                foreach(GameObject spawn in temp)
                {
                    Debug.Log(nameof(spawn));
                    if (spawn.GetComponent<SpawnCamConfiner>().fromWhichSceneSpawn == lastScene)
                    {
                        found = true;
                        Debug.Log("Found a match!");
                        player.transform.position = spawn.transform.position;
                        Camera cam = GameObject.FindGameObjectWithTag("CinemachineCam").GetComponentInChildren<Camera>();
                        cam.transform.position = new(spawn.transform.position.x, spawn.transform.position.y);
                        //break;
                    }
                    Debug.Log("Searchin'");
                }
                if(!found) Debug.LogWarning("Didn't find any matches");
            }
            //else player.transform.position = GameObject.FindGameObjectWithTag("Spawn").transform.position;
        } // if not found, just put the player at origo
        else player.transform.position = Vector2.zero;

        //foreach(GameObject auSo in audSources) auSo.GetComponent<AudioSource>().mute = false;
        audSources.Clear();
    }

    public void ChangeScene(bool specificScene = false, int _levelIndexToLoad = -1)
    {
        //player.transform.position = Vector2.zero;
        lastScene = SceneManager.GetActiveScene().buildIndex;
        audSources = GameObject.FindGameObjectsWithTag("AudioSource").ToList();

        //foreach(GameObject auSo in audSources) auSo.GetComponent<AudioSource>().mute = true;

        if (specificScene)
        {
            if (_levelIndexToLoad >= -1)
            {
                Debug.Log("Going to specified scene");
                SceneManager.LoadScene(_levelIndexToLoad);
            }
            else
            { // return and don't execute code if _levelIndexToLoad is negative
                Debug.LogError("Didn't specify which build index to load!");
                return;
            }
        }
        else if(SceneManager.sceneCountInBuildSettings >= SceneManager.GetActiveScene().buildIndex + 1)
        { // if this scenes build index is smaller OR equal to the amount in the build settings, go thru
            Debug.Log("Going to next scene in build index");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex +1);
        }
        else
        {
            Debug.LogError("Went outside of the scene build index!");
            return;
        }
    }
    public void KillPlayer()
    {
        player.SetActive(false);
        playerDeaths++;
        deathCounter.SetText("Deaths =\n" + playerDeaths);
        Invoke(nameof(Retry),0.3f);
    }
    public void Retry()
    {
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        List<GameObject> spawnPositions = GameObject.FindGameObjectsWithTag("Spawn").ToList();
        bool spawnCeEstReal = false;
        foreach(GameObject spwnPos in spawnPositions)
        {
            if (spwnPos.GetComponent<SpawnCamConfiner>().fromWhichSceneSpawn == lastScene
            && spwnPos.GetComponent<SpawnCamConfiner>().currentLevel == currentLevel)
            {
                spawnCeEstReal = true;
                player.transform.position = spwnPos.transform.position;
            }
        }

        if(spawnCeEstReal) player.SetActive(true);
        else
        {
            Debug.LogError("NO SPAWNS FOUND!!!");
        }
        //diePopUp.SetActive(false);
    }
}