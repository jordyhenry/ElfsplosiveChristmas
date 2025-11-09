using System;
using UnityEngine;

namespace ElfsplosiveChristmas.Collision
{
    [RequireComponent(typeof(Elf))]
    [RequireComponent(typeof(Collider))]
    public class ElfCollisionNotifier : MonoBehaviour, ICollisionNotifier
    {
        public event Action<object, object> OnCollided;
        private Elf _elf;

        void Start()
        {
            _elf = GetComponent<Elf>();
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<Elf>(out var otherElf))
                OnCollided?.Invoke(_elf, otherElf);
        }
    }
}