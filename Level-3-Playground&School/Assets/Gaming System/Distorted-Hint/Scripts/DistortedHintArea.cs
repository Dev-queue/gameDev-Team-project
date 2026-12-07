using System.Collections.Generic;
using UnityEngine;

namespace Distorted.Hints
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class DistortedHintArea : MonoBehaviour
    {
        [TextArea(2, 6)] public string hintText;
        [TextArea(2, 6)] public string[] additionalPages = new string[0];
        public bool available = true;
        internal static readonly List<DistortedHintArea> Areas = new List<DistortedHintArea>();
        readonly HashSet<Collider2D> contacts = new HashSet<Collider2D>();

        void Reset() { GetComponent<BoxCollider2D>().isTrigger = true; }
        void OnEnable() { Areas.Add(this); }
        void OnDisable() { Areas.Remove(this); contacts.Clear(); }

        void OnTriggerStay2D(Collider2D other)
        {
            if (!other.isTrigger && (other.CompareTag("Player") ||
                (other.attachedRigidbody && other.attachedRigidbody.CompareTag("Player"))))
                contacts.Add(other);
        }

        void OnTriggerExit2D(Collider2D other) { contacts.Remove(other); }

        internal float DistanceToPlayer()
        {
            float distance = float.PositiveInfinity;
            if (!available || string.IsNullOrWhiteSpace(hintText)) return distance;
            foreach (var contact in contacts)
                if (contact && contact.enabled && contact.gameObject.activeInHierarchy &&
                    GetComponent<BoxCollider2D>().IsTouching(contact))
                    distance = Mathf.Min(distance, ((Vector2)contact.bounds.center - (Vector2)transform.position).sqrMagnitude);
            return distance;
        }
    }
}
