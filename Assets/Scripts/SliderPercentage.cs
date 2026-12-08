using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderPercentage : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text percentageText;

    private void OnEnable()
    {
        slider.onValueChanged.AddListener(UpdatePercentage);
        UpdatePercentage(slider.value);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(UpdatePercentage);
    }

    public void UpdatePercentage(float value)
    {
        percentageText.text = $"{Mathf.RoundToInt(value * 100)}%";
    }
}