using UnityEngine;
[RequireComponent(typeof(Collider2D))]
public class SpikeKiller : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D coll)
    {
        if(coll.CompareTag("Player")) PlayerStatus.Instance.KillPlayer();
    }
}
