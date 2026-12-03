using UnityEngine;
//[RequireComponent(typeof(BoxCollider2D))]
public class ACFreeze : MonoBehaviour
{
    [SerializeField] private BoxCollider2D boxColl2D;
    [SerializeField] private Sprite acUnit;
    [SerializeField] private Sprite iceBlock;
    private LayerMask _pLM;
    private int hits;
    private bool frozen = false;
    [SerializeField] private bool startFrozen = false;
    void Start()
    {
        boxColl2D = gameObject.GetComponent<BoxCollider2D>();
        _pLM = boxColl2D.excludeLayers;
        if(startFrozen) FreezePlatform();
        else gameObject.GetComponent<SpriteRenderer>().sprite = acUnit;
    }
    void OnParticleCollision(GameObject other) // change to particle collision
    {
        if (other.CompareTag("PlayerBullet"))
        {
            //Debug.Log("Entered");
            if(hits != 0 && hits%7 == 0 && !frozen)
            {
                //Debug.Log("Freezing");
                FreezePlatform();
                //Debug.Log("hit for ten");
                hits=0;
                frozen = true;
            }
            hits++;
        }
    }
    private void FreezePlatform()
    {
        frozen = true;
        gameObject.GetComponent<SpriteRenderer>().sprite = iceBlock;
        boxColl2D.excludeLayers = 0;
    }
    public void ThawPlatforms()
    {
        if (frozen)
        {
            //Debug.Log("Thawing platform");
            
            boxColl2D.excludeLayers = _pLM;
            gameObject.GetComponent<SpriteRenderer>().sprite = acUnit;
            frozen = false;
        }
    }
}
