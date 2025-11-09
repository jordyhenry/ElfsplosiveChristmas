using ElfsplosiveChristmas.Domain;
using UnityEngine;

namespace ElfsplosiveChristmas
{
    public class Elf : MonoBehaviour
    {
        public ElfData ElfData;

        public void Setup(ElfData data)
        {
            ElfData = data;
        }
    }
}