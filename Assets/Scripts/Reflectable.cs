using System.Collections.Generic;
using UnityEngine;

public class Reflectable : MonoBehaviour
{
    public const string REFLECTION_LAYER = "Reflection";

    [SerializeField, Tooltip("The sprite renderers whose sprites to reflect (must be on this GameObject or on its children). If empty, will find all sprite renderers on this GameObject and its children.")]
    private SpriteRenderer[] spriteRenderers;
    [Tooltip("Base vertical offset of the reflection relative to the original sprite. This should be where your sprite touches the ground.")]
    public float offset = 0f;
    [Tooltip("Additional vertical offset to simulate height off the ground.")]
    public float height = 0f;
    [SerializeField, Tooltip("If true, the order in layer of the reflected sprites will be reversed.")]
    private bool reverseOrderInLayer = false;
    public bool ReverseOrderInLayer => reverseOrderInLayer;
    [Tooltip("If true, child transforms will be synchronized as well.")]
    public bool syncChildTransforms = false;
    [Tooltip("Tint color to apply to the reflected sprites.")]
    public Color tintColor = Color.white;
    [Tooltip("If true, the reflected sprites will be flipped vertically.")]
    public bool flipY = true;

    private Reflection reflection;

    private void Start()
    {
        // Get sprite renderers if not specified
        if(spriteRenderers == null || spriteRenderers.Length == 0)
        {
            spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        }

        // Create reflection object
        GameObject reflectionObj = new(gameObject.name + " Reflection");
        reflection = reflectionObj.AddComponent<Reflection>();
        reflection.target = transform;
        reflection.reflectable = this;
    }

    private void OnDestroy()
    {
        if(reflection)
            Destroy(reflection);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 position = transform.position + Vector3.up * offset;
        Gizmos.DrawLine(position + Vector3.left * 100f, position + Vector3.right * 100f);
    }

    /// <summary>
    /// Sets the collection of <see cref="SpriteRenderer"/> instances to be used by this component, in case this needs to be done programmatically.
    /// </summary>
    /// <remarks>
    /// This method must be called before Start is invoked.
    /// Attempting to call it afterward will result in an error, and the operation will not be performed.
    /// </remarks>
    /// <param name="renderers">
    /// An array of <see cref="SpriteRenderer"/> objects to assign.
    /// This value cannot be modified after Start has been called.
    /// </param>
    public void SetSpriteRenderers(SpriteRenderer[] renderers)
    {
        if(didStart)
        {
            Debug.LogError("Cannot set sprite renderers after Start has been called.");
            return;
        }
        spriteRenderers = renderers;
    }

    // Inner class so it isn't exposed in the editor
    public class Reflection : MonoBehaviour
    {
        public Transform target;
        public Reflectable reflectable;
        public Dictionary<SpriteRenderer, SpriteRenderer> rendererMap = new();
        public Dictionary<Transform, Transform> transformMap = new();

        void Start()
        {
            if(reflectable == null)
            {
                Debug.LogError("Reflectable is not set.");
                return;
            }

            transformMap.Add(target, transform);

            // Recreate hierarchy of target
            foreach(SpriteRenderer sr in reflectable.spriteRenderers)
            {
                GameObject reflectionSRObj;
                if(sr.transform == target)
                    reflectionSRObj = gameObject;
                else
                    reflectionSRObj = new(sr.gameObject.name);

                SpriteRenderer renderer = reflectionSRObj.AddComponent<SpriteRenderer>();
                rendererMap.Add(sr, renderer);

                if(sr.transform == target)
                    continue; // Object is the root, don't need to create parents

                Transform currentOriginal = sr.transform;
                Transform currentCopy = reflectionSRObj.transform;

                // Traverse the hierarchy upwards and create necessary parents
                while(true)
                {
                    transformMap.TryAdd(currentOriginal, currentCopy); // Add to map if not already present
                    if(currentOriginal.parent == null)
                        break;
                    if(transformMap.TryGetValue(currentOriginal.parent, out Transform parent))
                    {
                        currentCopy.SetParent(parent);
                        break;
                    }
                    currentOriginal = currentOriginal.parent;
                    currentCopy.SetParent(new GameObject(currentOriginal.gameObject.name).transform);
                    currentCopy = currentCopy.parent;
                }
            }

            foreach(KeyValuePair<Transform, Transform> kvp in transformMap)
            {
                UpdateTransform(kvp.Key, kvp.Value, true);
            }
            foreach(KeyValuePair<SpriteRenderer, SpriteRenderer> kvp in rendererMap)
            {
                // For whatever reason, this line sometimes causes the wrong sprite to be displayed, even though the correct sprite is assigned
                //UpdateRenderer(kvp.Key, kvp.Value);

                // Apply mask interaction
                kvp.Value.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                kvp.Value.sortingLayerID = SortingLayer.NameToID(REFLECTION_LAYER);
            }
        }

        void LateUpdate()
        {
            if(reflectable == null)
            {
                Debug.LogWarning("Reflectable is not set. Destroying Reflection.");
                Destroy(gameObject);
            }

            foreach(KeyValuePair<Transform, Transform> kvp in transformMap)
            {
                UpdateTransform(kvp.Key, kvp.Value);
            }
            foreach(KeyValuePair<SpriteRenderer, SpriteRenderer> kvp in rendererMap)
            {
                UpdateRenderer(kvp.Key, kvp.Value);
            }
        }

        void UpdateTransform(Transform original, Transform copy, bool force = false)
        {
            if(!copy.parent)
            {
                Vector3 position = original.position;
                position.y += 2f * (reflectable.offset - reflectable.height);
                // Mirror rotation vertically
                Quaternion rotation = original.rotation;
                rotation.y = -rotation.y;
                rotation.w = -rotation.w;
                //copy.rotation.ToAngleAxis(out float angle, out Vector3 axis);
                //axis.y = -axis.y;
                //copy.SetPositionAndRotation(position, Quaternion.AngleAxis(angle, axis));
                copy.SetPositionAndRotation(position, rotation);
                copy.localScale = original.localScale;
            }
            else if(reflectable.syncChildTransforms || force)
            {
                Vector3 localPosition = original.localPosition;
                localPosition.y = -localPosition.y; // Flip vertically
                // Mirror rotation vertically
                Quaternion rotation = original.localRotation;
                rotation.y = -rotation.y;
                rotation.w = -rotation.w;
                copy.SetLocalPositionAndRotation(localPosition, rotation);
                copy.localScale = original.localScale;
            }
        }

        void UpdateRenderer(SpriteRenderer original, SpriteRenderer copy)
        {
            // Copy properties
            if(copy.sprite != original.sprite)
                copy.sprite = original.sprite;
            copy.color = original.color * reflectable.tintColor;
            copy.flipX = original.flipX;
            copy.flipY = original.flipY ^ reflectable.flipY;
            copy.drawMode = original.drawMode;
            copy.size = original.size;
            copy.tileMode = original.tileMode;
            copy.sortingOrder = reflectable.reverseOrderInLayer ? -original.sortingOrder : original.sortingOrder;
        }
    }
}
