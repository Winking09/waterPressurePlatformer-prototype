using UnityEngine;
[RequireComponent(typeof(Collider2D))]
public class SpikeKiller : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D col)
    {
        Debug.Log("KILL!!!");
        if(col.CompareTag("Player")) PlayerStatus.Instance.KillPlayer();
    }
}
