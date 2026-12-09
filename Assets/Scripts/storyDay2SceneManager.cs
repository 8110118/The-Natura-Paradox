using UnityEngine;
using UnityEngine.SceneManagement;  
public class storyDay2SceneManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            fadeController.Instance.fadeToScene("mapOutside");
        }
    }
}
