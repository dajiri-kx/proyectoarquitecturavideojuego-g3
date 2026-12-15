using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menú de Unity: Lost in the Forest > Configurar menú principal
// Crea la escena del menú y ordena las escenas en Build Settings.
public static class ConfigurarMenu
{
    const string RutaMenu = "Assets/Scenes/MenuPrincipal.unity";
    const string RutaNivel1 = "Assets/Nivel1_ClaroRobles/Nivel1_ClaroRobles.unity";
    const string RutaNivel2 = "Assets/Scenes/Nivel2_PantanoNeblinoso.unity";
    const string RutaFondo = "Assets/Nivel1_ClaroRobles/Sprites/fondo_bosque.png";

    [MenuItem("Lost in the Forest/Configurar menú principal")]
    static void Configurar()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (File.Exists(RutaMenu))
        {
            EditorSceneManager.OpenScene(RutaMenu);
        }
        else
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camara = new GameObject("Main Camera");
            camara.tag = "MainCamera";
            var cam = camara.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.07f, 0.15f, 0.10f);
            camara.AddComponent<AudioListener>();

            var menu = new GameObject("MenuPrincipal").AddComponent<MenuPrincipal>();
            menu.fondo = AssetDatabase.LoadAssetAtPath<Texture2D>(RutaFondo);

            EditorSceneManager.SaveScene(escena, RutaMenu);
        }

        // El menú queda primero (es lo que abre el juego compilado).
        var principales = new[] { RutaMenu, RutaNivel1, RutaNivel2 };
        var lista = new List<EditorBuildSettingsScene>();
        foreach (var ruta in principales)
            lista.Add(new EditorBuildSettingsScene(ruta, true));
        lista.AddRange(EditorBuildSettings.scenes.Where(s => !principales.Contains(s.path)));
        EditorBuildSettings.scenes = lista.ToArray();

        EditorUtility.DisplayDialog("Menú listo",
            "Se configuró el menú principal y se agregaron los niveles a Build Settings.\n\nPresioná Play.", "OK");
    }
}