using UnityEngine;
using UnityEngine.SceneManagement;

// to load new scene if player comes in contact with the portal
public class BossPortal : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            SceneManager.LoadScene("Scene3");
        }
    }
}
