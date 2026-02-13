using UnityEngine;
using UnityEditor;

[ExecuteInEditMode()]
public class ScreenCaprtures 
{

    [MenuItem("ScreenShot/TakeShot")]
    public static void TakeScreenShot()
    {

        ScreenCapture.CaptureScreenshot("C:/Users/gamin/OneDrive/Bureau/ScreenShot/fromeUnity.png");
        Debug.Log("ScreenShot taken");
    }
}
