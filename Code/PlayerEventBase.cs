using System;
using UnityEngine;

public class PlayerEventBase : MonoBehaviour
{
    public PlayerEventStruct playerEvents;
    public PlayerAnimEventStruct PlayerAnimEvents;
}

public struct PlayerEventStruct
{
    // Movement
    public event Action<float> OnMovement;
    public void Movement(float input) => OnMovement?.Invoke(input);
    public event Action OnJump;
    public void Jump() => OnJump?.Invoke();
    public event Action OnDash;
    public void Dash() => OnDash?.Invoke();
    public event Action OnAttack;
    public void Attack() => OnAttack?.Invoke();
    public event Action OnThrow;
    public void Throw() => OnThrow?.Invoke();
    public event Action OnRewindStart;
    public void RewindStart() => OnRewindStart?.Invoke();
    public event Action OnRewindStop;
    public void RewindStop() => OnRewindStop?.Invoke();


}
public struct PlayerAnimEventStruct
{
    public event Action<string,bool> OnSetBool;
    public void SetBool(string animName,bool state) => OnSetBool?.Invoke(animName,state);
    public event Action<string,float> OnSetFloat;
    public void SetFloat(string animName, float value) => OnSetFloat?.Invoke(animName, value);
}