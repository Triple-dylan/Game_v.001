using UnityEngine;

namespace BlackLedger.Systems
{
    public sealed class PlayerContext
    {
        public PlayerContext(GameObject actor, GameServices services)
        {
            Actor = actor;
            Services = services;
        }

        public GameObject Actor { get; }
        public GameServices Services { get; }
    }
}
