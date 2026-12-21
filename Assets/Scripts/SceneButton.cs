using UnityEngine;
using UnityEngine.SceneManagement;
//for the buuttons to loadd a ddifferent scene when clicked
public class SceneButton : MonoBehaviour
{
    public void skipScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
