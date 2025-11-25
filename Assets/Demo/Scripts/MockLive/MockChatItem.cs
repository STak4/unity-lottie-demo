using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MockChatItem : MonoBehaviour
{
    [SerializeField] private UIGradient _gradient;
    [SerializeField] private TMP_Text _text;

    public void Initialize(string text)
    {
        UpdateGradient();
        _text.text = text;
    }

    private void UpdateGradient()
    {
        _gradient.m_color1 = Random.ColorHSV();
        _gradient.m_color2 = Random.ColorHSV();
        _gradient.m_angle = Random.Range(-180f, 180f);
    }
}
