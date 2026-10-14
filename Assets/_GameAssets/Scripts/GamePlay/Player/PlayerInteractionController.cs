using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerInteractionController : MonoBehaviour
{

    private PlayerControler _playerController;

    private void Awake()
    {
        _playerController = GetComponent<PlayerControler>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<ICollectible>(out var collectible))
        {
            collectible.Collect();
        }
    }


       private void OnCollisionEnter(Collision other)
       {
            if (other.gameObject.TryGetComponent<IBoostable>(out var boostable))
            {
              boostable.boost(_playerController);
            }

       }




}







