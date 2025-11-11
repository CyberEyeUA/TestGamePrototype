using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject startField;
    [SerializeField] private GameObject looseField;
    [SerializeField] private GameObject winField;
    [SerializeField] private GameObject indicator;

    private void OnEnable()
    {
        GameManager.Instance.GameStateMachine.OnStateChanged += ChangeStage;
    }

    private void OnDisable()
    {
        GameManager.Instance.GameStateMachine.OnStateChanged -= ChangeStage;
    }

    private void ChangeStage(GameStateMachine.GameState newState)
    {
        Debug.Log("State Changed to " + newState.ToString());

        switch (newState)
        {
            case GameStateMachine.GameState.Menu:
                ShowMenu();
                break;

            case GameStateMachine.GameState.Wait:
                ShowTapIndicator();
                break;

            case GameStateMachine.GameState.Shoot:
                HideTapIndicator();
                break;

            case GameStateMachine.GameState.GameLoose:
                ShowLoose();
                break;

            case GameStateMachine.GameState.GameWin:
                ShowWin();
                break;
        }
    }


    private void ShowMenu()
    {
        HideAll();
        startField.SetActive(true);
    }

    public void StartGame()
    {
        HideAll();
        GameManager.Instance.GameStateMachine.SetState(GameStateMachine.GameState.Wait);
    }

    private void ShowLoose()
    {
        HideAll();
        looseField.SetActive(true);
    }

    private void ShowWin()
    {
        HideAll();
        winField.SetActive(true);
    }

  

    private void ShowTapIndicator()
    {
        indicator.SetActive(true);
    }

    private void HideTapIndicator()
    {
        indicator.SetActive(false);
    }

    private void HideAll()
    {
        startField.SetActive(false);
        looseField.SetActive(false);
        winField.SetActive(false);
        indicator.SetActive(false);
    }
}
