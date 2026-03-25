using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Thermometer")]
    public Image thermometer;
    public float thermometerValue = 30f;
    public float maxThermometer = 100f;

    [Header("Conversation Cloud")]
    public Image conversationCloud;
    public Sprite conversationCloudGreen;
    public Sprite conversationCloudOrange;
    public Sprite conversationCloudRed;

    [Header("Escalation Event")]
    public float escalationTriggerValue = 65f;
    [HideInInspector] public bool escalationEventTriggered = false;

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

    private void Start()
    {
        UpdateMoodFromThermometer();
        UpdateThermometerImmediate();
        UpdateConversationCloudVisual();
    }

    private void Update()
    {
        UpdateThermometerVisual();
    }

    private float GetMoodModifier()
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

        UpdateMoodFromThermometer();
        UpdateConversationCloudVisual();

        Debug.Log("New thermometer value: " + thermometerValue);
    }

    public void UpdateMoodFromThermometer()
    {
        if (thermometerValue > 50f)
        {
            patientMood = Mood.Angry;
        }
        else
        {
            patientMood = Mood.Happy;
        }
    }

    public bool ShouldTriggerEscalationEvent()
    {
        if (escalationEventTriggered)
        {
            return false;
        }

        return thermometerValue >= escalationTriggerValue;
    }

    public void MarkEscalationEventTriggered()
    {
        escalationEventTriggered = true;
    }

    public int GetRoundedThermometerValue()
    {
        return Mathf.RoundToInt(thermometerValue);
    }

    public int GetRoundedEscalationTriggerValue()
    {
        return Mathf.RoundToInt(escalationTriggerValue);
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

        UpdateConversationCloudVisual();
    }

    private void UpdateThermometerVisual()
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

    private void UpdateConversationCloudVisual()
    {
        if (conversationCloud == null)
        {
            Debug.LogWarning("GameManager: conversationCloud image is not assigned.");
            return;
        }

        Sprite targetSprite;

        if (thermometerValue <= 25f)
        {
            targetSprite = conversationCloudGreen;
        }
        else if (thermometerValue <= 50f)
        {
            targetSprite = conversationCloudOrange;
        }
        else
        {
            targetSprite = conversationCloudRed;
        }

        if (targetSprite == null)
        {
            Debug.LogWarning("GameManager: one or more conversation cloud sprites are not assigned.");
            return;
        }

        conversationCloud.sprite = targetSprite;
        conversationCloud.preserveAspect = true;
    }
}