using Kraken.AudioSystem;
using UnityEngine;
using Zenject;

namespace BigDreamLab
{
    public class KrakenAudioSystemInstaller : MonoInstaller
    {
        [SerializeField] private int initialSourcesCount;
        public override void InstallBindings()
        {
            var krakenAudioSystem = new KrakenAudioSystem(initialSourcesCount);
            Container.Bind<KrakenAudioSystem>().FromInstance(krakenAudioSystem);
        }
    }
}