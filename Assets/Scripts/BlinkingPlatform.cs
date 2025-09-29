
using UnityEngine;

public class BlinkingPlatform : MonoBehaviour
{
    public float visibleDuration = 2f;
    public float invisibleDuration = 2f;
    public bool startVisible = true;

    private Renderer platformRenderer;
    private Collider platformCollider;
    private bool isVisible;

    void Start()
    {
        platformRenderer = GetComponent<Renderer>();
        platformCollider = GetComponent<Collider>();

        isVisible = startVisible;
        SetPlatformState(isVisible);

        StartCoroutine(BlinkLoop());
    }

    private System.Collections.IEnumerator BlinkLoop()
    {
        while (true)
        {
            if (isVisible)
            {
                yield return new WaitForSeconds(visibleDuration);
            }
            else
            {
                yield return new WaitForSeconds(invisibleDuration);
            }

            isVisible = !isVisible;
            SetPlatformState(isVisible);
        }
    }

    private void SetPlatformState(bool state) {
        if (platformRenderer != null) platformRenderer.enabled = state;
        if (platformCollider != null) platformCollider.enabled = state;
    }
}
