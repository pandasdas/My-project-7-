using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HolyWheatCollectible : MonoBehaviour , ICollectible
{
    [SerializeField] private PlayerControler _playerController;
    [SerializeField] private float _forceIncrease;
    [SerializeField] private float _resetBoostDuration;
    public void Collect()
    {
        _playerController.setJumpForce(_forceIncrease, _resetBoostDuration);
        Destroy(gameObject);
    }
}
