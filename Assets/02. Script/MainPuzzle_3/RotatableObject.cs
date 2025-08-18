using UnityEngine;
using LaserPuzzle;

public class RotatableObject : MonoBehaviour, IInteractable
{
    protected bool canInteract = true;

    public void OnClick()
    {
        if (canInteract)
            transform.Rotate(new Vector3(0f, 90f, 0f));
    }
}
