using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    public event Action OnPlayerJump;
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
    [SerializeField] private float _airMultipler;
    [SerializeField] private float _airDrag;

    [Header("Graund check Settings")]
    [SerializeField] private float _playerHeight;
    [SerializeField] private LayerMask _graundLayer;
    [SerializeField] private float _GraundDrag;

    [Header("Slidig Settings")]
    [SerializeField] private KeyCode _slideKey;
    [SerializeField] private float _slideMultiplier;
    [SerializeField] private float _slideDrag;
    private bool _isSliding;
    private StateController _stateController;
    private float _startingMomentSpeed, _startingJumpForce;
    private void Awake()
    {
        _stateController = GetComponent<StateController>();
        _PlayerRigidbody = GetComponent<Rigidbody>();
        _PlayerRigidbody.freezeRotation = true;

        _startingMomentSpeed = _momentSpeed;
        _startingJumpForce = _jumpForce;
    }
    private void FixedUpdate()
    {
        SetPlayerMoment();
    }
    private void Update()
    {
        SetStates();
        LimitPlayerSpeed();
        setInputs();
        SetPlayerDrag();
    }

    private void setInputs()
    {
        _horizontalInput = Input.GetAxisRaw("Horizontal");
        _verticalInput = Input.GetAxisRaw("Vertical");
        if (Input.GetKeyDown(_slideKey))
        {
            _isSliding = true;

        }
        else if (Input.GetKeyDown(_momentKey))
        {
            _isSliding = false;

        }
        else if (Input.GetKey(_jumpKey) && _canJump && IsGrounded())
        {
            _canJump = false;
            PlayerJumpMoment();
            Invoke(nameof(ResetJumpÝng), _JumpCoolDown);

        }
    }

    private void SetStates()
    {
        var isSlinding = IsSlinding();
        var momentDirection = MomentDirection();
        var IsGraunded = IsGrounded();
        var currentState = _stateController.GetCurrentState();


        var newState = currentState switch
        {
            _ when momentDirection == Vector3.zero && IsGraunded && !isSlinding => PlayerState.Idle,
            _ when momentDirection != Vector3.zero && IsGraunded && !isSlinding => PlayerState.Move,
            _ when momentDirection != Vector3.zero && IsGraunded && isSlinding => PlayerState.Slide,
            _ when momentDirection == Vector3.zero && IsGraunded && isSlinding => PlayerState.SlideIdle,
            _ when !_canJump && !IsGraunded => PlayerState.jump,
            _ => currentState

        };
        if (newState != currentState)
        {
            _stateController.ChangeState(newState);
        }

    }
    private Vector3 MomentDirection()
    {
        return _momentDirection.normalized;
    }
    private void SetPlayerMoment()
    {
        _momentDirection = _oriantationTransform.forward * _verticalInput
            + _oriantationTransform.right * _horizontalInput;

        float forceMultiplier = _stateController.GetCurrentState() switch
        {
            PlayerState.Move => 1f,

            PlayerState.Slide => _slideMultiplier,

            PlayerState.jump => _airMultipler,

            _ => 1f

        };
        _PlayerRigidbody.AddForce(_momentDirection.normalized * _momentSpeed * _slideMultiplier, ForceMode.Force);


    }
    private void PlayerJumpMoment()
    {

        OnPlayerJump?.Invoke();
        _PlayerRigidbody.velocity = new Vector3(_PlayerRigidbody.velocity.x, 0f, _PlayerRigidbody.velocity.z);
        _PlayerRigidbody.AddForce(transform.up * _jumpForce, ForceMode.Impulse);
    }
    private void ResetJumpÝng()
    {
        _canJump = true;
    }
    #region ÞirketElemanlarý

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, _playerHeight * 0.5f + 0.2f, _graundLayer);
    }
    private void SetPlayerDrag()
    {
        _PlayerRigidbody.drag = _stateController.GetCurrentState() switch
        {
            PlayerState.Move => _GraundDrag,
            PlayerState.Slide => _slideDrag,
            PlayerState.jump => _airDrag,
            _ => _PlayerRigidbody.drag







        };

    }
    private void LimitPlayerSpeed()
    {
        Vector3 flatVelocity = new Vector3(_PlayerRigidbody.velocity.x, 0f, _PlayerRigidbody.velocity.z);
        if (flatVelocity.magnitude > _momentSpeed)
        {
            Vector3 limitedVelocity = flatVelocity.normalized * _momentSpeed;
            _PlayerRigidbody.velocity = new Vector3(limitedVelocity.x, _PlayerRigidbody.velocity.y, limitedVelocity.z);
        }
    }

    private bool IsSlinding()
    {
        return _isSliding;
    }

    public void SetMomentSPeed(float speed, float duration)
    {
        _momentSpeed += speed;
        Invoke(nameof(ResetMomentSpeed), duration);
    }
    private void ResetMomentSpeed()
    {
        _momentSpeed = _startingMomentSpeed;
    }
    public void setJumpForce(float force, float duration)
    {
        _jumpForce += force;
        Invoke(nameof(ResetJumpForce),duration);
    }
    private void ResetJumpForce()
    {
        _jumpForce = _startingJumpForce;
    }
    #endregion


    public Rigidbody GetPlayerRigidbody()
    {
        return _PlayerRigidbody;
    }







}
