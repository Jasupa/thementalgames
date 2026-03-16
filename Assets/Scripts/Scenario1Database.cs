using System.Collections.Generic;
using UnityEngine;

public class Scenario1Database : MonoBehaviour
{
    public List<DialogueNode> nodes = new List<DialogueNode>();
    public Dictionary<string, DialogueNode> nodeLookup = new Dictionary<string, DialogueNode>();

    void Awake()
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
                Debug.LogWarning("Dubbele node-id gevonden: " + node.id);
            }
        }
    }

    void BuildScenario()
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
                new DialogueOption { buttonText = "U had dit eerder moeten horen, dat begrijp ik.", nextId = "Q2A", thermometerChange = -12f },
                new DialogueOption { buttonText = "Ik snap dat u zich buitengesloten voelt.", nextId = "Q2A", thermometerChange = -9f },
                new DialogueOption { buttonText = "Er is hier veel drukte geweest.", nextId = "Q2B", thermometerChange = 8f },
                new DialogueOption { buttonText = "Daar kan ik persoonlijk weinig aan doen.", nextId = "Q2B", thermometerChange = 16f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q1B",
            line1 = "Dus mijn vader gaat hier achteruit en niemand vindt het nodig om mij te bellen?!",
            line2 = "Moet ik echt alles zelf maar uitzoeken?",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik begrijp dat dit voelt alsof u niet serieus bent genomen.", nextId = "Q2A", thermometerChange = -10f },
                new DialogueOption { buttonText = "Ik snap dat u hier boos over bent.", nextId = "Q2B", thermometerChange = -4f },
                new DialogueOption { buttonText = "Zo simpel ligt het niet.", nextId = "Q2C", thermometerChange = 10f },
                new DialogueOption { buttonText = "U trekt nu wel heel snel conclusies.", nextId = "Q2C", thermometerChange = 18f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q1C",
            line1 = "Wat gebeurt hier eigenlijk achter mijn rug om?!",
            line2 = "Moet ik soms pas iets horen als het al mis is gegaan?!",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik snap dat u zich in de steek gelaten voelt.", nextId = "Q2B", thermometerChange = -8f },
                new DialogueOption { buttonText = "Ik hoor dat u erg geschrokken bent en antwoorden wilt.", nextId = "Q2C", thermometerChange = -3f },
                new DialogueOption { buttonText = "We doen hier echt wel ons werk.", nextId = "Q2D", thermometerChange = 12f },
                new DialogueOption { buttonText = "Als u zo blijft praten, wordt het lastig om u te helpen.", nextId = "Q2D", thermometerChange = 18f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q1D",
            line1 = "Wat een waardeloze organisatie is dit!",
            line2 = "Jullie laten familie gewoon buiten alles en denken dat dat normaal is!",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik zie dat u heel boos bent en ik wil proberen dit gesprek rustig te houden zodat ik u kan helpen.", nextId = "Q2C", thermometerChange = -5f },
                new DialogueOption { buttonText = "Ik snap dat u zich genegeerd voelt.", nextId = "Q2D", thermometerChange = -2f },
                new DialogueOption { buttonText = "Dat is niet eerlijk om zo te zeggen.", nextId = "Q2D", thermometerChange = 14f },
                new DialogueOption { buttonText = "Dan dient u maar een klacht in als u dat wilt.", nextId = "END_GAMEOVER", thermometerChange = 30f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q2A",
            line1 = "Vertel me dan nu gewoon wat er met mijn moeder aan de hand is.",
            line2 = "Ik wil geen vage antwoorden meer.",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ja, ik leg rustig uit wat we hebben opgemerkt en wat er is gedaan.", nextId = "Q3A", thermometerChange = -12f },
                new DialogueOption { buttonText = "Ik kan vertellen wat ik weet en iemand erbij halen voor extra uitleg.", nextId = "Q3A", thermometerChange = -8f },
                new DialogueOption { buttonText = "Dat is moeilijk precies samen te vatten.", nextId = "Q3B", thermometerChange = 8f },
                new DialogueOption { buttonText = "Dat staat allemaal in het dossier.", nextId = "Q3B", thermometerChange = 16f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q2B",
            line1 = "Waarom heeft niemand mij gebeld toen dit begon?",
            line2 = "Het is toch niet normaal dat ik dit pas hoor als ik hier binnenloop?!",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Dat is een terechte vraag. Ik wil zorgen dat u nu duidelijkheid krijgt.", nextId = "Q3A", thermometerChange = -10f },
                new DialogueOption { buttonText = "Ik snap dat het voelt alsof u buitengesloten bent.", nextId = "Q3B", thermometerChange = -4f },
                new DialogueOption { buttonText = "Misschien was nog niet meteen duidelijk hoe ernstig het was.", nextId = "Q3C", thermometerChange = 6f },
                new DialogueOption { buttonText = "Daar ga ik niet over.", nextId = "Q3C", thermometerChange = 15f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q2C",
            line1 = "Dus als ik vandaag niet was gekomen, wist ik nog steeds van niets?!",
            line2 = "Wat moet ik hier dan nog van vertrouwen?",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik begrijp dat dit voor u heel pijnlijk en frustrerend is.", nextId = "Q3B", thermometerChange = -8f },
                new DialogueOption { buttonText = "Ik snap dat dit uw vertrouwen schaadt.", nextId = "Q3C", thermometerChange = -3f },
                new DialogueOption { buttonText = "We kunnen niet iedereen steeds overal direct over bellen.", nextId = "Q3D", thermometerChange = 10f },
                new DialogueOption { buttonText = "U doet nu alsof niemand hier zijn werk doet.", nextId = "Q3D", thermometerChange = 18f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q2D",
            line1 = "Jullie hebben gewoon gefaald!",
            line2 = "Moet ik soms zelf gaan controleren of mijn eigen familielid hier wel veilig is?!",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik hoor hoe ernstig dit voor u voelt. Ik wil nu focussen op wat we direct kunnen verduidelijken.", nextId = "Q3C", thermometerChange = -4f },
                new DialogueOption { buttonText = "Ik snap dat u geen vertrouwen meer voelt.", nextId = "Q3D", thermometerChange = 0f },
                new DialogueOption { buttonText = "U maakt het groter dan het is.", nextId = "Q3D", thermometerChange = 16f },
                new DialogueOption { buttonText = "Als u zich zo opstelt, komen we nergens.", nextId = "END_GAMEOVER", thermometerChange = 25f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q3A",
            line1 = "Goed, en wat gaat er vanaf nu dan anders?",
            line2 = "Ik wil niet nog een keer pas achteraf horen wat er met mijn moeder gebeurt.",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "We kunnen nu meteen afspraken maken over contactmomenten en updates.", nextId = "END_GOOD", thermometerChange = -12f },
                new DialogueOption { buttonText = "Ik kan laten vastleggen hoe en wanneer u geïnformeerd wilt worden.", nextId = "END_GOOD", thermometerChange = -10f },
                new DialogueOption { buttonText = "Dat moeten we later nog bekijken.", nextId = "END_NEUTRAL", thermometerChange = 6f },
                new DialogueOption { buttonText = "Dat hangt af van de situatie.", nextId = "END_NEUTRAL", thermometerChange = 8f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q3B",
            line1 = "Hoe weet ik dat dit niet gewoon weer gebeurt?",
            line2 = "Want mijn vertrouwen in jullie heeft echt een flinke klap gekregen.",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Dat is begrijpelijk. Laten we daar nu concrete afspraken over maken.", nextId = "END_GOOD", thermometerChange = -10f },
                new DialogueOption { buttonText = "Ik kan meteen doorgeven dat er duidelijke contactafspraken moeten komen.", nextId = "END_NEUTRAL", thermometerChange = -4f },
                new DialogueOption { buttonText = "Dat kunnen we nooit helemaal garanderen.", nextId = "END_BAD", thermometerChange = 10f },
                new DialogueOption { buttonText = "U zult ons daar dan maar op moeten vertrouwen.", nextId = "END_BAD", thermometerChange = 16f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q3C",
            line1 = "Eerlijk gezegd durf ik mijn familielid hier nu niet eens meer met een goed gevoel achter te laten.",
            line2 = "Dit had nooit zo mogen lopen!",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik hoor dat uw vertrouwen zwaar beschadigd is, en ik wil nog een keer duidelijk maken wat we nu voor uw familielid doen.", nextId = "END_NEUTRAL", thermometerChange = -5f },
                new DialogueOption { buttonText = "Ik snap dat u dat nu zo voelt.", nextId = "END_BAD", thermometerChange = 0f },
                new DialogueOption { buttonText = "Dat is wel erg overdreven.", nextId = "END_GAMEOVER", thermometerChange = 20f },
                new DialogueOption { buttonText = "Dan moet u misschien ergens anders zorg zoeken.", nextId = "END_GAMEOVER", thermometerChange = 30f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "Q3D",
            line1 = "Dit is echt schandalig!",
            line2 = "Ik ga hier werk van maken en iedereen mag weten hoe slecht dit geregeld is!",
            options = new DialogueOption[]
            {
                new DialogueOption { buttonText = "Ik zie dat u op het punt staat om volledig af te haken, en ik wil nog een stap zetten om dit gesprek zo goed mogelijk af te ronden.", nextId = "END_BAD", thermometerChange = -2f },
                new DialogueOption { buttonText = "Ik snap dat u zich totaal niet gehoord voelt.", nextId = "END_BAD", thermometerChange = 2f },
                new DialogueOption { buttonText = "Daar helpt dreigen ook niet bij.", nextId = "END_GAMEOVER", thermometerChange = 18f },
                new DialogueOption { buttonText = "Doet u vooral wat u niet laten kunt.", nextId = "END_GAMEOVER", thermometerChange = 28f }
            }
        });

        nodes.Add(new DialogueNode
        {
            id = "END_GOOD",
            isEnding = true,
            endingText = "De naaste voelt zich gehoord en serieus genomen. Er zijn duidelijke afspraken gemaakt en het vertrouwen is deels hersteld."
        });

        nodes.Add(new DialogueNode
        {
            id = "END_NEUTRAL",
            isEnding = true,
            endingText = "De naaste is nog gespannen, maar het gesprek blijft net onder controle. Er is enige duidelijkheid, maar het vertrouwen is nog broos."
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