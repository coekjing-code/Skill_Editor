using UnityEngine;

public class CharacterBrain : MonoBehaviour
{
    public PlayerInputHandler Input { get; private set; }

    public CharacterMotor Motor { get; private set; }

    public CharacterAnimator Animator { get; private set; }

    public TargetSelector TargetSelector { get; private set; }

    public CharacterStateMachine StateMachine { get; private set; }

    public CombatController Combat { get; private set; }

    public bool IsLocking => TargetSelector.HasTarget;

    [SerializeField] ComboData ComboData;
    public int upperBodyLayerIndex = 1;

    private void Awake()
    {
        Input = GetComponent<PlayerInputHandler>();

        Motor = GetComponent<CharacterMotor>();

        Animator = GetComponent<CharacterAnimator>();

        TargetSelector = GetComponent<TargetSelector>();

        Combat = GetComponent<CombatController>();

        StateMachine = new CharacterStateMachine(this);
    }

    private void Start()
    {
        StateMachine.ChangeState(
            new IdleState(this)
        );
    }

    private void Update()
    {
        Input.Tick();

        HandleLockToggle();

        StateMachine.Tick();

        Motor.Tick();

        Animator.Tick();

        Combat.Tick();

        if (Input.AttackPressed)
        {
            var combo = ComboData;
            Combat.TryStartAction(new ComboAction(this, combo));
        }
    }

    private void LateUpdate()
    {
        Animator.LateTick();
    }

    private void HandleLockToggle()
    {
        if(Input.LockPressed)
        {
            TargetSelector.ToggleTarget();
        }
    }
}