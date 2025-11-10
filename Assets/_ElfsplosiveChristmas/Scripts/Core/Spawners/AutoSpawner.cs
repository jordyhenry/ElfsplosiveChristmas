using ElfsplosiveChristmas.Updatable;
using UnityEngine;

namespace ElfsplosiveChristmas.Spawner
{
    public class AutoSpawner<T> : Spawner<T>, IUpdatableObject where T : MonoBehaviour
    {
        [Header("Auto Spawner")]
        [SerializeField] protected float spawnIntervalInSeconds;
        private float deltaTimeSinceLastSpawn = float.MaxValue;

        public void UpdateObject(float deltaTime)
        {
            deltaTimeSinceLastSpawn += deltaTime;
            if (deltaTimeSinceLastSpawn >= spawnIntervalInSeconds)
            {
                if (Spawn() != null) // if we can spawn we reset the timer
                {
                    deltaTimeSinceLastSpawn = 0f;
                }
            }
        }
    }
}
