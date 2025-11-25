using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class FadeInAnim : MonoBehaviour
{
    public float Duration = 0.5f;
    [SerializeField] private CanvasGroup canvasGroup;
    private float _elapsed = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasGroup.alpha = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        var value = Mathf.InverseLerp(0,Duration,_elapsed);
        canvasGroup.alpha = value;
        _elapsed += Time.deltaTime;
    }
}
