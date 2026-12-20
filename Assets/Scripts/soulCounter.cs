using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SoulCounter : MonoBehaviour
{
    public int souls = 3;
    public TMP_Text soulsText;

    void Start()
    {
        soulsText.text = "Souls: " + souls;
    }

    public void AddSoul()
    {
        souls = souls + 1;
        soulsText.text = "Souls: " + souls;
        if (souls >= 0)
        {
            SceneManager.LoadScene("Scene5");
        }
    }

    public void LoseSoul()
    {
        souls = souls - 2;
        soulsText.text = "Souls: " + souls;
    }

}
