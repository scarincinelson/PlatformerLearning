using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int _health;

    private void Start()
    {
        GameManager.Instance.playerLives = _health;
    }

    private void TakeDamage()
    {
        _health--;

        GameManager.Instance.playerLives = _health;
        if (_health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("El personaje murio");
        GameManager.Instance.RestartLevel();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Spike"))
        {
            TakeDamage();
        }
    }
}
