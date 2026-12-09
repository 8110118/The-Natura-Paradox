using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class mainMenuManager : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame || 
            Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
            {
                fadeController.Instance.fadeToScene("storyDay1Scene");
            }
    }
}
