using UnityEngine;

public class ZonaCabana : MonoBehaviour
{
    public FantasmaMovement fantasma;

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            fantasma.ActivarCamino();
    }
}