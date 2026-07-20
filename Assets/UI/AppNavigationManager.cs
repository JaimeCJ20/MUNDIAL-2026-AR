using UnityEngine;

public class AppNavigationManager : MonoBehaviour
{
    [Header("UI Document GameObjects")]
    [SerializeField] private GameObject m_SplashUI;
    [SerializeField] private GameObject m_MainMenuUI;
    [SerializeField] private GameObject m_ArHudUI;
    [SerializeField] private GameObject m_ConfigUI;
    [SerializeField] private GameObject m_EstadiosUI;

    [Header("AR Camera Reference")]
    [SerializeField] private GameObject m_ArCamera;

    private void Start()
    {
        ShowSplashScreen();
    }

    private void HideAllScreens()
    {
        if (m_SplashUI != null) m_SplashUI.SetActive(false);
        if (m_MainMenuUI != null) m_MainMenuUI.SetActive(false);
        if (m_ArHudUI != null) m_ArHudUI.SetActive(false);
        if (m_ConfigUI != null) m_ConfigUI.SetActive(false);
        if (m_EstadiosUI != null) m_EstadiosUI.SetActive(false);
        if (m_ArCamera != null) m_ArCamera.SetActive(false);
    }

    public void ShowSplashScreen()
    {
        HideAllScreens();
        if (m_SplashUI != null) m_SplashUI.SetActive(true);
    }

    public void ShowMainMenu()
    {
        HideAllScreens();
        if (m_MainMenuUI != null) m_MainMenuUI.SetActive(true);
    }

    public void ShowArHud()
    {
        HideAllScreens();
        if (m_ArHudUI != null) m_ArHudUI.SetActive(true);
        if (m_ArCamera != null) m_ArCamera.SetActive(true);
    }

    public void ShowConfigScreen()
    {
        HideAllScreens();
        if (m_ConfigUI != null) m_ConfigUI.SetActive(true);
    }

    public void ShowEstadiosScreen()
    {
        HideAllScreens();
        if (m_EstadiosUI != null) m_EstadiosUI.SetActive(true);
    }
}