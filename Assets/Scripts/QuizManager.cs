using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class QuizManager : MonoBehaviour
{
    [Header("References")]
    public Scenario1Database database;
    public GameManager gameManager;
    public UIDocument uiDocument;

    [Header("Scene Dialogue Text")]
    public TextMeshProUGUI dialogueText;

    [Header("Peter Scene Objects")]
    public GameObject peterHappyObject;
    public GameObject peterAngryObject;

    [Header("Timing")]
    public float lineDelay = 1.2f;

    private DialogueNode currentNode;
    private bool isSequencePlaying = false;
    private bool conversationEnded = false;

    private Label thermometerText;

    private Button optionButton1;
    private Button optionButton2;
    private Button optionButton3;
    private Button optionButton4;

    private Button[] optionButtons;

    void Start()
    {
        Debug.Log("QuizManager Start() started.");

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

        VisualElement root = uiDocument.rootVisualElement;

        if (root == null)
        {
            Debug.LogError("QuizManager: rootVisualElement is null.");
            return;
        }

        thermometerText = root.Q<Label>("thermometer-text");

        optionButton1 = root.Q<Button>("option-button-1");
        optionButton2 = root.Q<Button>("option-button-2");
        optionButton3 = root.Q<Button>("option-button-3");
        optionButton4 = root.Q<Button>("option-button-4");

        if (thermometerText == null) Debug.LogError("thermometer-text was not found.");
        if (optionButton1 == null) Debug.LogError("option-button-1 was not found.");
        if (optionButton2 == null) Debug.LogError("option-button-2 was not found.");
        if (optionButton3 == null) Debug.LogError("option-button-3 was not found.");
        if (optionButton4 == null) Debug.LogError("option-button-4 was not found.");

        if (thermometerText == null ||
            optionButton1 == null || optionButton2 == null ||
            optionButton3 == null || optionButton4 == null)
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

        UpdateThermometerText();
        UpdatePeterMood();
        LoadNode("Q0");
    }

    public void LoadNode(string nodeId)
    {
        Debug.Log("LoadNode: " + nodeId);

        if (!database.nodeLookup.ContainsKey(nodeId))
        {
            Debug.LogError("Node not found: " + nodeId);
            return;
        }

        currentNode = database.nodeLookup[nodeId];

        StopAllCoroutines();
        StartCoroutine(ShowNodeSequence());
    }

    IEnumerator ShowNodeSequence()
    {
        isSequencePlaying = true;
        HideAllButtons();
        dialogueText.text = "";

        if (currentNode.isEnding)
        {
            conversationEnded = true;
            dialogueText.text = currentNode.endingText;
            UpdateThermometerText();
            UpdatePeterMood();
            DisableAllButtons();
            yield break;
        }

        dialogueText.text = currentNode.line1;
        yield return new WaitForSeconds(lineDelay);

        dialogueText.text += "\n" + currentNode.line2;
        yield return new WaitForSeconds(lineDelay);

        ShowButtonsForCurrentNode();
        isSequencePlaying = false;
    }

    void ShowButtonsForCurrentNode()
    {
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
        Debug.Log("ChooseOption called: " + index);

        if (conversationEnded) return;
        if (isSequencePlaying) return;
        if (currentNode == null) return;
        if (index < 0 || index >= currentNode.options.Length) return;

        DialogueOption chosenOption = currentNode.options[index];

        gameManager.ChooseAnswer(chosenOption.thermometerChange);
        gameManager.UpdateThermometerImmediate();

        if (gameManager.thermometerValue > 50f)
        {
            gameManager.patientMood = GameManager.Mood.Angry;
        }
        else
        {
            gameManager.patientMood = GameManager.Mood.Happy;
        }

        UpdateThermometerText();
        UpdatePeterMood();

        if (gameManager.thermometerValue >= gameManager.maxThermometer)
        {
            LoadNode("END_GAMEOVER");
            return;
        }

        LoadNode(chosenOption.nextId);
    }

    void UpdateThermometerText()
    {
        if (thermometerText != null && gameManager != null)
        {
            thermometerText.text = "Thermometer: " + Mathf.RoundToInt(gameManager.thermometerValue);
        }
    }

    void UpdatePeterMood()
    {
        bool isAngry = gameManager != null && gameManager.thermometerValue > 50f;

        if (peterHappyObject != null)
        {
            peterHappyObject.SetActive(!isAngry);
        }

        if (peterAngryObject != null)
        {
            peterAngryObject.SetActive(isAngry);
        }
    }

    void HideAllButtons()
    {
        if (optionButtons == null) return;

        foreach (Button button in optionButtons)
        {
            button.style.display = DisplayStyle.None;
        }
    }

    void DisableAllButtons()
    {
        if (optionButtons == null) return;

        foreach (Button button in optionButtons)
        {
            button.SetEnabled(false);
        }
    }
}