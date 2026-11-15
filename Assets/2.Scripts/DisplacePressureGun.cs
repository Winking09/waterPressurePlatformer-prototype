using UnityEngine;

public class DisplacePressureGun : MonoBehaviour
{
    [SerializeField] private Transform rayStartPosition;
    [SerializeField] private float rayDistance;
    [SerializeField] private LayerMask layerToInteract;
    private float distanceToObstruction = 0;
    private bool intersecting = false;


    void FixedUpdate()
    {
        CheckForContact();
    }
    private void CheckForContact()
    {
        RaycastHit2D checkForIntersections = Physics2D.Raycast(rayStartPosition.position, rayStartPosition.up, rayDistance, layerToInteract);
        if (checkForIntersections.collider != null)
        {
            //intersectionPoint = checkForIntersections.point;
            distanceToObstruction = checkForIntersections.distance;
            Debug.DrawRay(rayStartPosition.position, rayStartPosition.up * distanceToObstruction, Color.green);
            intersecting = true;
        }
        else
        {
            distanceToObstruction = 0;
            Debug.DrawRay(rayStartPosition.position, rayStartPosition.up * rayDistance, Color.darkRed);
            //intersectionPoint = Vector2.zero;
            intersecting = false;
        }
        Displace();
    }
    private void Displace()
    {
        if (intersecting)
        {
            Debug.Log("Intersecting");
        }
    }
}
