using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ReadDialogue : MonoBehaviour
{
    // -- PUBLIC VARIABLES -- //
    // Game objects
    public Rigidbody2D player;
    public Canvas textbox;
    public string fileName;
    public TextMeshProUGUI text;
    public TextMeshProUGUI name;
    
    // Action ref
    public InputActionReference interact;
    public InputActionReference next;

    public string npcName;



    // -- PRIVATE VARIABLES -- //
    private bool active = false;

    // Personal ref
    private Rigidbody2D owner;
    private SpriteRenderer ownerModel;

    private int index       = 0;
    private string[] lines  = { "FILE NOT LOADED" };
    private float textSpeed = 0.01F;


    // On startup, load private variables
    void Start() {
        lines = loadFile();
        owner = GetComponent<Rigidbody2D>();
        ownerModel = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (close())
        {
            ownerModel.color = Color.yellow;
            if (active) {
                textbox.gameObject.SetActive(true);
            }
            else if (InputSystem.actions.FindAction("Interact").ReadValue<float>() != 0) {

                active = true;
                startDialogue();

            }
        }
        else
        {
            ownerModel.color = Color.white;
            textbox.gameObject.SetActive(false);
        }
    }

    string[] loadFile() { return File.ReadAllLines("Assets/Dialogues/" + fileName); }

    bool close() { return Mathf.Abs(Vector2.Distance(owner.position, player.position)) <= 2; }

    void startDialogue()
    {
        name.text = npcName;
        index = 0;
        text.text = string.Empty;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        int startIndex = index;
        foreach (char c in lines[index].ToCharArray())
        {
            if (startIndex != index) { break; }
            text.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    private void OnEnable()
    {
        next.action.started += nextLine;
    }

    private void OnDisable()
    {
        next.action.started -= nextLine;
    }

    void nextLine(InputAction.CallbackContext obj)
    {
        if (active)
        {
            if (index < lines.Length - 1)
            {
                index++;
                text.text = string.Empty;
                StartCoroutine(TypeLine());
            }
            else
            {
                textbox.gameObject.SetActive(false);
                active = false;
            }
        }
    }
}
