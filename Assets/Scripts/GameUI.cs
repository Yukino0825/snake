using UnityEngine;
using TMPro;
public class GameUI : MonoBehaviour
{
    public TMP_Text scoreText;

    int score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       // float a = 1.123f;
       // string b = "";
       //scoreText.text = score.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   public void RestScore()
    {
        score = 0;
        scoreText.text = score.ToString();
    }

  public  void AddScore()
    {
        //score = score + 1;
        score++;
        scoreText.text = score.ToString();
    }
}
