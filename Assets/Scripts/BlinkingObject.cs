using UnityEngine;

public class CustomBlinkingObject : MonoBehaviour
{

    public float startDelay = 5f;

    public float toggleInterval = 5f;

    private Renderer objectRenderer;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();

        InvokeRepeating("ToggleVisibility", startDelay, toggleInterval);
    }

    void ToggleVisibility()
    {
        if (objectRenderer != null)
        {
            gameObject.SetActive(!gameObject.activeSelf);
        }
    }
}
