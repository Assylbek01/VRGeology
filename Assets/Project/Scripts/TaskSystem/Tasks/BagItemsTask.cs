using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TaskSystem
{
    /// <summary>
    /// Ждёт, пока все перечисленные предметы окажутся в сумке (Bag).
    /// В сумке должно быть не меньше слотов (Bag.models), чем предметов.
    /// </summary>
    public class BagItemsTask : MonoBehaviourTask
    {
        [SerializeField] private Bag _bag;
        [SerializeField] private List<Takeable> _items = new List<Takeable>();

        public override async UniTask Execute()
        {
            await UniTask.WaitUntil(AllItemsInBag);
        }

        private bool AllItemsInBag()
        {
            foreach (var item in _items)
                if (item && !_bag.Contains(item))
                    return false;

            return true;
        }
    }
}
