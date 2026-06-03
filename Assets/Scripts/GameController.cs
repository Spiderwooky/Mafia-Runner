using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField]
    private GameObject player;
    [SerializeField]
    private GameObject gameOverPanel;
    public bool perdu = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (player.transform.position.z < -10)
        {
            perdu = true;
            gameOverPanel.SetActive(true);
            Debug.Log("Game Over");
        }
    }
}
