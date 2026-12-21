using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SoulCounter : MonoBehaviour
{
    //initial souls
    public int souls = -15;
    public TMP_Text soulsText;

    void Start()
    {
        //text on screen plus the amount of souls
        soulsText.text = "Souls: " + souls;
    }

    public void AddSoul()
    {
        //if soul collected
        souls = souls + 1;
        soulsText.text = "Souls: " + souls;
        if (souls >= 0)
        {
            //load the yawning scene if the grim reaper reaches 0 souls
            SceneManager.LoadScene("Scene5");
        }
    }

    public void LoseSoul()
    {
        //if the humaan touches the heart
        souls = souls - 2;
        soulsText.text = "Souls: " + souls;
    }

}
