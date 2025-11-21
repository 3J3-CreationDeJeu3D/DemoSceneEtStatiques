using UnityEngine;
using UnityEngine.SceneManagement;


public class NavigationScene : MonoBehaviour
{
    [SerializeField] string laScene;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Space))
        {
            // changement de scène
            SceneManager.LoadScene(laScene);
        
        }
    }
}
