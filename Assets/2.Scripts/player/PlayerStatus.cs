using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerStatus : MonoBehaviour
{
    private static PlayerStatus Instance;
    [SerializeField] private TMP_Text deathCounter;
    [SerializeField] private GameObject pausePanel;
    private InputAction pauseAction;
    private int playerDeaths = 0;
    private GameObject player;
    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            player = GameObject.FindGameObjectWithTag("Player");
        }
        pauseAction = InputSystem.actions.FindAction("Pause");
        pausePanel.SetActive(false);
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

    public void ChangeScene(bool specificScene = false, int _levelIndexToLoad = -1)
    {
        if (specificScene)
        {
            if (_levelIndexToLoad >= -1)
            {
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
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex +1);
        }
        else
        {
            Debug.LogError("Went outside of the scene build index!");
            return;
        }

        if(GameObject.FindGameObjectWithTag("Spawn") != null)
        { // find any object with the "Spawn" tag, and put the player there
            player.transform.position = GameObject.FindGameObjectWithTag("Spawn").transform.position;
        } // if not found, just put the player at origo
        else player.transform.position = Vector2.zero;


    }
    public void KillPlayer()
    {
        player.SetActive(false);
        playerDeaths++;
        deathCounter.SetText("Deaths =\n" + playerDeaths);
        Invoke(nameof(Retry),0.5f);
    }
    private void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        //diePopUp.SetActive(false);
    }
}
