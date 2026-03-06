using BlackLedger.Systems;
using BlackLedger.UI;
using UnityEngine;

namespace BlackLedger.Hub
{
    public sealed class HubInteractor : MonoBehaviour
    {
        [SerializeField] private LayerMask interactionMask = ~0;
        [SerializeField] private InteractionPromptView promptView;

        private readonly Collider[] overlapBuffer = new Collider[16];

        public void Configure(InteractionPromptView view)
        {
            promptView = view;
        }

        private void Update()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            IInteractable interactable = FindClosestInteractable();
            if (interactable == null)
            {
                promptView?.Hide();
                return;
            }

            string prompt = interactable.GetPromptText();
            if (string.IsNullOrWhiteSpace(prompt))
            {
                prompt = "E Interact";
            }

            promptView?.Show(prompt);

            if (!Input.GetKeyDown(KeyCode.E))
            {
                return;
            }

            PlayerContext context = new(gameObject, GameBootstrap.Services);
            if (!interactable.CanInteract(context))
            {
                return;
            }

            HubPlayerController playerController = GetComponent<HubPlayerController>();
            playerController?.TriggerInteractAnimation();
            interactable.Interact(context);
        }

        private IInteractable FindClosestInteractable()
        {
            float radius = GameBootstrap.Services.Config.interactionRadius;
            int count = Physics.OverlapSphereNonAlloc(transform.position, radius, overlapBuffer, interactionMask, QueryTriggerInteraction.Collide);

            IInteractable best = null;
            float bestDistanceSq = float.MaxValue;
            PlayerContext context = new(gameObject, GameBootstrap.Services);

            for (int i = 0; i < count; i++)
            {
                Collider hit = overlapBuffer[i];
                if (hit == null)
                {
                    continue;
                }

                MonoBehaviour[] behaviours = hit.GetComponentsInParent<MonoBehaviour>();
                for (int j = 0; j < behaviours.Length; j++)
                {
                    if (behaviours[j] is not IInteractable interactable)
                    {
                        continue;
                    }

                    if (!interactable.CanInteract(context))
                    {
                        continue;
                    }

                    float distanceSq = (hit.transform.position - transform.position).sqrMagnitude;
                    if (distanceSq >= bestDistanceSq)
                    {
                        continue;
                    }

                    best = interactable;
                    bestDistanceSq = distanceSq;
                }
            }

            return best;
        }

        private void OnDrawGizmosSelected()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, GameBootstrap.Services.Config.interactionRadius);
        }
    }
}
