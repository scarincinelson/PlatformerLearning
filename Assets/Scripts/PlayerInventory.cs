using UnityEngine;

public class PlayerInventory : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Fruit"))
        {
            Fruits fruit = collision.gameObject.GetComponent<Fruits>();
            int fruitValue = fruit.GetFruitValue();

            GameManager.Instance.score += fruitValue;

            Destroy(collision.gameObject);
        }
    }
}
