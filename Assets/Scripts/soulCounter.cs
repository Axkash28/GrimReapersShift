using UnityEngine;
using TMPro;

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
    }

    public void LoseSoul()
    {
        souls = souls - 2;
        soulsText.text = "Souls: " + souls;
    }
}