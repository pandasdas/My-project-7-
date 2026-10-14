using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpatulaBooster : MonoBehaviour, IBoostable
{ 

    [SerializeField] private Animator _spatulaAnimator;
    [SerializeField] private float _jumpForce;
    private bool _isActivated;
    public void boost(PlayerControler playerControler)
    {
        if(_isActivated ) { return; }
        PlayBoostAnimation();
        Rigidbody playerRigidbody = playerControler.GetPlayerRigidbody();

        playerRigidbody.velocity = new Vector3(playerRigidbody.velocity.x, playerRigidbody.velocity.z);
        playerRigidbody.AddForce(transform.forward * _jumpForce, ForceMode.Impulse);
        _isActivated = true;
        Invoke(nameof(ResetActivation), 0.2f);
    }





    private void PlayBoostAnimation()
    {
        _spatulaAnimator.SetTrigger(Consts.OtherAnimations.IS_SPATULA_JUMPING);




    }


    private void ResetActivation()
    {
        _isActivated = false;   
    }






}

