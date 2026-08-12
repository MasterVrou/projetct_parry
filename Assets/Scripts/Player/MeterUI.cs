using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MeterUI : MonoBehaviour
{
    [SerializeField] private MeterResource meter;
    [SerializeField] private Slider meterSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private Color sheathedColor = Color.cyan;
    [SerializeField] private Color drawnColor = Color.red;
    [SerializeField] private SwordController swordController;

    private void Update()
    {
        if (meter == null || meterSlider == null) return;

        meterSlider.value = meter.Current / meter.Max;

        if (fillImage != null && swordController != null)
        {
            fillImage.color = swordController.CurrentState == SwordState.Drawn ? drawnColor : sheathedColor;
        }
    }
}
