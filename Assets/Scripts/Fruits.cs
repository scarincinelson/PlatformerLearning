using UnityEngine;

public class Fruits : MonoBehaviour
{
    [SerializeField] private int _fruitValue;

    public int GetFruitValue()
    { 
        return _fruitValue;
    }
}
