using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public static event Action<bool> OnGamePaused;

    public GameObject PausePanel;
    public Button ContinueButton;
    public Button PauseButton;
    public Button RestartButton;
    public Button ExitButton;

    private RectTransform _pausePanelRectTransform;

    private void Awake()
    {
        _pausePanelRectTransform = PausePanel.GetComponent<RectTransform>();
        ContinueButton.onClick.AddListener(ResumeGame);
        PauseButton.onClick.AddListener(PauseGame);
        RestartButton.onClick.AddListener(() => SceneManager.LoadScene("GameScene"));
        ExitButton.onClick.AddListener(() => Application.Quit());
    }
    
    private void PauseGame()
    {
        OnGamePaused?.Invoke(true);
        SlideDown();
        PauseButton.interactable = false;
    }

    private void ResumeGame()
    {
        OnGamePaused?.Invoke(false);
        SlideDownAndUp();
        PauseButton.interactable = true;
    }

    private void SlideDown()
    {
        PausePanel.SetActive(true);
        Vector2 centerPosition = Vector2.zero;
        _pausePanelRectTransform.DOAnchorPos(centerPosition, 1f);
    }

    private void SlideDownAndUp()
    {
        Vector2 bottomPosition = new Vector2(_pausePanelRectTransform.anchoredPosition.x, -1300f);
        _pausePanelRectTransform.DOAnchorPos(bottomPosition, 1f).OnComplete(() =>
        {
            PausePanel.SetActive(false);
            _pausePanelRectTransform.anchoredPosition = new Vector2(_pausePanelRectTransform.anchoredPosition.x, 1300f);
        });
    }
}
