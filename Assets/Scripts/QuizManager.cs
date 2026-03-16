using UnityEngine;
using TMPro;

public class QuizManager : MonoBehaviour
{
    public TMP_Text thermometerText;
    public GameManager gameManager;

    void Start()
    {
        UpdateThermometer();
    }

    void UpdateThermometer()
    {
        thermometerText.text = "Thermometer: " + gameManager.thermometerValue;

        if (gameManager.thermometerValue >= 100)
        {
            GameOver();
        }
    }

    public void Option1()
    {
        gameManager.ChooseAnswer(10);
        UpdateThermometer();
    }

    public void Option2()
    {
        gameManager.ChooseAnswer(-5);
        UpdateThermometer();
    }

    public void Option3()
    {
        gameManager.ChooseAnswer(20);
        UpdateThermometer();
    }

    public void Option4()
    {
        gameManager.ChooseAnswer(-10);
        UpdateThermometer();
    }

    void GameOver()
    {
        thermometerText.text = "Patient is too angry! Game Over.";

        foreach (var button in FindObjectsOfType<UnityEngine.UI.Button>())
        {
            button.interactable = false;
        }
    }
}