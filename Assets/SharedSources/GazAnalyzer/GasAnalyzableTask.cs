using TaskSystem;
using UnityEngine;

namespace Kraken
{
    public class GasAnalyzableTask : EventListenerTask
    {
        [SerializeField] private GasAnalyzable _analyzable;

        [SerializeField] private bool _affectCanBeAnalysed = true;

        public override void BeforeStart()
        {
            base.BeforeStart();
            if(_affectCanBeAnalysed) _analyzable.CanBeAnalysed = true;
        }

        public override void CompleteTask()
        {
            if(_affectCanBeAnalysed) _analyzable.CanBeAnalysed = false;
            base.CompleteTask();
        }
    }
}
