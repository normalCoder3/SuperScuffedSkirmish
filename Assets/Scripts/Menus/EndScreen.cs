using TMPro;
using UnityEngine;

public class EndScreen : MonoBehaviour
{
    [SerializeField] private GameObject titleMessage;
    [SerializeField] private string[] messages;
    [SerializeField] private GameObject enemiesDefeatedText;
    [SerializeField] private GameObject scoreText;

    void Start()
    {
        titleMessage.GetComponent<TMP_Text>().text = messages[Random.Range(0, messages.Length)];
        enemiesDefeatedText.GetComponent<TMP_Text>().text = "Enemies defeated: " + GameData.enemiesDefeated;
        scoreText.GetComponent<TMP_Text>().text = "Score: " + GameData.score;
    }
}
