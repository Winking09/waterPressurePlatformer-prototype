using UnityEngine;
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Animator))]
public class Geyser : MonoBehaviour
{
    private static readonly int EruptHash = Animator.StringToHash("Erupt");
    private BoxCollider2D _c2D;
    private Animator animator;
    [SerializeField] private float pushForceUp;
    void Start()
    {
        _c2D = gameObject.GetComponent<BoxCollider2D>();
        animator = gameObject.GetComponent<Animator>();
    }

    void OnTriggerStay2D(Collider2D col)
    {
        if (col.isTrigger || !col.CompareTag("Player")) return;
        if (col.CompareTag("Player") && col.GetComponent<PlayerMovement>().jumped)
        {
            SoundManager.Instance.PlaySound3D("Geyser erupt" ,gameObject);
            animator.SetTrigger(EruptHash);
            col.GetComponent<PlayerMovement>().AddRecoil(Vector2.up * pushForceUp);
            //Debug.Log("Geyser");
        }
    }
}
