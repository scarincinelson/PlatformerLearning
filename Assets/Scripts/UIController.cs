using System.Threading;
using TMPro;
using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _fruitsValueText;
    [SerializeField] private TextMeshProUGUI _livesValueText;
    [SerializeField] private GameObject _winText;

    private void Start()
    {
        GameManager.Instance.uiController = this;
    }

    private void Update()
    {
        UpdateUIValues();
    }

    private void UpdateUIValues()
    {
        _fruitsValueText.text = $"Fruits: {GameManager.Instance.score}";
        _livesValueText.text = $"Lives: {GameManager.Instance.playerLives}";
    }

    public void ShowWinText()
    {
        _winText.SetActive(true);
    }
}
