using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Game : MonoBehaviour
{
    IGameInput input;
    public PlayerController Player;
    public CameraFollowTopDown Cam;
    public VirtualJoystick JoystickUI; // assign the on-screen joystick, leave empty on desktop-only builds

    public Transform Goal;
    public float GoalRadius = 1.5f;

    public GameObject ButtonRetry;
    public GameObject TextWon;
    public GameObject TextLost;
    public GameObject TextPaused;
    public Text TextHealth;
    public Text TextScore;

    public float RestartDelay = 1.5f; // gives the player a moment to see the "Lost" text

    bool isPaused;
    bool gameOver;

    void Awake()
    {
        input = new GameInputComposite(JoystickUI);
        AssignPlayer();
        AssignCamera();
    }

    void AssignPlayer()
    {
        if(Player == null)
            Player = FindObjectOfType<PlayerController>();
        if(Player == null)
            ErrorMissingComponent("player");
    }

    void AssignCamera()
    {
        if(Cam == null)
            Cam = FindObjectOfType<CameraFollowTopDown>();
        if(Cam == null)
            ErrorMissingComponent("camera");

        Cam.Target = Player.transform;
    }

    void ErrorMissingComponent(string label)
    {
        throw new Exception($"Couldn't find a {label} object on this level. Are you sure it exists in the scene {SceneManager.GetActiveScene().name}");
    }

    void Update()
    {
        if(input.IsPausePressed())
            TogglePause();

        if(isPaused || gameOver)
            return;

        TextHealth.text = $"Health: {(int)Player.Health}";
        TextScore.text = $"Score: {Player.Score}";

        Player.Move(input.GetMovementVector());

        if(Vector3.Distance(Player.transform.position, Goal.position) < GoalRadius)
            Win();
        else if(Player.Health <= 0f)
            Lose();
    }

    void TogglePause()
    {
        SetPause(!isPaused);
    }

    void SetPause(bool pause)
    {
        PauseGame(pause);
        TextPaused.SetActive(pause);
    }

    void PauseGame(bool pause)
    {
        Time.timeScale = pause ? 0.0f : 1.0f;
        isPaused = pause;
    }

    void Win()
    {
        GameOver();
        TextWon.SetActive(true);
        ButtonRetry.SetActive(true);
    }

    void Lose()
    {
        GameOver();
        TextLost.SetActive(true);
        // Level restarts automatically once the player runs out of health.
        Invoke(nameof(RestartLevel), RestartDelay);
    }

    void GameOver()
    {
        gameOver = true;
        PauseGame(true);
    }

    public void RestartLevel()
    {
        PauseGame(false);
        var level = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(level);
    }
}
