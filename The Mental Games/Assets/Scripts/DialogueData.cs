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