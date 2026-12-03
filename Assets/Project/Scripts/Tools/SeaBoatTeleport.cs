using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class SeaBoatTeleport : MonoBehaviour
{
    [SerializeField] private TeleportationProvider newProvider;

    public void ChangeProvider()
    {
        TeleportationArea teleportationArea = FindObjectOfType<TeleportationArea>();

        teleportationArea.teleportationProvider = newProvider;
    }
}
