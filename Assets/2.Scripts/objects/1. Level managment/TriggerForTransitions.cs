using UnityEngine;
[RequireComponent(typeof(Collider2D))]
public class TriggerForTransitions : MonoBehaviour
{
    [SerializeField] private SpawnCamConfiner targetDestination;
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
        targetDestination.ChangeCamBounds();
        /*RaycastHit2D _rH2D = Physics2D.Raycast(targetDestination.transform.position, Vector2.down, Mathf.Infinity, 6);
        if (_rH2D)
        {
            Debug.DrawRay(targetDestination.transform.position, Vector2.down, Color.green, _rH2D.distance);
        }
        else Debug.DrawRay(targetDestination.transform.position, Vector2.down, Color.tomato);*/
        player.transform.position = targetDestination.transform.position;
    }
}
