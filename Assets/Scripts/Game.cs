using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Game : MonoBehaviour
{
    IGameInput input;
    public PlayerController Player;
    public CameraFollowTopDown Cam;
    public VirtualJoystick JoystickUI;

    public GameObject ButtonRetry;
    public GameObject TextWon;
    public GameObject TextLost;
    public GameObject TextPaused;
    public Text TextHealth;
    public Text TextScore;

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
        if (Player == null)
            Player = FindObjectOfType<PlayerController>();
        if (Player == null)
            ErrorMissingComponent("player");
    }

    void AssignCamera()
    {
        if (Cam == null)
            Cam = FindObjectOfType<CameraFollowTopDown>();
        if (Cam == null)
            ErrorMissingComponent("camera");

        Cam.Target = Player.transform;
    }

    void ErrorMissingComponent(string label)
    {
        throw new Exception($"Couldn't find a {label} object on this level. Are you sure it exists in the scene {SceneManager.GetActiveScene().name}");
    }

    void Update()
    {
        if (input.IsPausePressed())
            TogglePause();

        if (isPaused || gameOver)
            return;

        TextHealth.text = $"Health: {(int)Player.Health}";
        TextScore.text = $"Score: {Player.Score}";

        Player.Move(input.GetMovementVector());

        if (Player.Health <= 0f)
            Lose();
    }

    public void NotifyGoalReached()
    {
        if (!gameOver)
            Win();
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
        ButtonRetry.SetActive(true);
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
