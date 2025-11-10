using UnityEngine;

namespace ElfsplosiveChristmas.Domain
{
    [CreateAssetMenu(fileName = "Elf Data", menuName = "Elfsploding Christmas/Elf Data")]
    public class ElfDataScriptable : ScriptableObject
    {
        [SerializeField] private ElfData data;

        public ElfData Data => data;
    }
}
