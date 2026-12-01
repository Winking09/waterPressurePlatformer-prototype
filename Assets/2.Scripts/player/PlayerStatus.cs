using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatus : MonoBehaviour
{
    private static PlayerStatus Instance;
    [SerializeField] private TMP_Text deathCounter;
    [SerializeField] private GameObject diePopUp;
    private int playerDeaths = 0;
    private GameObject player;
    void Awake()
    {
        diePopUp.SetActive(false);
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            player = GameObject.FindGameObjectWithTag("Player");
        }
    }
    public void KillPlayer()
    {
        player.SetActive(false);
        playerDeaths++;
        deathCounter.SetText("Deaths =\n" + playerDeaths);
        //Debug.Log("Damn... you actually died");
        PullUpRetry();
    }
    private void PullUpRetry()
    {
        diePopUp.SetActive(true);
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        diePopUp.SetActive(false);
    }
}
