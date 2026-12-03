using UnityEngine;
using UnityEngine.Events;

public class InteractionForObjects : MonoBehaviour
{
    public bool shouldIBeResetExternally = false;
    public UnityEvent interactionWithObject;
    public bool canIBeInteractedWith = true;
    [SerializeField] private float cooldownTime = 3;
    /*---------*/
    private int hits = 0;
    [SerializeField] private int moduloHits = 10;
    void Start()
    {
        gameObject.GetComponent<SpriteRenderer>().color = Color.green;
    }
    private void InvokeCooldown()
    {
        if (!shouldIBeResetExternally && canIBeInteractedWith) // only use if its doesn't reset itself
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.crimson;
            canIBeInteractedWith = false;
            Invoke(nameof(ResetInteractability), cooldownTime);
            interactionWithObject.Invoke();
        }
    }
    /*private IEnumerator GoThroughInteractions()
    {
        for(int i = 0; i < interactionWithObject.Count; i++)
        {
            if(interactionWithObject[i] == null)
            {
                Debug.LogWarning("This event doesn't exist");
            }
            else
            {
                interactionWithObject[i].Invoke();
            }
        }
        yield return null;
    }*/
    private void OnParticleCollision(GameObject other)
    {

        if (other.CompareTag("PlayerBullet"))
        {
            //Debug.Log("Accepted coll");
            if(hits != 0 && hits % moduloHits == 0 && canIBeInteractedWith)
            {
                //Debug.Log("hit for ten");
                SoundManager.Instance.PlaySound3D("Dink", gameObject);
                hits=0;
                InvokeCooldown();
            }
            hits++;
        }
    }
    public void ResetInteractability()
    {
        canIBeInteractedWith = true;
        gameObject.GetComponent<SpriteRenderer>().color = Color.green;
    }
}