using UnityEngine;
using UnityEngine.SceneManagement;

// Menú principal: título y botones para jugar o salir.
public class MenuPrincipal : MonoBehaviour
{
    public const string NombreEscena = "MenuPrincipal";

    public string primerNivel = "Nivel2_PantanoNeblinoso";
    public Texture2D fondo;

    private GUIStyle estiloTitulo;
    private GUIStyle estiloBoton;

    void Start()
    {
        Time.timeScale = 1f;
    }

    void OnGUI()
    {
        if (estiloTitulo == null)
        {
            estiloTitulo = new GUIStyle(GUI.skin.label)
            {
                fontSize = 72,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            estiloTitulo.normal.textColor = new Color(1f, 0.92f, 0.5f);

            estiloBoton = new GUIStyle(GUI.skin.button) { fontSize = 30 };
        }

        if (fondo != null)
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), fondo, ScaleMode.ScaleAndCrop);

        float escala = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f));
        float centro = Screen.width / escala / 2f;

        GUI.Label(new Rect(centro - 450, 130, 900, 110), "Lost in the Forest", estiloTitulo);

        if (GUI.Button(new Rect(centro - 150, 320, 300, 70), "Jugar", estiloBoton))
        {
            EstadoNivel.Reiniciar();
            SceneManager.LoadScene(primerNivel);
        }

        if (GUI.Button(new Rect(centro - 150, 410, 300, 70), "Salir", estiloBoton))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}