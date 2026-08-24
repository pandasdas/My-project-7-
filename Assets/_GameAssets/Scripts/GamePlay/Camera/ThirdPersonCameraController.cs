using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonController : MonoBehaviour
{
    [SerializeField] private Transform _playerTrasform;
    [SerializeField] private Transform _orientationTransform;
    [SerializeField] private Transform _playerVisualTransform;
    [SerializeField] private float _rotationSeed;

    private void Update()
    {
        Vector3 viewDirection
        = _playerTrasform.position - new Vector3(transform.position.x, transform.position.y, transform.position.z);
        _orientationTransform.forward = viewDirection.normalized;

        float _horizontalInput = Input.GetAxisRaw("Horizontal");
        float _verticalInput = Input.GetAxisRaw("Vertical");

        Vector3 inputDirection =  _orientationTransform.forward * _verticalInput + _orientationTransform.right * _horizontalInput;
         if(inputDirection != Vector3.zero)
        {
            _playerVisualTransform.forward
            =  Vector3.Slerp(_playerVisualTransform.forward, inputDirection.normalized, Time.deltaTime * _rotationSeed);

        }
        





    }






}
