using UnityEngine;
[RequireComponent(typeof(BoxCollider2D))]
public class ACFreeze : MonoBehaviour
{
    private BoxCollider2D boxColl2D;
    [SerializeField] private Sprite acUnit;
    [SerializeField] private Sprite iceBlock;
    private LayerMask _pLM;
    private int hits;
    [SerializeField] private int moduloHits = 10;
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
            if(hits != 0 && hits%moduloHits == 0 && !frozen)
            {
                gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                //Debug.Log("Freezing");
                FreezePlatform();
                //Debug.Log("hit for ten");
                hits=0;
                frozen = true;

            }
            else if (!frozen)
            {
                gameObject.GetComponent<SpriteRenderer>().color += Color.blue/moduloHits;
                hits++;
            }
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
