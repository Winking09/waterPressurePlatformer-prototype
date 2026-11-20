using UnityEngine;

public class PressureGunRotateOnY : MonoBehaviour
{   //this is only a visuall component
    public bool ShouldFlipY
    {
        get
        {
            if (transform.eulerAngles.z > 90 && transform.eulerAngles.z < 270) // if inbetween 90 and 270 degrees
            {//rotate
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    private void Update()
    {
        FlipSpriteY();
    }
    private void FlipSpriteY()
    {
        if(ShouldFlipY)
        {
            gameObject.GetComponent<SpriteRenderer>().flipY = true;
            //Debug.Log("Flipping Y");
        }
        else
        {
            gameObject.GetComponent<SpriteRenderer>().flipY = false;
            //Debug.Log("Un-Flipping Y");
        }
        //Debug.Log(TarPos);
    }
}
