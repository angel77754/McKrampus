using UnityEngine;

public class BackMain : MonoBehaviour
{
    public void BacktoMain()
    {
        GameManager.gmInstance.SceneChange("PressStart");
    }
}
