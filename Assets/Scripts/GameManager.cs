using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Points / Money")]
    [SerializeField]
    private int points = 0;
    [SerializeField]
    private int money = 0;

    public void AddMoney(int quantity)
    {
        money += quantity;
    }
}
