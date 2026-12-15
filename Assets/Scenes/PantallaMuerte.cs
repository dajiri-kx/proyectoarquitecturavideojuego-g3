using UnityEngine;
using UnityEngine.SceneManagement;

// Pantalla "Theo ha muerto". Se crea sola al llamar PantallaMuerte.Mostrar();

public class PantallaMuerte : MonoBehaviour
{
    private static PantallaMuerte actual;

    private GUIStyle estiloTitulo;
    private GUIStyle estiloBoton;

    public static void Mostrar()
    {
        if (actual != null) return; 

        actual = new GameObject("PantallaMuerte").AddComponent<PantallaMuerte>();
        Time.timeScale = 0f; // congela el juego
    }

    void OnGUI()
    {
        GUI.depth = -100; 

        if (estiloTitulo == null)
        {
            estiloTitulo = new GUIStyle(GUI.skin.label)
            {
                fontSize = 64,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            estiloTitulo.normal.textColor = new Color(0.9f, 0.2f, 0.2f);

            estiloBoton = new GUIStyle(GUI.skin.button) { fontSize = 28 };
        }

        GUI.color = new Color(0f, 0f, 0f, 0.85f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float escala = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f));
        float centro = Screen.width / escala / 2f;

        GUI.Label(new Rect(centro - 450, 180, 900, 100), "Theo ha muerto", estiloTitulo);

        if (GUI.Button(new Rect(centro - 160, 340, 320, 65), "Reintentar", estiloBoton))
            Cargar(SceneManager.GetActiveScene().name);

        if (GUI.Button(new Rect(centro - 160, 425, 320, 65), "Salir al menú", estiloBoton))
            Cargar(MenuPrincipal.NombreEscena);
    }

    void Cargar(string escena)
    {
        Time.timeScale = 1f;
        EstadoNivel.Reiniciar();
        SceneManager.LoadScene(escena);
    }
}