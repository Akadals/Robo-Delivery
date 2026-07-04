using System.Collections.Generic;
using UnityEngine;

public class InteractableArea : MonoBehaviour
{
    public List<Interactable> interactables = new();
    private bool entered = false;

    private void Update()
    {
        for (int i = interactables.Count - 1; i >= 0; i--)
        {
            var interact = interactables[i];
            if (interact == null) continue;
            if (GameManager.Instance.Player.HoldItem != null &&
                interact.TryGetComponent<ProductInstance>(out _))
                interact.SetIsActive(false);
            else interact.SetIsActive(entered);
        }
    }
    private void OnTriggerEnter(Collider other)
        => entered = true;
    private void OnTriggerExit(Collider other)
        => entered = false;
}
