using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class MainMenuController : MonoBehaviour
{
    private Button m_BackBtn;
    private Button m_CameraModuleBtn;
    private Button m_ConfigModuleBtn;
    private Button m_EstadiosModuleBtn;

    private VisualElement m_CameraCard;
    private VisualElement m_ConfigCard;
    private VisualElement m_EstadiosCard;

    private AppNavigationManager m_NavigationManager;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        m_BackBtn = root.Q<Button>("btn-back-home");
        m_CameraModuleBtn = root.Q<Button>("btn-camera-module");
        m_ConfigModuleBtn = root.Q<Button>("btn-config-module");
        m_EstadiosModuleBtn = root.Q<Button>("btn-estadios-module");

        m_CameraCard = root.Q<VisualElement>("card-camera");
        m_ConfigCard = root.Q<VisualElement>("card-config");
        m_EstadiosCard = root.Q<VisualElement>("card-estadios");

        m_NavigationManager = FindAnyObjectByType<AppNavigationManager>();

        if (m_BackBtn != null) m_BackBtn.clicked += OnBackClicked;
        if (m_CameraModuleBtn != null) m_CameraModuleBtn.clicked += OnCameraModuleClicked;
        if (m_ConfigModuleBtn != null) m_ConfigModuleBtn.clicked += OnConfigModuleClicked;
        if (m_EstadiosModuleBtn != null) m_EstadiosModuleBtn.clicked += OnEstadiosModuleClicked;

        if (m_CameraCard != null) m_CameraCard.RegisterCallback<ClickEvent>(evt => { OnCameraModuleClicked(); evt.StopPropagation(); });
        if (m_ConfigCard != null) m_ConfigCard.RegisterCallback<ClickEvent>(evt => { OnConfigModuleClicked(); evt.StopPropagation(); });
        if (m_EstadiosCard != null) m_EstadiosCard.RegisterCallback<ClickEvent>(evt => { OnEstadiosModuleClicked(); evt.StopPropagation(); });
    }

    private void OnDisable()
    {
        if (m_BackBtn != null) m_BackBtn.clicked -= OnBackClicked;
        if (m_CameraModuleBtn != null) m_CameraModuleBtn.clicked -= OnCameraModuleClicked;
        if (m_ConfigModuleBtn != null) m_ConfigModuleBtn.clicked -= OnConfigModuleClicked;
        if (m_EstadiosModuleBtn != null) m_EstadiosModuleBtn.clicked -= OnEstadiosModuleClicked;
    }

    private void OnBackClicked()
    {
        Debug.Log("Volviendo a la pantalla de carga...");
        if (m_NavigationManager != null) m_NavigationManager.ShowSplashScreen();
    }

    private void OnCameraModuleClicked()
    {
        Debug.Log("Abriendo Módulo: Cámara AR");
        if (m_NavigationManager != null) m_NavigationManager.ShowArHud();
    }

    private void OnConfigModuleClicked()
    {
        Debug.Log("Abriendo Módulo: Configuración AR");
        if (m_NavigationManager != null) m_NavigationManager.ShowConfigScreen();
    }

    private void OnEstadiosModuleClicked()
    {
        Debug.Log("Abriendo Módulo: Estadios AR");
        if (m_NavigationManager != null) m_NavigationManager.ShowEstadiosScreen();
    }
}