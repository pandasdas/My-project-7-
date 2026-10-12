using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu (fileName = "WheatDesingSO" , menuName = "ScriptableObjects/WhatDesingSO")]
public class WheatDesingSO : ScriptableObject
{
    [SerializeField] private float _increaseDecreaseMultipler;
    [SerializeField] private float _resetBoostDuraction;


    public float IncreaseDecreaseMultipler => _increaseDecreaseMultipler;
    public float ResetBoostDuraction => _resetBoostDuraction;




}
