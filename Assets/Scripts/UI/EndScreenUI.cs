using UnityEngine.InputSystem;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// The panel shown when a level ends. It states the result with TEXT and SOUND (never color alone)
/// and gives keyboard / gamepad focus to the first button.
/// NOTE: put this script on an object that is ALWAYS active (the EndScreen canvas), NOT on the panel itself,
/// because it hides the panel in Awake.
/// </summary>
public class EndScreenUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text messageText;
    [Tooltip("The button that gets focus first (Retry).")]
    [SerializeField] private GameObject firstSelectedButton;

    // NOTE: write your own texts here. Keep them short.
    [Header("Texts")]
    [SerializeField] private string victoryTitle = "VICTORIA";
    [SerializeField, TextArea] private string victoryMessage = "Purificaste la zona. El agua vuelve a estar limpia.";
    [SerializeField] private string defeatTitle = "FIN DEL JUEGO";
    [SerializeField, TextArea] private string defeatMessage = "La contaminación te alcanzó. Inténtalo de nuevo.";

    // NOTE: optional. Assign a short sound for each result when you have them.
    [Header("Sounds")]
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private AudioClip defeatSound;

    private void Awake()
    {
        panel.SetActive(false);
    }

    public void Show(GameManager.GameState result)
    {
        bool won = result == GameManager.GameState.Won;

        titleText.text = won ? victoryTitle : defeatTitle;
        messageText.text = won ? victoryMessage : defeatMessage;
        panel.SetActive(true);

        AudioClip clip = won ? victorySound : defeatSound;
        if (clip != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(clip);
        }

        // Keyboard and gamepad users can press Enter right away
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }
    }
}
