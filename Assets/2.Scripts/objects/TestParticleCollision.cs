using UnityEngine;

public class TestParticleCollision : MonoBehaviour
{
    public int hits = 0;


    public void OnParticleCollision(GameObject other)
    {

        if (other.CompareTag("PlayerBullet"))
        {
            //Debug.Log("Accepted coll");
            if(hits != 0 && hits%20 == 0)
            {
                //Debug.Log("hit for ten");
                SoundManager.Instance.PlaySound3D("Boom", gameObject);
                hits=0;
            }
            hits++;
        }
    }

}
