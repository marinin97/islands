using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGameManager : MonoBehaviour
{
    public GameObject EndGamePanel;
    public Button RestartGameButton;
    public Button ExitGameButton;

    private void OnEnable()
    {
        DestroyZone.OnDestroyed += ActivateEndGamePanel;
        RestartGameButton.onClick.AddListener(() => SceneManager.LoadScene("GameScene"));
        ExitGameButton.onClick.AddListener(() => Application.Quit());
    }

    private void OnDisable()
    {
        DestroyZone.OnDestroyed -= ActivateEndGamePanel;
    }

    private void ActivateEndGamePanel()
    {
        EndGamePanel.SetActive(true);
    }
}
