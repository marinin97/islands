using DG.Tweening;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text ScoreText;
    public TMP_Text HighScoreText;   

    private int _points;
    private int _record;

    private void Start()
    {
        _record = PlayerPrefs.GetInt("Record", 0);
        ScoreText.text = "current: " + _points.ToString();
        HighScoreText.text = $"Highest: {_record = PlayerPrefs.GetInt("Record", 0)}";
    }   

    private void ShowScore(int point)
    {
        ScoreText.transform.DOScale(0.8f, 1f).OnComplete(() => ScoreText.transform.localScale = Vector3.one);
        _points += point;

        if (_points > _record)
        {
            _record = _points;
            SaveScore();
        }
        ScoreText.text = "current: " + _points.ToString();
        HighScoreText.text = $"Highest: {_record = PlayerPrefs.GetInt("Record", 0)}";
    }

    private void OnEnable()
    {
        PointTrigger.OnPlayerAddedPoint += ShowScore;
    }

    private void OnDisable()
    {
        PointTrigger.OnPlayerAddedPoint -= ShowScore;
    }   

    private void SaveScore()
    {
        PlayerPrefs.SetInt("Record", _record);
        PlayerPrefs.Save();
    }    
}
