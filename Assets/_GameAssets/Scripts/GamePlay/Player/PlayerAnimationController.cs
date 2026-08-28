using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator _PlayerAnimation;
     private StateController _StateController;
     private PlayerControler _PlayerController;

    private void Awake()
    {
        _PlayerController = GetComponent<PlayerControler>();
        _StateController = GetComponent<StateController>();





    }
    private void Start()
    {
        _PlayerController.OnPlayerJump += PlayerControler_OnPlayerJump;





    }

    private void Update()
    {
        SetAnimations();
    }
    private void PlayerControler_OnPlayerJump()
    {
        _PlayerAnimation.SetBool(Consts.PlayerAnimations.IS_JUMPING, true);
        Invoke(nameof(ResetJumpIng), 0.5f);
    }


    private void ResetJumpIng()
    {
        _PlayerAnimation.SetBool(Consts.PlayerAnimations.IS_JUMPING, false);
    }


    private void SetAnimations()
    {
        var currentState = _StateController.GetCurrentState();
        switch (currentState)
        {

            case PlayerState.Idle:
                _PlayerAnimation.SetBool(Consts.PlayerAnimations.IS_SLIDING, false);
                _PlayerAnimation.SetBool(Consts.PlayerAnimations.IS_MOVING, false);
                break;

            case PlayerState.Move:

                _PlayerAnimation.SetBool(Consts.PlayerAnimations.IS_SLIDING, false);
                _PlayerAnimation.SetBool(Consts.PlayerAnimations.IS_MOVING, true);


                break;

            case PlayerState.SlideIdle:

                _PlayerAnimation.SetBool(Consts.PlayerAnimations.IS_SLIDING, true);
                _PlayerAnimation.SetBool(Consts.PlayerAnimations.IS_SLIDING_ACTIVE, false);



                break;
            case PlayerState.Slide:

                _PlayerAnimation.SetBool(Consts.PlayerAnimations.IS_SLIDING, true);
                _PlayerAnimation.SetBool(Consts.PlayerAnimations.IS_SLIDING_ACTIVE, true);



                break;






        }













    }









}
