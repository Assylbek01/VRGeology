using System;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public interface IDevice
{
    XRBaseInteractable Interactable { get; }
    bool IsTaken { get; }
    void PutInBackpack(Backpack backpack, Action takenEvent);
    void DropFromBackPack(Backpack backpack);
}
