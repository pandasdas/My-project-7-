using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldWheatCollectible : MonoBehaviour , ICollectible
{
    [SerializeField] private WheatDesingSO _WheatDesingSO;
    [SerializeField] private PlayerControler _playerController;
    //[SerializeField] private float _momentIncreaseSpeed;
    //[SerializeField] private float _resetBoostDuration;
    public void Collect()
    {
        //_playerController.SetMomentSPeed(_momentIncreaseSpeed, _resetBoostDuration);
        //Destroy(gameObject);
        _playerController.SetMomentSPeed(_WheatDesingSO.IncreaseDecreaseMultipler, _WheatDesingSO.ResetBoostDuraction);
        Destroy(gameObject);

    }





}
