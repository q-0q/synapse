using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleTutorial : MonoBehaviour
{
    float transition_time = 0.1f;
    bool isOpen = false;

    public void open()
    {
        StartCoroutine(openRoutine());
    }

    IEnumerator openRoutine()
    {
        isOpen = true;
        GetComponent<CanvasGroup>().blocksRaycasts = true;
        for (float elapsed = 0; elapsed < transition_time; elapsed += Time.deltaTime)
        {
            update_alpha(elapsed / transition_time);
            yield return null;
        }
        update_alpha(1f);
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1") && isOpen)
        {
            StartCoroutine(closeRoutine());
        }
    }

    IEnumerator closeRoutine()
    {
        isOpen = false;
        GetComponent<CanvasGroup>().blocksRaycasts = false;
        for (float elapsed = 0; elapsed < transition_time; elapsed += Time.deltaTime)
        {
            update_alpha(1f - (elapsed / transition_time));
            yield return null;
        }
        update_alpha(0f);
    }

    void update_alpha(float alpha)
    {
        GetComponent<CanvasGroup>().alpha = alpha;
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
        {
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }
    }
}
