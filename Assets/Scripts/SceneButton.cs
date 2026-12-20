using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneButton : MonoBehaviour
{
    public void skipScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
