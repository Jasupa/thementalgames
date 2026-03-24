using System;
using UnityEngine;

[Serializable]
public class DialogueOption
{
    public string buttonText;
    public string nextId;
    public float thermometerChange;
}

[Serializable]
public class DialogueNode
{
    public string id;

    [TextArea(2, 4)]
    public string line1;

    [TextArea(2, 4)]
    public string line2;

    public DialogueOption[] options;

    public bool isEnding;

    [TextArea(2, 5)]
    public string endingText;
}

[Serializable]
public class EscalationChoiceOutcome
{
    public string title;

    [TextArea(2, 6)]
    public string resultText;
}

[Serializable]
public class EscalationScenario
{
    public string title;

    [TextArea(2, 5)]
    public string summaryText;

    public EscalationChoiceOutcome talkToManagerOutcome = new EscalationChoiceOutcome();
    public EscalationChoiceOutcome talkToColleagueHelpOutcome = new EscalationChoiceOutcome();
    public EscalationChoiceOutcome talkToColleagueTraumaOutcome = new EscalationChoiceOutcome();
    public EscalationChoiceOutcome managerAndPoliceOutcome = new EscalationChoiceOutcome();
}