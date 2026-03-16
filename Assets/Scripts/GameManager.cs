using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Thermometer")]
    public Image thermometer;
    public float thermometerValue = 30f;
    public float maxThermometer = 100f;

    public enum Mood
    {
        Neutral,
        Happy,
        Sad,
        Angry
    }

    [Header("Patient Mood")]
    public Mood patientMood = Mood.Angry;

    [Header("Mood Modifiers")]
    public float neutralModifier = 1f;
    public float happyModifier = 0.8f;
    public float sadModifier = 1.1f;
    public float angryModifier = 1.2f;

    void Start()
    {
        if (thermometerValue > 50f)
        {
            patientMood = Mood.Angry;
        }
        else
        {
            patientMood = Mood.Happy;
        }

        UpdateThermometerImmediate();
    }

    void Update()
    {
        UpdateThermometerVisual();
    }

    float GetMoodModifier()
    {
        switch (patientMood)
        {
            case Mood.Happy:
                return happyModifier;
            case Mood.Sad:
                return sadModifier;
            case Mood.Angry:
                return angryModifier;
            default:
                return neutralModifier;
        }
    }

    public void ChooseAnswer(float answerValue)
    {
        float modifier = GetMoodModifier();
        float result = answerValue * modifier;

        thermometerValue += result;
        thermometerValue = Mathf.Clamp(thermometerValue, 0f, maxThermometer);

        Debug.Log("New thermometer value: " + thermometerValue);
    }

    public void UpdateThermometerImmediate()
    {
        if (thermometer != null)
        {
            thermometer.fillAmount = thermometerValue / maxThermometer;
        }
        else
        {
            Debug.LogWarning("GameManager: thermometer image is not assigned.");
        }
    }

    void UpdateThermometerVisual()
    {
        if (thermometer != null)
        {
            thermometer.fillAmount = Mathf.Lerp(
                thermometer.fillAmount,
                thermometerValue / maxThermometer,
                Time.deltaTime * 10f
            );
        }
    }
}