using UnityEngine;
using TMPro;

public class RandomTextColorTMP : MonoBehaviour
{
    public TextMeshProUGUI uiText;
    public float changeInterval = 2f;
    public float lerpSpeed = 2f;

    private Color targetColor;

    void Start()
    {
        if (uiText == null)
        {
            Debug.LogWarning("No TMP text assigned!");
            return;
        }

        targetColor = GetRandomColor();
        InvokeRepeating(nameof(SetNewTargetColor), 0f, changeInterval);
    }

    void Update()
    {
        if (uiText != null)
        {
            uiText.color = Color.Lerp(uiText.color, targetColor, Time.deltaTime * lerpSpeed);
        }
    }

    void SetNewTargetColor()
    {
        targetColor = GetRandomColor();
    }

    Color GetRandomColor()
    {
        return new Color(Random.value, Random.value, Random.value);
    }
}
