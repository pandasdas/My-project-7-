using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    //REFERANCES
    // (KARAKTER HAREKETLERÝ PARÇALARI
    [Header("PlayerMove")]
    [SerializeField] private float _momentSpeed;
    private Vector3 _momentDirection;
    private float _horizontalInput, _verticalInput;
    [SerializeField] private Transform _oriantationTransform;
    [SerializeField] private KeyCode _momentKey;
    private Rigidbody _PlayerRigidbody;

    [Header("jump")]    
    [SerializeField] private KeyCode _jumpKey;
    [SerializeField] private float _jumpForce;
    [SerializeField] private bool _canJump;
    [SerializeField] private float _JumpCoolDown;

    [Header("Graund check Settings")]
    [SerializeField] private float _playerHeight;
    [SerializeField] private LayerMask _graundLayer;
    [SerializeField] private float _GraundDrag;

    [Header("Slidig Settings")]
    [SerializeField] private KeyCode _slideKey;
    [SerializeField] private float _slideMultiplier;
    [SerializeField] private float _slideDrag;
    private bool _isSliding;
    //UNÝTTFONKSÝYONLARSS
    private void Awake()
    {
        _PlayerRigidbody = GetComponent<Rigidbody>();
        _PlayerRigidbody.freezeRotation = true;
    }
    private void FixedUpdate()
    {
        SetPlayerMoment();
    }
    private void Update()
    {
        LimitPlayerSpeed(); 
        setInputs();
        SetPlayerDrag();    
    }
    //CODER FONKSÝYONLARSS  
    private void setInputs()
    {
        _horizontalInput = Input.GetAxisRaw("Horizontal");
        _verticalInput = Input.GetAxisRaw("Vertical");
        if (Input.GetKeyDown(_slideKey))
        {
            _isSliding = true;
            Debug.Log("Player Sliding");
        }
        else if (Input.GetKeyDown(_momentKey))
        {
            _isSliding = false;
            Debug.Log("player Moving");
        }
        else
        {

        }
        if (Input.GetKey(_jumpKey) && _canJump && IsGrounded())
        {
            _canJump = false;
            PlayerJumpMoment();
            Invoke(nameof(ResetJumpÝng), _JumpCoolDown);

        }
    }
    

    
    private void SetPlayerMoment()
    {
        _momentDirection = _oriantationTransform.forward * _verticalInput
            + _oriantationTransform.right * _horizontalInput;

         if (_isSliding)
         {
            _PlayerRigidbody.AddForce(_momentDirection.normalized * _momentSpeed * _slideMultiplier , ForceMode.Force);
        }
        else
        {
            _PlayerRigidbody.AddForce(_momentDirection.normalized * _momentSpeed, ForceMode.Force);
        }
    }
    private void PlayerJumpMoment()
    {
        _PlayerRigidbody.velocity = new Vector3(_PlayerRigidbody.velocity.x, 0f, _PlayerRigidbody.velocity.z);
        _PlayerRigidbody.AddForce(transform.up * _jumpForce, ForceMode.Impulse);
    }
    private void ResetJumpÝng()
    {
        _canJump = true;
    }
    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, _playerHeight * 0.5f + 0.2f, _graundLayer);
    }
    private void SetPlayerDrag()
    {
        if (_isSliding)
        {
            _PlayerRigidbody.drag = _slideDrag;

        }
        else
        {
            _PlayerRigidbody.drag = _GraundDrag;
        }
    }
    private void LimitPlayerSpeed()
    {
        Vector3 flatVelocity = new Vector3(_PlayerRigidbody.velocity.x, 0f, _PlayerRigidbody.velocity.z);
        if(flatVelocity.magnitude > _momentSpeed)
        {
            Vector3 limitedVelocity = flatVelocity.normalized * _momentSpeed;
            _PlayerRigidbody.velocity = new Vector3(limitedVelocity.x , _PlayerRigidbody.velocity.y , limitedVelocity.z);
        }
    }
}
