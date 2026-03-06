using UnityEngine;

namespace BlackLedger.Combat
{
    public sealed class CombatVfxSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject hitVfxPrefab;

        public void SpawnHit(Vector3 position)
        {
            if (hitVfxPrefab != null)
            {
                GameObject instance = Instantiate(hitVfxPrefab, position, Quaternion.identity);
                Destroy(instance, 1.5f);
                return;
            }

            GameObject fallback = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            fallback.transform.position = position;
            fallback.transform.localScale = Vector3.one * 0.3f;
            Destroy(fallback.GetComponent<Collider>());
            Destroy(fallback, 0.15f);
        }
    }
}
