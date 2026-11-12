using UnityEngine.InputSystem;
using UnityEngine;
public class PlayerAimRotation : MonoBehaviour
{
    [HideInInspector]
    public Vector3 mouseCoord = Vector2.zero;
    //public GameObject mouseImg;
    public GameObject heldTool;
    [SerializeField] private float spaceBetweenCrosshair = 3;
    [Header("Aiming options")]
    public bool aimAtMouse;
    public bool invertRadius = false;
    private Camera cam;
    private float angleForSight; 
    private Vector3 targetPos;
    private float centerX = Screen.width/2; // X-axis center
    private float centerY = Screen.height/2; // Y-axis center
    public float PubAngForSight
    {
        get
        {
            return angleForSight;
        }
    }
    public Vector3 PubTarPos // used for PressureGun script
    {
        get
        {
            return targetPos;
        }
    }

    void Awake()
    {
        cam = Camera.main;
    }
    private void FigureOutDirection(Vector2 _inVal)
    {
        if (aimAtMouse)
        {
            centerX = cam.WorldToScreenPoint(gameObject.transform.position).x;
            centerY = cam.WorldToScreenPoint(gameObject.transform.position).y;
        }
        else
        {
            centerX = Screen.width / 2;
            centerY = Screen.height / 2;
        }

        float relativeX = _inVal.x -centerX;// get the pos of mouse with the _inVal and remove the center
        float relativeY = _inVal.y -centerY;// get the pos of mouse with the _inVal and remove the center

        mouseCoord = new(relativeX, relativeY);
        // gets the angle from the center of screen to the mouse 
        angleForSight = Mathf.Atan2(relativeX, -relativeY) * Mathf.Rad2Deg;
    }
    private void ConvertAngleToPlayer()
    {
        float _angleRad;
        if (invertRadius)// inverts the selection of the radius
        {
            _angleRad = (angleForSight + 90) * Mathf.Deg2Rad;
        }
        else
        {
            _angleRad = (angleForSight - 90) * Mathf.Deg2Rad;
        }
        Vector2 radShootPos = new(Mathf.Cos(_angleRad), Mathf.Sin(_angleRad));
        targetPos = gameObject.transform.position + (Vector3)(radShootPos * spaceBetweenCrosshair);
        //Debug.Log($"radShootPos = {radShootPos} ");
        Quaternion rotationForTool = Quaternion.AngleAxis(angleForSight + 90, Vector3.forward);//used to rotate the gun
        heldTool.transform.rotation = rotationForTool;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(Mouse.current != null)
        {
            Vector2 mouPos = Mouse.current.position.ReadValue();
            FigureOutDirection(mouPos);
        }
        ConvertAngleToPlayer();
        //Debug.Log($"mousecoord = {mouseCoord} ");
        Debug.DrawLine(transform.position, targetPos, Color.red, Time.deltaTime);
    }
}
