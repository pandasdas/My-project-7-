using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteractionController : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Consts.WhatTypes.GOLD_WHEAT))      
        {

            other.gameObject?.GetComponent<GoldWheatCollectible>().Collect();

        }

        if (other.CompareTag(Consts.WhatTypes.HOLY_WHEAT))
        {

            other.gameObject?.GetComponent<HolyWheatCollectible>().Collect();

        }
        if (other.CompareTag(Consts.WhatTypes.ROTTEN_WHEAT))
        {

            other.gameObject?.GetComponent<RottenWheatCollectible>().Collect();

        }





    }






}
