using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(HeatSystem))]
public class PlayerController : MonoBehaviour
{
    private PlayerMovement movement;
    private HeatSystem heatSystem;
    private IWeapon weapon;

    private IPlayerState currentState;
    private IPlayerState normalState;
    private IPlayerState overheatedState;

    [SerializeField] private InputAction moveAction;
    [SerializeField] private InputAction ShootAction;

    [Header("Player Bounds")]
    [SerializeField, Range(0f, 1f)] private float minScreenY = 0.05f;
    [SerializeField, Range(0f, 1f)] private float maxScreenY = 0.4f;
    private void OnEnable()
    {
        moveAction.Enable();
        ShootAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        ShootAction.Disable();
    }


    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        heatSystem = GetComponent<HeatSystem>();
        weapon = GetComponent<IWeapon>();

        normalState = new PlayerNormalState(this);
        overheatedState = new PlayerOverheatedState(this);

        heatSystem.OnOverheat += () => SwitchState(overheatedState);
    }

    private void Start()
    {
        SwitchState(normalState);

    }

    private void Update()
    {
        currentState.Update();

        if (!heatSystem.IsOverheated && currentState == overheatedState)
            SwitchState(normalState);
    }

    private void SwitchState(IPlayerState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    //States

    public void HandleMovement()
    {
        Vector2 movementInput = moveAction.ReadValue<Vector2>();

        Camera cam = Camera.main;

        float minY = cam.ViewportToWorldPoint(new Vector3(0f, minScreenY, 0f)).y;
        float maxY = cam.ViewportToWorldPoint(new Vector3(0f, maxScreenY, 0f)).y;
        Vector3 position = movement.transform.position;

        position.y = Mathf.Clamp(position.y, minY, maxY);
        movement.transform.position = position;

        Vector2 input = new Vector2(
            movementInput.x,
            movementInput.y
        );

        
        

        //position.y = Mathf.Clamp( position.y, minY, maxY );

       
        movement.Move(input);
      
    }

    public void HandleShooting()
    {
        if (!ShootAction.IsPressed())
            return;

        if (heatSystem.IsOverheated)
            return;

        if (weapon.Fire())
        {
            heatSystem.AddHeat();
        }
    }
}
