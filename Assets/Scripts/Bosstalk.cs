using UnityEngine;
using TMPro;
using System.Collections;

public class BossTalk : MonoBehaviour
{
    public TMP_Text bossText;
    [TextArea] public string message = "You lazy disgrace, you slept through your shift and got us in soul debt. Recover it or you're FIRED";
    public float letterDelay = 0.05f;
    private bool hasTalked = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player" && hasTalked == false)
        {
            hasTalked = true;
            StartCoroutine(TypeText());
        }
    }
    //co routine to make the text appear letter by letter
    IEnumerator TypeText()
    {
        bossText.text = "";
        for (int i = 0; i < message.Length; i++)
        {
            bossText.text = bossText.text + message[i];
            yield return new WaitForSeconds(letterDelay);
        }
    }
}
