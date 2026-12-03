using UnityEngine;
[RequireComponent(typeof(Collider2D))]
public class ExitTrigger : MonoBehaviour
{
    [SerializeField] private bool specificScene = false;
    [SerializeField] private int indexToLoad = -1;
    private void Awake()
    {
        if (gameObject.GetComponent<SpriteRenderer>() != null)
        {// hides spriterenderer
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
        }
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            if(specificScene) PlayerStatus.Instance.ChangeScene(true, indexToLoad);
            else PlayerStatus.Instance.ChangeScene();
        }
    }
}
