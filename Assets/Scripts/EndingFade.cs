using System.Collections;
using UnityEngine;

public class EndingFade : MonoBehaviour
{
    public float fadeTime = 2f;          // seconds to fully fade in
    private SpriteRenderer spriteRenderer;
    public CanvasGroup restartButton;     

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = new Color(1f, 1f, 1f, 0f);   // start invisible
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float speed = 1f / fadeTime;     // how much alpha to add per second
        float alpha = 0f;

        while (alpha < 1f)
        {
            alpha = Mathf.MoveTowards(alpha, 1f, speed * Time.deltaTime);
            spriteRenderer.color = new Color(1f, 1f, 1f, alpha);
            restartButton.alpha = alpha;
            yield return null;           // loop after a franme 
        }
    }
}