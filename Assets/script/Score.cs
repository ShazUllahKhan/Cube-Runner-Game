using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Score : MonoBehaviour
{public TMP_Text scoretext;
public TMP_Text finalscoretext;
int myscore=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        scoretext.text=myscore.ToString();
        finalscoretext.text="Score:"+myscore.ToString();
    }
    public void AddScore(int score)
    {
        myscore=myscore+score;
    }
}
