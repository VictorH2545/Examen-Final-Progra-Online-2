
using Fusion;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(GroundCheck))]
public class MovementController : NetworkBehaviour
{
    private Rigidbody rbPlayer;

    [SerializeField] private Animator _animator;
    private Vector2 inputs;


    private void Awake()
    {
        rbPlayer = GetComponent<Rigidbody>();
    }

    public override void FixedUpdateNetwork()
    {
        if (Object.HasStateAuthority)
        {

            if (GetInput(out NetworkInfoData input) && HasInputAuthority && HasStateAuthority) // si hay input
            {
                inputs = input.move;
                Movement(input);
                UpdateAnimations(input);

            }
        }
    }

    private void UpdateAnimations(NetworkInfoData input)
    {
        _animator.SetBool("IsWalking", input.move.magnitude > 0.01f);
        _animator.SetBool("IsRunning", input.buttons.IsSet(NetworkInfoData.BUTTON_RUN));
        _animator.SetFloat("WalkingZ", input.move.y);
        _animator.SetFloat("WalkingX", input.move.x);
    }


    #region Movimiento

    [SerializeField] private float walkSpeed = 5.5f;
    [SerializeField] private float runSpeed = 7.7f;
    [SerializeField] private float crouchSpeed = 3.9f;

    private void Movement(NetworkInfoData input)
    {
        rbPlayer.linearVelocity = transform.localRotation * new Vector3(input.move.x, 0, input.move.y) * (Time.deltaTime * Speed(input));

    }

    private float Speed(NetworkInfoData input)
    {                                                              // .IsSet es para revisar si un boton esta presionado
        return input.move.y < 0 || input.move.x != 0 ? walkSpeed : input.buttons.IsSet(NetworkInfoData.BUTTON_RUN) ? runSpeed : walkSpeed;
    }


    #endregion


}