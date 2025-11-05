using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    public GameObject CharacterName;
    public GameObject TextBox;
    private TextMeshProUGUI CharacterNameContent;
    private TextMeshProUGUI TextBoxContent;
    [SerializeField] public float textDisplaySpeed = 0.1f;
    [SerializeField] public Dialogue[] dialogueList;
    private Coroutine staggeredPrintCoroutine;
    private bool isPrinting;

    private void Awake()
    {
        isPrinting = false;
        CharacterNameContent = CharacterName.GetComponent<TextMeshProUGUI>();
        TextBoxContent = TextBox.GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        StartCoroutine(StartDialogueSequence());
    }

    IEnumerator StartDialogueSequence()
    {
        foreach(Dialogue dialogue in dialogueList)
        {
            CharacterNameContent.text = dialogue.name;
            TextBoxContent.text = string.Empty;
            staggeredPrintCoroutine = StartCoroutine(StaggerPrint(dialogue.text));
            yield return new WaitForEndOfFrame();
            while (isPrinting)
            {
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    StopCoroutine(staggeredPrintCoroutine);
                    TextBoxContent.text = dialogue.text;
                    isPrinting = false;
                }
                yield return null;
            }
            yield return new WaitForEndOfFrame();
            while (!Mouse.current.leftButton.wasPressedThisFrame)
            {
                yield return null;
            }
            yield return new WaitForEndOfFrame();
        }
    }

    IEnumerator StaggerPrint(string dialogueText)
    {
        isPrinting = true;
        TextBoxContent.text = string.Empty;
        foreach (char letter in dialogueText)
        {
            TextBoxContent.text += letter;
            yield return new WaitForSeconds(textDisplaySpeed);
        }
        isPrinting = false;
    }
}

[System.Serializable]
public class Dialogue
{
    public string name;
    [TextArea(3, 10)]
    public string text;
}