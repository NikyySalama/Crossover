using System.Collections;
using UnityEngine;

public enum TrafficLightState
{
    Red,
    Yellow,
    Green
}

public class TrafficLightController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private TrafficLightState initialState = TrafficLightState.Red;
    [SerializeField] private float yellowDuration = 1f;

    [Header("Lights")]
    [SerializeField] private GameObject redLight;
    [SerializeField] private GameObject yellowLight;
    [SerializeField] private GameObject greenLight;

    public TrafficLightState State { get; private set; }

    public bool CanCarsMove => State == TrafficLightState.Green;

    private bool isChanging;

    private void Awake()
    {
        SetState(initialState);
    }

    public void ToggleState()
    {
        if (isChanging)
            return;

        StartCoroutine(ChangeStateRoutine());
    }

    private IEnumerator ChangeStateRoutine()
    {
        isChanging = true;

        if (State == TrafficLightState.Red)
        {
            SetState(TrafficLightState.Yellow);

            yield return new WaitForSeconds(yellowDuration);

            SetState(TrafficLightState.Green);
        }
        else if (State == TrafficLightState.Green)
        {
            SetState(TrafficLightState.Yellow);

            yield return new WaitForSeconds(yellowDuration);

            SetState(TrafficLightState.Red);
        }

        isChanging = false;
    }

    private void SetState(TrafficLightState newState)
    {
        State = newState;

        redLight.SetActive(State == TrafficLightState.Red);
        yellowLight.SetActive(State == TrafficLightState.Yellow);
        greenLight.SetActive(State == TrafficLightState.Green);
    }
}