using UnityEngine;
public class EnsureDontDestOnLoad : MonoBehaviour
{
    void Awake()
    {
        if(GameObject.FindGameObjectsWithTag("Essential").Length > 1 && FindAnyObjectByType<EnsureDontDestOnLoad>() != null)
        {
            Debug.Log("DESTROY!!! -Sisyphus prime");
            Destroy(gameObject);
            return;
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
