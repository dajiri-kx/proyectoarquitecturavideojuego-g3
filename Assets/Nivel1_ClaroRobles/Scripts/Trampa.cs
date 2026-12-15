using UnityEngine;

// Si el jugador toca la trampa (o cae al vacío), aparece la pantalla de muerte.
public class Trampa : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PantallaMuerte.Mostrar();
    }
}