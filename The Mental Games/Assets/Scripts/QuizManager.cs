using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class QuizManager : MonoBehaviour
{
    [Header("References")]
    public Scenario1Database database;
    public GameManager gameManager;
    public UIDocument uiDocument;

    [Header("Scene Dialogue")]
    public TextMeshProUGUI dialogueText;
    public GameObject dialogueBubbleObject;

    [Header("Peter Scene Objects")]
    public GameObject peterHappyObject;
    public GameObject peterAngryObject;

    [Header("Thermometer Scene Objects")]
    public GameObject thermometerRootObject;

    [Header("Scene Loading")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Timing")]
    public float lineDelay = 1.2f;

    private DialogueNode currentNode;
    private bool isSequencePlaying = false;
    private bool conversationEnded = false;

    private VisualElement root;
    private Label thermometerText;
    private VisualElement optionsContainer;

    private VisualElement gameOverOverlay;
    private Label gameOverTitle;
    private Label gameOverResult;
    private Label gameOverThermometer;
    private Button backToMenuButton;

    private Button optionButton1;
    private Button optionButton2;
    private Button optionButton3;
    private Button optionButton4;
    private Button[] optionButtons;

    private void Start()
    {
        if (database == null)
        {
            Debug.LogError("QuizManager: database reference is missing.");
            return;
        }

        if (gameManager == null)
        {
            Debug.LogError("QuizManager: gameManager reference is missing.");
            return;
        }

        if (uiDocument == null)
        {
            Debug.LogError("QuizManager: uiDocument reference is missing.");
            return;
        }

        if (dialogueText == null)
        {
            Debug.LogError("QuizManager: dialogueText reference is missing.");
            return;
        }

        root = uiDocument.rootVisualElement;

        if (root == null)
        {
            Debug.LogError("QuizManager: rootVisualElement is null.");
            return;
        }

        thermometerText = root.Q<Label>("thermometer-text");
        optionsContainer = root.Q<VisualElement>("options-container");

        optionButton1 = root.Q<Button>("option-button-1");
        optionButton2 = root.Q<Button>("option-button-2");
        optionButton3 = root.Q<Button>("option-button-3");
        optionButton4 = root.Q<Button>("option-button-4");

        gameOverOverlay = root.Q<VisualElement>("game-over-overlay");
        gameOverTitle = root.Q<Label>("game-over-title");
        gameOverResult = root.Q<Label>("game-over-result");
        gameOverThermometer = root.Q<Label>("game-over-thermometer");
        backToMenuButton = root.Q<Button>("back-to-menu-button");

        if (thermometerText == null) Debug.LogError("QuizManager: thermometer-text was not found.");
        if (optionsContainer == null) Debug.LogError("QuizManager: options-container was not found.");
        if (optionButton1 == null) Debug.LogError("QuizManager: option-button-1 was not found.");
        if (optionButton2 == null) Debug.LogError("QuizManager: option-button-2 was not found.");
        if (optionButton3 == null) Debug.LogError("QuizManager: option-button-3 was not found.");
        if (optionButton4 == null) Debug.LogError("QuizManager: option-button-4 was not found.");
        if (gameOverOverlay == null) Debug.LogError("QuizManager: game-over-overlay was not found.");
        if (gameOverTitle == null) Debug.LogError("QuizManager: game-over-title was not found.");
        if (gameOverResult == null) Debug.LogError("QuizManager: game-over-result was not found.");
        if (gameOverThermometer == null) Debug.LogError("QuizManager: game-over-thermometer was not found.");
        if (backToMenuButton == null) Debug.LogError("QuizManager: back-to-menu-button was not found.");

        if (optionButton1 == null || optionButton2 == null || optionButton3 == null || optionButton4 == null)
        {
            return;
        }

        optionButtons = new Button[]
        {
            optionButton1,
            optionButton2,
            optionButton3,
            optionButton4
        };

        optionButton1.clicked += () => ChooseOption(0);
        optionButton2.clicked += () => ChooseOption(1);
        optionButton3.clicked += () => ChooseOption(2);
        optionButton4.clicked += () => ChooseOption(3);

        if (backToMenuButton != null)
        {
            backToMenuButton.clicked += ReturnToMainMenu;
        }

        if (gameOverOverlay != null)
        {
            gameOverOverlay.style.display = DisplayStyle.None;
        }

        SetConversationUIVisible(true);
        UpdateThermometerText();
        UpdatePeterMood();
        LoadNode("Q0");
    }

    public void LoadNode(string nodeId)
    {
        if (!database.nodeLookup.ContainsKey(nodeId))
        {
            Debug.LogError("Node not found: " + nodeId);
            return;
        }

        currentNode = database.nodeLookup[nodeId];

        StopAllCoroutines();
        StartCoroutine(ShowNodeSequence());
    }

    private IEnumerator ShowNodeSequence()
    {
        isSequencePlaying = true;
        HideAllButtons();
        dialogueText.text = string.Empty;

        if (currentNode.isEnding)
        {
            conversationEnded = true;
            ShowGameOverMenu(currentNode);
            yield break;
        }

        dialogueText.text = currentNode.line1;
        yield return new WaitForSeconds(lineDelay);

        if (!string.IsNullOrWhiteSpace(currentNode.line2))
        {
            dialogueText.text += "\n\n" + currentNode.line2;
            yield return new WaitForSeconds(lineDelay);
        }

        ShowButtonsForCurrentNode();
        isSequencePlaying = false;
    }

    private void ShowButtonsForCurrentNode()
    {
        if (currentNode == null || currentNode.options == null)
        {
            return;
        }

        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (i < currentNode.options.Length)
            {
                optionButtons[i].style.display = DisplayStyle.Flex;
                optionButtons[i].SetEnabled(true);
                optionButtons[i].text = currentNode.options[i].buttonText;
            }
            else
            {
                optionButtons[i].style.display = DisplayStyle.None;
            }
        }
    }

    public void ChooseOption(int index)
    {
        if (conversationEnded) return;
        if (isSequencePlaying) return;
        if (currentNode == null) return;
        if (currentNode.options == null) return;
        if (index < 0 || index >= currentNode.options.Length) return;

        DialogueOption chosenOption = currentNode.options[index];

        gameManager.ChooseAnswer(chosenOption.thermometerChange);
        gameManager.UpdateThermometerImmediate();
        gameManager.UpdateMoodFromThermometer();

        UpdateThermometerText();
        UpdatePeterMood();

        if (gameManager.thermometerValue >= gameManager.maxThermometer)
        {
            LoadNode("END_GAMEOVER");
            return;
        }

        LoadNode(chosenOption.nextId);
    }

    private void UpdateThermometerText()
    {
        if (thermometerText != null && gameManager != null)
        {
            thermometerText.text = "Thermometer: " + gameManager.GetRoundedThermometerValue();
        }
    }

    private void UpdatePeterMood()
    {
        bool isAngry = gameManager != null && gameManager.thermometerValue > 50f;

        if (peterHappyObject != null)
        {
            peterHappyObject.SetActive(!conversationEnded && !isAngry);
        }

        if (peterAngryObject != null)
        {
            peterAngryObject.SetActive(!conversationEnded && isAngry);
        }
    }

    private void HideAllButtons()
    {
        if (optionButtons == null) return;

        foreach (Button button in optionButtons)
        {
            button.style.display = DisplayStyle.None;
        }
    }

    private void DisableAllButtons()
    {
        if (optionButtons == null) return;

        foreach (Button button in optionButtons)
        {
            button.SetEnabled(false);
        }
    }

    private void ShowGameOverMenu(DialogueNode endingNode)
    {
        conversationEnded = true;
        isSequencePlaying = false;

        SetConversationUIVisible(false);
        DisableAllButtons();
        HideAllButtons();

        if (gameOverTitle != null)
        {
            gameOverTitle.text = GetEndingTitle(endingNode.id);
        }

        if (gameOverResult != null)
        {
            gameOverResult.text = endingNode.endingText;
        }

        if (gameOverThermometer != null && gameManager != null)
        {
            gameOverThermometer.text =
                "Eindstand thermometer: " +
                gameManager.GetRoundedThermometerValue() +
                "/" +
                Mathf.RoundToInt(gameManager.maxThermometer);
        }

        if (gameOverOverlay != null)
        {
            gameOverOverlay.style.display = DisplayStyle.Flex;
        }
    }

    private string GetEndingTitle(string endingId)
    {
        switch (endingId)
        {
            case "END_GOOD":
                return "Gesprek afgerond";
            case "END_NEUTRAL":
                return "Gemengde afloop";
            case "END_BAD":
                return "Slechte afloop";
            case "END_GAMEOVER":
                return "Game Over";
            default:
                return "Resultaat";
        }
    }

    private void SetConversationUIVisible(bool isVisible)
    {
        if (dialogueBubbleObject != null)
        {
            dialogueBubbleObject.SetActive(isVisible);
        }

        if (dialogueText != null)
        {
            dialogueText.gameObject.SetActive(isVisible);
        }

        if (thermometerRootObject != null)
        {
            thermometerRootObject.SetActive(isVisible);
        }

        if (thermometerText != null)
        {
            thermometerText.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        if (optionsContainer != null)
        {
            optionsContainer.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        if (peterHappyObject != null)
        {
            peterHappyObject.SetActive(isVisible && gameManager != null && gameManager.thermometerValue <= 50f);
        }

        if (peterAngryObject != null)
        {
            peterAngryObject.SetActive(isVisible && gameManager != null && gameManager.thermometerValue > 50f);
        }
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}