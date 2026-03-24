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
    private bool escalationMenuOpen = false;

    private VisualElement root;
    private Label thermometerText;
    private VisualElement optionsContainer;

    private Button optionButton1;
    private Button optionButton2;
    private Button optionButton3;
    private Button optionButton4;
    private Button[] optionButtons;

    private VisualElement escalationOverlay;
    private Label escalationTitle;
    private Label escalationSummary;
    private Label escalationThermometerValue;

    private VisualElement escalationChoicesContainer;
    private Button escalationChoiceButton1;
    private Button escalationChoiceButton2;
    private Button escalationChoiceButton3;

    private VisualElement escalationResultContainer;
    private Label escalationResultTitle;
    private Label escalationResultText;
    private Button escalationContinueButton;

    private VisualElement gameOverOverlay;
    private Label gameOverTitle;
    private Label gameOverResult;
    private Label gameOverThermometer;
    private Button backToMenuButton;

    private EscalationScenario[] escalationScenarios;
    private EscalationScenario currentEscalationScenario;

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

        escalationOverlay = root.Q<VisualElement>("escalation-overlay");
        escalationTitle = root.Q<Label>("escalation-title");
        escalationSummary = root.Q<Label>("escalation-summary");
        escalationThermometerValue = root.Q<Label>("escalation-thermometer-value");

        escalationChoicesContainer = root.Q<VisualElement>("escalation-choices-container");
        escalationChoiceButton1 = root.Q<Button>("escalation-choice-button-1");
        escalationChoiceButton2 = root.Q<Button>("escalation-choice-button-2");
        escalationChoiceButton3 = root.Q<Button>("escalation-choice-button-3");

        escalationResultContainer = root.Q<VisualElement>("escalation-result-container");
        escalationResultTitle = root.Q<Label>("escalation-result-title");
        escalationResultText = root.Q<Label>("escalation-result-text");
        escalationContinueButton = root.Q<Button>("escalation-continue-button");

        gameOverOverlay = root.Q<VisualElement>("game-over-overlay");
        gameOverTitle = root.Q<Label>("game-over-title");
        gameOverResult = root.Q<Label>("game-over-result");
        gameOverThermometer = root.Q<Label>("game-over-thermometer");
        backToMenuButton = root.Q<Button>("back-to-menu-button");

        BuildEscalationScenarios();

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

        escalationChoiceButton1.clicked += () => ResolveEscalationChoice(0);
        escalationChoiceButton2.clicked += () => ResolveEscalationChoice(1);
        escalationChoiceButton3.clicked += () => ResolveEscalationChoice(2);

        escalationContinueButton.clicked += ReturnToMainMenu;
        backToMenuButton.clicked += ReturnToMainMenu;

        gameOverOverlay.style.display = DisplayStyle.None;
        escalationOverlay.style.display = DisplayStyle.None;
        escalationChoicesContainer.style.display = DisplayStyle.Flex;
        escalationResultContainer.style.display = DisplayStyle.None;

        SetConversationUIVisible(true);
        UpdateThermometerText();
        UpdatePeterMood();
        LoadNode("Q0");
    }

    private void BuildEscalationScenarios()
    {
        escalationScenarios = new EscalationScenario[]
        {
            new EscalationScenario
            {
                title = "Escalatie: bezemdreiging",
                summaryText = "Peter pakt een bezem uit de hoek van de kamer en dreigt je te slaan als je doorgaat.",
                talkToManagerOutcome = new EscalationChoiceOutcome
                {
                    title = "Twijfelachtige keuze",
                    resultText = "Je bespreekt het later met je manager. Daardoor wordt het incident wel gemeld, maar in deze situatie kwam die hulp pas na de directe dreiging. Dat helpt deels, maar laat ook spanning achter over hoe gevaarlijk het moment eigenlijk was."
                },
                talkToColleagueHelpOutcome = new EscalationChoiceOutcome
                {
                    title = "Gemengde afloop",
                    resultText = "Je praat met een collega. Die neemt je serieus en helpt je het voorval te verwerken. Het lucht op, maar het verandert niets aan het feit dat Peter op dat moment direct dreigend gedrag liet zien."
                },
                talkToColleagueTraumaOutcome = new EscalationChoiceOutcome
                {
                    title = "Slechte afloop",
                    resultText = "Je praat met een collega, maar het gesprek helpt je nauwelijks. De dreiging blijft in je hoofd hangen en je houdt spanning en stress over aan het incident."
                },
                managerAndPoliceOutcome = new EscalationChoiceOutcome
                {
                    title = "Beste keuze",
                    resultText = "Je haalt je manager erbij om te helpen de-escaleren en belt de politie. Daardoor wordt de situatie serieus en veilig aangepakt. Bij een directe dreiging met een voorwerp is dit een sterke keuze."
                }
            },
            new EscalationScenario
            {
                title = "Escalatie: mesdreiging",
                summaryText = "Peter pakt een mes uit de keukenla en wil precies dat je doet wat hij zegt.",
                talkToManagerOutcome = new EscalationChoiceOutcome
                {
                    title = "Onvoldoende keuze",
                    resultText = "Je bespreekt het achteraf met je manager. Dat zorgt wel voor nazorg, maar bij een mesdreiging was directe inschakeling van extra hulp nodig. Daardoor voelt deze reactie te laat en te beperkt."
                },
                talkToColleagueHelpOutcome = new EscalationChoiceOutcome
                {
                    title = "Nog steeds onvoldoende",
                    resultText = "Je praat met een collega en voelt je iets gesteund, maar bij een gebeurtenis met een mes is alleen napraten niet genoeg. De ernst van de situatie vraagt om zwaarder optreden."
                },
                talkToColleagueTraumaOutcome = new EscalationChoiceOutcome
                {
                    title = "Slechte afloop",
                    resultText = "Je praat met een collega, maar de gebeurtenis blijft zwaar op je drukken. De angst en spanning blijven aanwezig en het incident voelt niet goed afgehandeld."
                },
                managerAndPoliceOutcome = new EscalationChoiceOutcome
                {
                    title = "Beste keuze",
                    resultText = "Je haalt je manager erbij om te helpen te de-escaleren en belt de politie. Bij dreiging met een mes is dit de duidelijk beste reactie. Er wordt meteen opgeschaald en de veiligheid krijgt prioriteit."
                }
            },
            new EscalationScenario
            {
                title = "Escalatie: servies kapotslaan",
                summaryText = "Peter pakt servies uit de keuken en begint dit kapot te slaan uit boosheid.",
                talkToManagerOutcome = new EscalationChoiceOutcome
                {
                    title = "Goede keuze",
                    resultText = "Je praat met je manager over wat er is gebeurd. Dat helpt om het incident serieus te bespreken en passende vervolgstappen te nemen. Bij deze vorm van agressie past deze keuze vaak goed."
                },
                talkToColleagueHelpOutcome = new EscalationChoiceOutcome
                {
                    title = "Gemengde afloop",
                    resultText = "Je praat met een collega. Die helpt je het incident te plaatsen en dat geeft steun. Toch blijft er onzekerheid hangen, omdat het gedrag van Peter nog steeds impact had."
                },
                talkToColleagueTraumaOutcome = new EscalationChoiceOutcome
                {
                    title = "Slechte afloop",
                    resultText = "Je praat met een collega, maar het helpt onvoldoende. Het incident blijft doorwerken en je merkt dat het je toch meer heeft geraakt dan je dacht."
                },
                managerAndPoliceOutcome = new EscalationChoiceOutcome
                {
                    title = "Zware maar verdedigbare keuze",
                    resultText = "Je haalt je manager erbij om te helpen te de-escaleren en belt de politie. Dat zorgt voor snelle opschaling. In deze situatie kan dat werken, maar het is minder vanzelfsprekend de beste eerste keuze dan bij een mesdreiging."
                }
            }
        };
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
        if (escalationMenuOpen) return;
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

        if (gameManager.ShouldTriggerEscalationEvent())
        {
            gameManager.MarkEscalationEventTriggered();
            OpenEscalationMenu();
            return;
        }

        LoadNode(chosenOption.nextId);
    }

    private void OpenEscalationMenu()
    {
        if (escalationScenarios == null || escalationScenarios.Length == 0)
        {
            Debug.LogError("QuizManager: no escalation scenarios configured.");
            return;
        }

        escalationMenuOpen = true;
        conversationEnded = true;
        isSequencePlaying = false;

        currentEscalationScenario = escalationScenarios[Random.Range(0, escalationScenarios.Length)];

        SetConversationUIVisible(false);
        HideAllButtons();
        DisableAllButtons();

        escalationTitle.text = currentEscalationScenario.title;
        escalationSummary.text = "Samenvatting: " + currentEscalationScenario.summaryText;
        escalationThermometerValue.text = "Boosheid bij deze gebeurtenis: " + gameManager.GetRoundedThermometerValue() + "/100";

        escalationChoiceButton1.text = "Je praat met je manager hier over";
        escalationChoiceButton2.text = "Je praat met een collega er over";
        escalationChoiceButton3.text = "Je haalt je manager erbij om te helpen te de-escaleren en belt de politie";

        escalationChoiceButton1.SetEnabled(true);
        escalationChoiceButton2.SetEnabled(true);
        escalationChoiceButton3.SetEnabled(true);

        escalationChoicesContainer.style.display = DisplayStyle.Flex;
        escalationResultContainer.style.display = DisplayStyle.None;

        escalationOverlay.style.display = DisplayStyle.Flex;
        UpdatePeterMood();
    }

    private void ResolveEscalationChoice(int choiceIndex)
    {
        if (currentEscalationScenario == null)
        {
            return;
        }

        EscalationChoiceOutcome selectedOutcome = null;

        switch (choiceIndex)
        {
            case 0:
                selectedOutcome = currentEscalationScenario.talkToManagerOutcome;
                break;
            case 1:
                bool colleagueHelps = Random.value < 0.5f;
                selectedOutcome = colleagueHelps
                    ? currentEscalationScenario.talkToColleagueHelpOutcome
                    : currentEscalationScenario.talkToColleagueTraumaOutcome;
                break;
            case 2:
                selectedOutcome = currentEscalationScenario.managerAndPoliceOutcome;
                break;
        }

        if (selectedOutcome == null)
        {
            return;
        }

        escalationChoicesContainer.style.display = DisplayStyle.None;

        escalationResultTitle.text = selectedOutcome.title;
        escalationResultText.text = selectedOutcome.resultText;
        escalationResultContainer.style.display = DisplayStyle.Flex;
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
            peterHappyObject.SetActive(!conversationEnded && !escalationMenuOpen && !isAngry);
        }

        if (peterAngryObject != null)
        {
            peterAngryObject.SetActive(!conversationEnded && !escalationMenuOpen && isAngry);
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

        gameOverTitle.text = GetEndingTitle(endingNode.id);
        gameOverResult.text = endingNode.endingText;
        gameOverThermometer.text = "Eindstand thermometer: " +
                                   gameManager.GetRoundedThermometerValue() +
                                   "/" +
                                   Mathf.RoundToInt(gameManager.maxThermometer);

        gameOverOverlay.style.display = DisplayStyle.Flex;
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
            peterHappyObject.SetActive(isVisible && !escalationMenuOpen && gameManager != null && gameManager.thermometerValue <= 50f);
        }

        if (peterAngryObject != null)
        {
            peterAngryObject.SetActive(isVisible && !escalationMenuOpen && gameManager != null && gameManager.thermometerValue > 50f);
        }
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}