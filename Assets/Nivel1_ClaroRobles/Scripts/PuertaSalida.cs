
using UnityEngine;
using UnityEngine.SceneManagement;

// Permite salir del nivel cuando el jugador reúne las llaves necesarias.
public class PuertaSalida : MonoBehaviour
{
    [Tooltip("Nombre exacto de la escena del siguiente nivel.")]
    public string siguienteEscena = "";

    public Sprite spriteAbierta;
    public float esperaAntesDeCambiar = 2f;

    [Header("Requisito de llaves")]
    public int llavesNecesarias = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || EstadoNivel.nivelCompletado) return;

        if (EstadoNivel.llavesRecolectadas < llavesNecesarias)
        {
            int faltantes = llavesNecesarias - EstadoNivel.llavesRecolectadas;

            EstadoNivel.MostrarMensaje(
                "Necesitás " + faltantes + " llave(s) más para abrir la puerta."
            );
            return;
        }

        EstadoNivel.nivelCompletado = true;

        if (spriteAbierta != null)
            GetComponent<SpriteRenderer>().sprite = spriteAbierta;

        EstadoNivel.MostrarMensaje("¡Nivel completado!", 10f);

        if (!string.IsNullOrEmpty(siguienteEscena))
            Invoke(nameof(CargarSiguiente), esperaAntesDeCambiar);
    }

    void CargarSiguiente()
    {
        EstadoNivel.Reiniciar();
        SceneManager.LoadScene(siguienteEscena);
    }
}
