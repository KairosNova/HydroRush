using UnityEngine.InputSystem;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Decides how a level ends.
/// Victory: every enemy is dead. Defeat: Aqua dies. Only the first one that happens counts.
/// NOTE: one GameManager object in the gameplay scene, with End Screen assigned.
/// </summary>
public class GameManager : MonoBehaviour
{
    public enum GameState { Playing, Won, Lost }

    public static GameManager Instance { get; private set; }

    /// <summary>Raised once when the level ends (sounds, statistics or other UI can listen to it).</summary>
    public static event Action<GameState> onLevelEnded;

    [SerializeField] private EndScreenUI endScreen;

    // NOTE: delays so the last death animation can be seen before the screen appears. Tune them to taste.
    [Header("Timing (seconds)")]
    [SerializeField] private float victoryDelay = 1.2f;
    [SerializeField] private float defeatDelay = 1.5f;

    public GameState State { get; private set; } = GameState.Playing;

    private bool isEnding;
    private bool allEnemiesSpawned;// victory is only possible after the last enemy has appeared


    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;   // a previous run may have left the game paused
    }

    private void OnEnable()
    {
        EnemyHealth.onEnemyDied += CheckVictory;
        PlayerHealth.onPlayerDied += OnPlayerDied;
    }

    private void OnDisable()
    {
        EnemyHealth.onEnemyDied -= CheckVictory;
        PlayerHealth.onPlayerDied -= OnPlayerDied;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    private void Update()
{
    // only works once the level has ended (the end screen is visible)
    if (State == GameState.Playing || Keyboard.current == null)
    {
        return;
    }

    if (Keyboard.current.rKey.wasPressedThisFrame)
    {
        Restart();   // R = retry
    }
    else if (Keyboard.current.escapeKey.wasPressedThisFrame)
    {
        QuitGame();  // Esc = quit
    }
}

public void QuitGame()
{
    Time.timeScale = 1f;

#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;   // Application.Quit does nothing in the editor
#else
    Application.Quit();
#endif
}
    public void MarkAllEnemiesSpawned()
    {
        allEnemiesSpawned = true;
        CheckVictory();   // in case every enemy was already dead
    }

    /// <summary>Called every time an enemy dies: if none is left alive, the player wins.</summary>
    public void CheckVictory()
    {
        if (isEnding || !allEnemiesSpawned)
        {
            return;
        }

        if (EnemyHealth.AliveCount == 0)
        {
            StartCoroutine(EndLevel(GameState.Won, victoryDelay));
        }
    }

    /// <summary>Called when Aqua dies.</summary>
    public void OnPlayerDied()
    {
        if (!isEnding)
        {
            StartCoroutine(EndLevel(GameState.Lost, defeatDelay));
        }
    }

    /// <summary>Button: play the same level again.</summary>
    public void Restart()
    {
        Debug.Log("Restart pressed");
        Time.timeScale = 1f;   // never load a scene while paused
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>Button: back to the main menu (MenuScene is build index 0).</summary>
    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    private IEnumerator EndLevel(GameState result, float delay)
    {
        isEnding = true;
        yield return new WaitForSeconds(delay);

        State = result;
        Time.timeScale = 0f;   // freeze the game; the end screen still works because its buttons animate in unscaled time
        onLevelEnded?.Invoke(result);

        if (endScreen != null)
        {
            endScreen.Show(result);
        }
    }
}
