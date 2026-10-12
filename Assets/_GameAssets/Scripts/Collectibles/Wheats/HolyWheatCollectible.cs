using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RottenWheatCollectible : MonoBehaviour , ICollectible
{
    [SerializeField] private WheatDesingSO _WheatDesingSO;
    [SerializeField] private PlayerControler _playerController;
    //[SerializeField] private float _momentDecreaseSpeed;
    //[SerializeField] private float _resetBoostDuration;
    public void Collect()
    {
        ///_playerController.SetMomentSPeed(_momentDecreaseSpeed, _resetBoostDuration);
        //Destroy(gameObject);
        _playerController.SetMomentSPeed(_WheatDesingSO.IncreaseDecreaseMultipler, _WheatDesingSO.ResetBoostDuraction);
        Destroy(gameObject);




    }
}
