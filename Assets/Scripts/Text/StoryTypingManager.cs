using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class StoryTypingManager : MonoBehaviour
{
    [TextArea(3, 10)]
    public string[] storyLines;

    public TextMeshProUGUI storyText;
    public GameObject storyPanel;
    public Button nextButton;

    public float typingSpeed = 0.03f;

    private int index = 0;
    private bool isTyping = false;
    private bool lineFullyShown = false;

    void Start()
    {
        storyPanel.SetActive(true);

        nextButton.onClick.AddListener(NextLine);

        StartCoroutine(TypeLine());
    }

    void Update()
    {
        // Detectar SPACE o CLICK usando la API legacy de Input
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            NextLine();
        }
    }
    IEnumerator TypeLine()
    {
        isTyping = true;
        lineFullyShown = false;
        storyText.text = "";

        string line = storyLines[index];

        foreach (char c in line)
        {
            storyText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        lineFullyShown = true;
    }

    void NextLine()
    {
        // Si está escribiendo y el jugador presiona → completar instantáneo
        if (isTyping)
        {
            StopAllCoroutines();
            storyText.text = storyLines[index];
            isTyping = false;
            lineFullyShown = true;
            return;
        }

        // Avanzar cuando ya se terminó de escribir
        if (lineFullyShown)
        {
            index++;

            // Último texto → cerrar panel
            if (index >= storyLines.Length)
            {
                storyPanel.SetActive(false);
                return;
            }

            StartCoroutine(TypeLine());
        }
    }
}
