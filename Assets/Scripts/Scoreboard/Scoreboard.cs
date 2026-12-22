using UnityEngine;
using TMPro;

public class Scoreboard : MonoBehaviour
{
    int score = 0;
    [SerializeField] TMP_Text ScoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ScoreText = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SetScore(int newScore){
        string scoreString = newScore.ToString();
        ScoreText.text = "Score: " + scoreString;
        score = newScore;
    }

    public int GetScore(){
        return score;
    }   

    public void IncreaseScore(int increaseAmount){
        SetScore(score + increaseAmount);
    }

    public void DecreaseScore(int decreaseAmount){
        SetScore(score - decreaseAmount);
    }

    
}
