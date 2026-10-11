using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldWheatCollectible : MonoBehaviour
{
    [SerializeField] private PlayerControler _playerController;
    [SerializeField] private float _momentIncreaseSpeed;
    [SerializeField] private float _resetBoostDuration;
    public void Collect()
    {
        _playerController.SetMomentSPeed(_momentIncreaseSpeed, _resetBoostDuration);
        Destroy(gameObject);
    }





}
