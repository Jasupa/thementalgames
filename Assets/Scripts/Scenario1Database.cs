using System.Collections.Generic;
using UnityEngine;

public class Scenario1Database : MonoBehaviour
{
    public List<DialogueNode> nodes = new List<DialogueNode>();
    public Dictionary<string, DialogueNode> nodeLookup = new Dictionary<string, DialogueNode>();

    private void Awake()
    {
        BuildScenario();

        foreach (DialogueNode node in nodes)
        {
            if (!nodeLookup.ContainsKey(node.id))
            {
                nodeLookup.Add(node.id, node);
            }
            else
            {
                Debug.LogWarning("Duplicate node id found: " + node.id);
            }
        }
    }

    private void BuildScenario()
    {
        nodes.Add(new DialogueNode
        {
            id = "Q0",
            line1 = "Hoe kan het dat ik hier nu pas hoor dat mijn moeder al een week achteruitgaat?!",
            line2 = "Jullie hebben mij gewoon helemaal niets verteld!",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "U overdrijft wel een beetje, zo erg zal het vast niet zijn.", nextId = "Q1B", thermometerChange = 20f },
                new DialogueOption { buttonText = "Ik weet daar zelf ook niet veel van, dat moet iemand anders straks maar uitleggen.", nextId = "Q1B", thermometerChange = 12f },
                new DialogueOption { buttonText = "Ik snap dat dit hard aankomt. Ik wil u zo goed mogelijk helpen.", nextId = "Q1A", thermometerChange = -10f },
                new DialogueOption { buttonText = "Het spijt me dat u dit zo moet ontdekken. Ik snap dat u boos en geschrokken bent.", nextId = "Q1A", thermometerChange = -15f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q1A",
            line1 = "Mijn moeder is niet zomaar iemand voor mij.",
            line2 = "Waarom moest ik dit pas nu zelf ontdekken?",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "U had daar eerder over geïnformeerd moeten worden, dat snap ik.", nextId = "Q2A", thermometerChange = -12f },
                new DialogueOption { buttonText = "Ik begrijp dat u zich buitengesloten voelt.", nextId = "Q2A", thermometerChange = -9f },
                new DialogueOption { buttonText = "Het is hier erg druk geweest.", nextId = "Q2B", thermometerChange = 8f },
                new DialogueOption { buttonText = "Persoonlijk kan ik daar niet zoveel aan doen.", nextId = "Q2B", thermometerChange = 16f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q1B",
            line1 = "Dus mijn vader is hier achteruitgegaan en niemand vond het nodig om mij te bellen?!",
            line2 = "Moet ik alles soms zelf uitzoeken?",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik begrijp dat het voelt alsof u niet serieus bent genomen.", nextId = "Q2A", thermometerChange = -10f },
                new DialogueOption { buttonText = "Ik snap dat u hier boos over bent.", nextId = "Q2B", thermometerChange = -4f },
                new DialogueOption { buttonText = "Zo simpel ligt het niet.", nextId = "Q2C", thermometerChange = 10f },
                new DialogueOption { buttonText = "U trekt wel heel snel conclusies.", nextId = "Q2C", thermometerChange = 18f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q1C",
            line1 = "Wat gebeurt hier eigenlijk allemaal achter mijn rug om?!",
            line2 = "Moet ik pas iets horen als het al misgaat?",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik begrijp dat u zich in de steek gelaten voelt.", nextId = "Q2B", thermometerChange = -8f },
                new DialogueOption { buttonText = "Ik hoor dat u erg geschrokken bent en antwoorden wilt.", nextId = "Q2C", thermometerChange = -3f },
                new DialogueOption { buttonText = "Wij doen hier echt gewoon ons werk.", nextId = "Q2D", thermometerChange = 12f },
                new DialogueOption { buttonText = "Als u zo blijft praten, wordt het lastig om u te helpen.", nextId = "Q2D", thermometerChange = 18f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q1D",
            line1 = "Wat een waardeloze organisatie is dit!",
            line2 = "Jullie houden familie overal buiten en doen alsof dat normaal is!",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik zie dat u erg boos bent en ik wil dit gesprek graag rustig houden zodat ik u kan helpen.", nextId = "Q2C", thermometerChange = -5f },
                new DialogueOption { buttonText = "Ik snap dat u zich genegeerd voelt.", nextId = "Q2D", thermometerChange = -2f },
                new DialogueOption { buttonText = "Dat is niet eerlijk om te zeggen.", nextId = "Q2D", thermometerChange = 14f },
                new DialogueOption { buttonText = "Dan kunt u daar een klacht over indienen als u wilt.", nextId = "END_GAMEOVER", thermometerChange = 30f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q2A",
            line1 = "Leg me dan nu maar uit wat er met mijn moeder aan de hand is.",
            line2 = "Ik wil geen vage antwoorden meer.",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ja, ik zal rustig uitleggen wat we hebben gemerkt en wat er gedaan is.", nextId = "Q3A", thermometerChange = -12f },
                new DialogueOption { buttonText = "Ik kan vertellen wat ik weet en er iemand bij halen voor extra uitleg.", nextId = "Q3A", thermometerChange = -8f },
                new DialogueOption { buttonText = "Dat is lastig om zo precies samen te vatten.", nextId = "Q3B", thermometerChange = 8f },
                new DialogueOption { buttonText = "Dat staat allemaal in het dossier.", nextId = "Q3B", thermometerChange = 16f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q2B",
            line1 = "Waarom heeft niemand mij gebeld toen dit begon?",
            line2 = "Het is toch niet normaal dat ik dit pas hoor als ik hier binnenloop!",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Dat is een terechte vraag. Ik wil zorgen dat u nu duidelijkheid krijgt.", nextId = "Q3A", thermometerChange = -10f },
                new DialogueOption { buttonText = "Ik snap dat het voelt alsof u erbuiten bent gehouden.", nextId = "Q3B", thermometerChange = -4f },
                new DialogueOption { buttonText = "Misschien was niet meteen duidelijk hoe ernstig het was.", nextId = "Q3C", thermometerChange = 6f },
                new DialogueOption { buttonText = "Dat valt niet onder mijn verantwoordelijkheid.", nextId = "Q3C", thermometerChange = 15f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q2C",
            line1 = "Dus als ik vandaag niet was langsgekomen, had ik nog steeds niets geweten?!",
            line2 = "Hoe moet ik jullie dan nog vertrouwen?",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik begrijp dat dit heel pijnlijk en frustrerend voor u is.", nextId = "Q3B", thermometerChange = -8f },
                new DialogueOption { buttonText = "Ik snap dat dit uw vertrouwen schaadt.", nextId = "Q3C", thermometerChange = -3f },
                new DialogueOption { buttonText = "We kunnen ook niet iedereen meteen overal over bellen.", nextId = "Q3D", thermometerChange = 10f },
                new DialogueOption { buttonText = "U doet nu alsof niemand hier zijn werk doet.", nextId = "Q3D", thermometerChange = 18f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q2D",
            line1 = "Jullie hebben gewoon gefaald!",
            line2 = "Moet ik soms zelf controleren of mijn familielid hier nog wel veilig is?",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik hoor hoe ernstig dit voor u voelt. Ik wil me richten op wat we nu kunnen verduidelijken.", nextId = "Q3C", thermometerChange = -4f },
                new DialogueOption { buttonText = "Ik snap dat u geen vertrouwen meer voelt.", nextId = "Q3D", thermometerChange = 0f },
                new DialogueOption { buttonText = "U maakt het groter dan het is.", nextId = "Q3D", thermometerChange = 16f },
                new DialogueOption { buttonText = "Als dit uw houding blijft, komen we nergens.", nextId = "END_GAMEOVER", thermometerChange = 25f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q3A",
            line1 = "Prima, maar wat gaat er vanaf nu dan anders?",
            line2 = "Ik wil niet nog een keer achteraf horen wat er met mijn moeder is gebeurd.",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "We kunnen nu meteen duidelijke afspraken maken over contactmomenten en updates.", nextId = "END_GOOD", thermometerChange = -12f },
                new DialogueOption { buttonText = "Ik kan zorgen dat wordt vastgelegd hoe en wanneer u geïnformeerd wilt worden.", nextId = "END_GOOD", thermometerChange = -10f },
                new DialogueOption { buttonText = "Daar moeten we later nog naar kijken.", nextId = "END_NEUTRAL", thermometerChange = 6f },
                new DialogueOption { buttonText = "Dat hangt van de situatie af.", nextId = "END_NEUTRAL", thermometerChange = 8f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q3B",
            line1 = "Hoe weet ik dat dit niet gewoon weer gebeurt?",
            line2 = "Want mijn vertrouwen in jullie heeft echt een flinke klap gekregen.",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Dat snap ik. Laten we daar nu concrete afspraken over maken.", nextId = "END_GOOD", thermometerChange = -10f },
                new DialogueOption { buttonText = "Ik kan direct doorgeven dat hier duidelijke contactafspraken over moeten komen.", nextId = "END_NEUTRAL", thermometerChange = -4f },
                new DialogueOption { buttonText = "Dat kunnen we nooit helemaal garanderen.", nextId = "END_BAD", thermometerChange = 10f },
                new DialogueOption { buttonText = "Daar zult u ons gewoon op moeten vertrouwen.", nextId = "END_BAD", thermometerChange = 16f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q3C",
            line1 = "Eerlijk gezegd voel ik me er niet eens meer prettig bij om mijn familielid hier te laten.",
            line2 = "Dit had nooit zo mogen lopen!",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik hoor dat uw vertrouwen zwaar beschadigd is en ik wil nog één keer uitleggen wat we nu voor uw familielid doen.", nextId = "END_NEUTRAL", thermometerChange = -5f },
                new DialogueOption { buttonText = "Ik begrijp dat u zich zo voelt.", nextId = "END_BAD", thermometerChange = 0f },
                new DialogueOption { buttonText = "Dat is wel erg overdreven.", nextId = "END_GAMEOVER", thermometerChange = 20f },
                new DialogueOption { buttonText = "Dan moet u misschien maar ergens anders zorg zoeken.", nextId = "END_GAMEOVER", thermometerChange = 30f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q3D",
            line1 = "Dit is echt onacceptabel!",
            line2 = "Ik ga hier werk van maken en iedereen zal horen hoe slecht dit geregeld is!",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik zie dat u op het punt staat helemaal af te haken en ik wil nog één stap zetten om dit gesprek zo goed mogelijk af te ronden.", nextId = "END_BAD", thermometerChange = -2f },
                new DialogueOption { buttonText = "Ik begrijp dat u zich totaal niet gehoord voelt.", nextId = "END_BAD", thermometerChange = 2f },
                new DialogueOption { buttonText = "Mensen bedreigen helpt ook niet.", nextId = "END_GAMEOVER", thermometerChange = 18f },
                new DialogueOption { buttonText = "Doe vooral wat u nodig vindt.", nextId = "END_GAMEOVER", thermometerChange = 28f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "END_GOOD",
            isEnding = true,
            endingText = "De naaste voelt zich gehoord en serieus genomen. Er zijn duidelijke afspraken gemaakt en een deel van het vertrouwen is hersteld."
        });

        nodes.Add(new DialogueNode
        {
            id = "END_NEUTRAL",
            isEnding = true,
            endingText = "De naaste blijft gespannen, maar het gesprek blijft net onder controle. Er is enige duidelijkheid, al blijft het vertrouwen kwetsbaar."
        });

        nodes.Add(new DialogueNode
        {
            id = "END_BAD",
            isEnding = true,
            endingText = "De naaste blijft boos en wantrouwend. Het gesprek eindigt zonder echte rust en met grote kans op verdere escalatie of een klacht."
        });

        nodes.Add(new DialogueNode
        {
            id = "END_GAMEOVER",
            isEnding = true,
            endingText = "De situatie escaleert volledig. De naaste is te boos geworden om het gesprek nog normaal voort te zetten."
        });
    }
}