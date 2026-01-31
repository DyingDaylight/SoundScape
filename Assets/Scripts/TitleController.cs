using System;
using UnityEditor;
using UnityEngine;

public class TitleController : MonoBehaviour
{
    private enum GameState
    {
        Title,
        Game,
        Win,
        Lose
    }
    public GameObject title;
    private Animator animator;
    private GameState gameState;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Camera.main != null) animator = Camera.main.GetComponent<Animator>();
        Time.timeScale = 0.0f;
        gameState = GameState.Title;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameState == GameState.Title && Input.anyKeyDown)
        {
            animator.SetTrigger("AnyKey");
            Time.timeScale = 1.0f;
            title.SetActive(false);
            gameState = GameState.Game;
            var actionTriggereds = FindObjectsByType<ActionTriggered>(FindObjectsSortMode.None);
            foreach (var actionTriggered in actionTriggereds)
            {
                actionTriggered.trigger.GetComponent<AudioSource>().Play();    
            }
        } else
        {
            if (Input.GetKeyDown("escape"))
            {
                #if UNITY_EDITOR
                    // Exit Play Mode in the editor
                    EditorApplication.isPlaying = false;
                #else
                    // Quit the application in a build
                    Application.Quit();
                #endif
            }
        }
    }

    public bool IsInGame()
    {
        return gameState == GameState.Game;
    }
}
