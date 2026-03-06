using BlackLedger.Systems;
using UnityEngine;

namespace BlackLedger.Hub
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class HubPlayerController : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        private CharacterController characterController;
        private Vector3 velocity;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            float inputX = Input.GetAxisRaw("Horizontal");
            float inputZ = Input.GetAxisRaw("Vertical");
            Vector3 input = new Vector3(inputX, 0f, inputZ).normalized;

            float targetSpeed = input.sqrMagnitude > 0f ? GameBootstrap.Services.Config.moveSpeed : 0f;
            Vector3 targetVelocity = input * targetSpeed;

            float acceleration = input.sqrMagnitude > 0f
                ? GameBootstrap.Services.Config.acceleration
                : GameBootstrap.Services.Config.deceleration;

            velocity = Vector3.MoveTowards(velocity, targetVelocity, acceleration * Time.deltaTime);
            characterController.Move(velocity * Time.deltaTime);

            if (input.sqrMagnitude > 0.001f)
            {
                transform.forward = Vector3.Slerp(transform.forward, input, 15f * Time.deltaTime);
            }

            if (animator != null)
            {
                animator.SetFloat("Speed", velocity.magnitude);
            }
        }

        public void TriggerInteractAnimation()
        {
            if (animator != null)
            {
                animator.SetTrigger("InteractTrigger");
            }
        }
    }
}
