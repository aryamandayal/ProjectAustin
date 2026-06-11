using UnityEngine;

public class PoopPickup : MonoBehaviour
{
    [SerializeField] private bool isPickedUp;

    public bool IsPickedUp => isPickedUp;

    public bool TryPickUp()
    {
        if (isPickedUp)
        {
            return false;
        }

        isPickedUp = true;
        Destroy(gameObject);
        return true;
    }
}
