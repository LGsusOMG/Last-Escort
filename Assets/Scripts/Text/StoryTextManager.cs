using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StoryTextManager : MonoBehaviour
{
    [TextArea(3, 10)]
    public string[] storyLines; // textos de historia

    public TextMeshProUGUI storyText;
    public GameObject storyPanel;
    public Button nextButton;

    private int index = 0;

    void Start()
    {
        storyPanel.SetActive(true);
        ShowLine();

        nextButton.onClick.AddListener(NextLine);
    }

    void Update()
    {
        // Permitir avanzar con clic o con tecla espacio
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            NextLine();
        }
    }

    void ShowLine()
    {
        storyText.text = storyLines[index];
    }

    void NextLine()
    {
        index++;

        if (index >= storyLines.Length)
        {
            // Ya no hay más texto → ocultar panel
            storyPanel.SetActive(false);
            return;
        }

        ShowLine();
    }
}
