using UnityEngine;

public class DisplacePressureGun : MonoBehaviour
{
    [SerializeField] private Transform rayStartPosition;
    [SerializeField] private float rayDistance;
    [SerializeField] private float multForOffset = 0.01f;
    [SerializeField] private LayerMask layerToInteract;
    private Vector3 originalLocalPosition;
    private float distanceToObstruction = 0;
    private float currentRecoilOffset = 0;
    private static float currentVelo = 0;
    private readonly float recoilSmoothTime = 0.25f;
    private bool intersecting = false;

    private void Awake()
    {
        originalLocalPosition = transform.localPosition;
    }
    void LateUpdate()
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
        float invertedDistance;
        if (intersecting)
        {   // invert to make sure that the gun moves away more smoothly.
            invertedDistance = (rayDistance * 0.75f)-distanceToObstruction;
        }
        else
        {   // reverrt to 0 when not intersecting;
            invertedDistance = 0;
        }
            Vector3 recoilDir = transform.localRotation * Vector3.right;
            currentRecoilOffset = Mathf.SmoothDamp(currentRecoilOffset, invertedDistance * multForOffset, ref currentVelo, recoilSmoothTime);
            transform.localPosition = originalLocalPosition + (recoilDir * currentRecoilOffset);
    }
}
