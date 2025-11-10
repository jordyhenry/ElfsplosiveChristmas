using ElfsplosiveChristmas.Extensions;
using UnityEngine;

namespace ElfsplosiveChristmas.Spawner
{
    public class GiftSpawner : AutoSpawner<Gift>
    {
        [Header("Gift Spawner")]
        [SerializeField] private Collider spawnAreaCollider;
        [SerializeField] private Transform giftsContainer;

        protected override Gift FactoryMethod()
        {
            var gift = base.FactoryMethod();
            gift.transform.position = spawnAreaCollider.bounds.GetRandomPosition();
            gift.transform.rotation = Random.rotation;
            gift.transform.SetParent(giftsContainer);
            return gift;
        }
    }
}
