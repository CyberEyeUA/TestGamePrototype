using UnityEngine;
using System;

public class InputManager : MonoBehaviour
{
    public event Action OnBeginTouch;
    public event Action OnHold;
    public event Action OnHoldEnd;

    private bool isInputAvailable;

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
        isInputAvailable = newState == GameStateMachine.GameState.Wait;
    }

    private void LateUpdate()
    {
        if (!isInputAvailable) return;

        if (Input.touchCount > 0)
        {
            if (Input.GetTouch(0).phase == TouchPhase.Began) OnBeginTouch?.Invoke();
            else if (Input.GetTouch(0).phase == TouchPhase.Ended || Input.GetTouch(0).phase == TouchPhase.Canceled) OnHoldEnd?.Invoke();
            else OnHold?.Invoke();
        }
    }
}
