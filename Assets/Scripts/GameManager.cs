using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int _pointsToWin;
    public UIController uiController;

    public static GameManager Instance;
    public int score;
    public int playerLives;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log($"Soy GM instancia {this.GetInstanceID()} pero Ya existe una instancia de GM con el InstanceID = {Instance.GetInstanceID()}");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void CheckWinCondition()
    {
        if (score >= _pointsToWin)
        {
            Debug.Log("YOU WIN");
            StartCoroutine(WaitAndLoadScene());
        }
        else
        {
            Debug.Log($"Necesitas {_pointsToWin} para ganar.");
        }
    }

    public void RestartLevel()
    {
        score = 0;
        SceneManager.LoadScene("Nivel1");
    }

    private void RestartStats()
    {
        score = 0;
    }

    private IEnumerator WaitAndLoadScene()
    {
        uiController.ShowWinText();
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(GetNextLevelName());
        RestartStats();
    }

    private string GetNextLevelName()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;

        switch (currentSceneName)
        {
            case "Nivel1":
                return "Nivel2";
            case "Nivel2":
                return "Nivel1";
            default:
                return currentSceneName;
        }
    }
}