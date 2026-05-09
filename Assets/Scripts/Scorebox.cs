using UnityEngine;
using TMPro;

public class Scorebox : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    int score = 0;
    [SerializeField] TMP_Text scoreText;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void IncreaseScore(int amount)
    {
        score = score + amount;
        scoreText.text = score.ToString();
    }
}
