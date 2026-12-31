using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private EntityPresenter _entityPresenter;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private GamePresenter _gamePresenter;
    [SerializeField] private ActionController _actionController;
    [SerializeField] private float _dashAnimationSpeed = 1.5f;

    private const string _locomotationState = "Locomotation";
    private const string _slideTrigger = "SlideStart";
    private const string _slideBool = "IsSlide";

    private bool _previousFacing;

    void Awake()
    {
        if (_entityPresenter == null ||
        _animator == null ||
        _spriteRenderer == null ||
        _gamePresenter == null ||
        _actionController == null)
        {
            Debug.LogError("SerializeFieldが未割り当て", this);
            enabled = false;
            return;
        }
    }
    void Reset()
    {
        TryGetComponent<Animator>(out _animator);
        TryGetComponent<SpriteRenderer>(out _spriteRenderer);
        _actionController = GetComponentInParent<ActionController>();
        _entityPresenter = GetComponentInParent<EntityPresenter>();
    }
    void OnEnable()
    {
        _entityPresenter.OnLocomotionStateChanged += HandleLocomotionStateChanged;
        _gamePresenter.OnGameStateChanged += HandleGameStateChange;
        _actionController.OnChangeActionState += HandleActionStateChange;
        ChangeLocomotionAnimation(_entityPresenter.CurrentLocomotionState);

    }
    void OnDisable()
    {
        if (_entityPresenter != null)
        {
            _entityPresenter.OnLocomotionStateChanged -= HandleLocomotionStateChanged;
        }
        if (_gamePresenter != null)
        {
            _gamePresenter.OnGameStateChanged -= HandleGameStateChange;
        }
        if (_actionController != null)
        {
            _actionController.OnChangeActionState -= HandleActionStateChange;
        }
    }
    void LateUpdate()
    {
        bool facingLeft = _entityPresenter.FacingDirection < 0;

        if (facingLeft == _previousFacing)
        {
            return;
        }

        _spriteRenderer.flipX = facingLeft;
        _previousFacing = facingLeft;

    }
    private void HandleLocomotionStateChanged(LocomotionState previous, LocomotionState current)
    {
        ChangeLocomotionAnimation(current);
    }
    private void HandleGameStateChange(GameState previous, GameState current)
    {
        if (current != GameState.Cleared)
        {
            return;
        }
        ChangeLocomotionAnimation(LocomotionState.Idle);
    }
    private void HandleActionStateChange(ActionState previous, ActionState current)
    {
        if (current == ActionState.Sliding)
        {
            _animator.SetTrigger(_slideTrigger);
            _animator.SetBool(_slideBool, true);
        }
        if (previous == ActionState.Sliding)
        {
            _animator.SetBool(_slideBool, false);
        }
    }

    private void ChangeLocomotionAnimation(LocomotionState current)
    {
        int animationIndex = current switch
        {
            LocomotionState.Idle => 0,
            LocomotionState.Walk => 1,
            LocomotionState.Dash => 1,
            LocomotionState.Rising => 2,
            LocomotionState.Falling => 3,
            _ => 0
        };
        _animator.SetInteger(_locomotationState, animationIndex);
        _animator.speed = current == LocomotionState.Dash ? _dashAnimationSpeed : 1f;
    }
}
