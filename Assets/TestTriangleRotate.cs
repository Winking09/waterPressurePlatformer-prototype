using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class TestTriangleRotate : MonoBehaviour
{
    public Vector3 mouseCoord = Vector2.zero;
    [SerializeField] float divForPos = 0.012f;

    [SerializeField] GameObject mouseImg;
    [SerializeField] bool aimAtMouse;
    [SerializeField] bool invertRadius = false;
    [SerializeField] float spaceBetweenCrosshair = 2;
    private Camera cam;
    private float angleForSight; 
    private float centerX = Screen.width/2; 
    private float centerY = Screen.height/2; 

    void Start()
    {
        cam = Camera.main;

    }
    private void FigureOutDirection(Vector2 _inVal)
    {
        if(divForPos == 0)
        {
            divForPos = 1;
        }
        if (aimAtMouse)
        {
            centerY = cam.WorldToScreenPoint(gameObject.transform.position).y;
            centerX = cam.WorldToScreenPoint(gameObject.transform.position).x;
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
        Vector3 targetPos = gameObject.transform.position + (Vector3)(radShootPos * spaceBetweenCrosshair);
        //Debug.Log($"radShootPos = {radShootPos} ");
        mouseImg.transform.position = targetPos;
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
        Debug.DrawLine(transform.position, mouseImg.transform.position, Color.red, Time.deltaTime);
    }
}
