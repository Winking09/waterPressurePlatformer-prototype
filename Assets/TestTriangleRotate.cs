using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
public class TestTriangleRotate : MonoBehaviour
{
    public Vector3 mouseCoord = Vector2.zero;
    [SerializeField] float divForPos = 0.012f;
    [SerializeField] GameObject mouseImg;
    [SerializeField] bool tryMyFix;
    private Camera cam;
    private float centerX = Screen.width/2; 
    private float centerY = Screen.height/2; 

    // Start is called before the first frame update
    void Start()
    {
        cam = Camera.main;
    }
    public void OnLook(InputValue _inVal)
    {
        FigureOutDirection(_inVal.Get<Vector2>());
    }
    private void FigureOutDirection(Vector2 _inVal)
    {
        if (tryMyFix)
        {
            centerY = cam.WorldToScreenPoint(transform.position).y;
            centerX = cam.WorldToScreenPoint(transform.position).x;
        }

        float relativeX = _inVal.x -centerX;
        float relativeY = _inVal.y -centerY;

        mouseCoord = new(relativeX, relativeY);
    }

    // Update is called once per frame
    void Update()
    {
        mouseImg.transform.position = divForPos * mouseCoord;
        Debug.DrawLine(transform.position, mouseImg.transform.position, Color.red, Time.deltaTime);
        //mouseImg.transform.position = mouseCoord*divForPos;
    }
}
