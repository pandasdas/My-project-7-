using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateController : MonoBehaviour
{
    private PlayerState _currentPlayerState = PlayerState.Idle;
    public void ChangeState(PlayerState NewPlayerState)
    {

        if (NewPlayerState == _currentPlayerState) { return; }

        _currentPlayerState = NewPlayerState;
    }    

        public PlayerState GetCurrentState()
        {
             return _currentPlayerState;


            


        }








}





















