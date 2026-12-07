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
    [SerializeField] private GameObject victoryImage;// shown when the player wins
    [SerializeField] private GameObject defeatImage;// shown when the player loses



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

        victoryImage.SetActive(won);
        defeatImage.SetActive(!won);
        panel.SetActive(true);

        AudioClip clip = won ? victorySound : defeatSound;
        if (clip != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(clip);
        }

        
    }
}
