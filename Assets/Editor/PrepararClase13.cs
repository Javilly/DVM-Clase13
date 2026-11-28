using System;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

public static class PrepararClase13
{
    private const string Escena = "Assets/Escenas/Clase13.unity";
    private const string Identificador = "ar.edu.uade.clase13";
    private static readonly Color Fondo = new Color32(14, 22, 36, 255);
    private static readonly Color Superficie = new Color32(30, 43, 63, 255);
    private static readonly Color Claro = new Color32(245, 249, 255, 255);
    private static readonly Color Secundario = new Color32(185, 204, 225, 255);
    private static readonly Color Acento = new Color32(57, 205, 171, 255);

    [MenuItem("Clase13/Generar escena")]
    public static void Generar()
    {
        PlayerSettings.productName = "Clase13";
        PlayerSettings.companyName = "UADE";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, Identificador);
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS, Identificador);
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, Identificador);
        GraphicsSettings.defaultRenderPipeline = null;

        var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var escala = canvas.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(720, 1280);
        escala.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        var fondo = Contenedor("Fondo", canvas.transform);
        fondo.gameObject.AddComponent<Image>().color = Fondo;
        var columna = Contenedor("Columna", fondo);
        columna.anchorMin = columna.anchorMax = new Vector2(0.5f, 0.5f);
        columna.sizeDelta = new Vector2(624, 1020);
        Organizar(columna, 0, 16);
        Etiqueta(columna, "Clase 13", 56, 74, Claro, FontStyle.Bold);

        var compras = Panel(columna, "Compras integradas");
        var tienda = compras.gameObject.AddComponent<Tienda>();
        tienda.resumen = Etiqueta(compras, "Monedas: 0\nAnuncios: activados", 28, 76, Claro);
        tienda.comprarMonedas = Boton(compras, "Comprar 100 monedas", tienda.ComprarMonedas);
        tienda.quitarAnuncios = Boton(compras, "Quitar anuncios", tienda.QuitarAnuncios);
        tienda.estado = Etiqueta(compras, "Fake Store en el Editor", 24, 56, Secundario);

        var avisos = Panel(columna, "Notificaciones locales");
        var notificaciones = avisos.gameObject.AddComponent<Notificaciones>();
        notificaciones.pedirPermiso = Boton(avisos, "Solicitar permiso", notificaciones.SolicitarPermiso);
        Boton(avisos, "Programar en 10 segundos", notificaciones.Programar);
        Boton(avisos, "Cancelar notificación", notificaciones.Cancelar);
        notificaciones.estado = Etiqueta(avisos, "Disponible en Android y iOS", 24, 56, Secundario);

        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        Directory.CreateDirectory("Assets/Escenas");
        if (!EditorSceneManager.SaveScene(escena, Escena)) throw new InvalidOperationException("No se pudo guardar la escena.");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Escena, true) };
        AssetDatabase.SaveAssets();
        Verificar();
    }

    public static void Verificar()
    {
        var escena = EditorSceneManager.OpenScene(Escena);
        var tienda = UnityEngine.Object.FindFirstObjectByType<Tienda>();
        var avisos = UnityEngine.Object.FindFirstObjectByType<Notificaciones>();
        var botones = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None);
        if (!escena.IsValid() || tienda == null || avisos == null ||
            tienda.resumen == null || tienda.estado == null || tienda.comprarMonedas == null ||
            tienda.quitarAnuncios == null || avisos.estado == null || avisos.pedirPermiso == null ||
            UnityEngine.Object.FindFirstObjectByType<Canvas>() == null ||
            UnityEngine.Object.FindFirstObjectByType<StandaloneInputModule>() == null ||
            botones.Length != 5 ||
            Array.Exists(botones, boton => boton.onClick.GetPersistentEventCount() != 1 ||
                                         boton.onClick.GetPersistentTarget(0) == null) ||
            EditorBuildSettings.scenes.Length != 1 || !EditorBuildSettings.scenes[0].enabled ||
            EditorBuildSettings.scenes[0].path != Escena ||
            PlayerSettings.defaultInterfaceOrientation != UIOrientation.Portrait ||
            PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android) != Identificador ||
            PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS) != Identificador ||
            GraphicsSettings.currentRenderPipeline != null)
            throw new InvalidOperationException("La configuración de Clase13 está incompleta.");

        Debug.Log("Clase13 verificada: escena, referencias, cinco botones, orientación, identificadores y Built-in.");
    }

    private static RectTransform Contenedor(string nombre, Transform padre)
    {
        var rect = new GameObject(nombre, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(padre, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static void Organizar(RectTransform rect, int margen, int espacio)
    {
        var layout = rect.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(margen, margen, margen, margen);
        layout.spacing = espacio;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
    }

    private static RectTransform Panel(Transform padre, string titulo)
    {
        var rect = Contenedor(titulo, padre);
        rect.gameObject.AddComponent<Image>().color = Superficie;
        Organizar(rect, 24, 10);
        Etiqueta(rect, titulo, 36, 52, Claro, FontStyle.Bold);
        return rect;
    }

    private static Text Etiqueta(Transform padre, string texto, int tamano, int alto, Color color,
        FontStyle estilo = FontStyle.Normal)
    {
        var rect = Contenedor(texto, padre);
        var etiqueta = rect.gameObject.AddComponent<Text>();
        etiqueta.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        etiqueta.text = texto;
        etiqueta.fontSize = tamano;
        etiqueta.fontStyle = estilo;
        etiqueta.color = color;
        etiqueta.alignment = TextAnchor.MiddleLeft;
        etiqueta.resizeTextForBestFit = true;
        etiqueta.resizeTextMinSize = 16;
        etiqueta.resizeTextMaxSize = tamano;
        etiqueta.raycastTarget = false;
        rect.gameObject.AddComponent<LayoutElement>().preferredHeight = alto;
        return etiqueta;
    }

    private static Button Boton(Transform padre, string texto, UnityAction accion)
    {
        var rect = Contenedor(texto, padre);
        var imagen = rect.gameObject.AddComponent<Image>();
        imagen.color = Acento;
        rect.gameObject.AddComponent<LayoutElement>().preferredHeight = 66;
        var boton = rect.gameObject.AddComponent<Button>();
        boton.targetGraphic = imagen;
        Etiqueta(rect, texto, 28, 66, Fondo, FontStyle.Bold).alignment = TextAnchor.MiddleCenter;
        UnityEventTools.AddPersistentListener(boton.onClick, accion);
        return boton;
    }
}
