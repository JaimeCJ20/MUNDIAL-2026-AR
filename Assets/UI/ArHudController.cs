/*
2026-07-14 AI-Tag
This was created with the help of Assistant, a Unity Artificial Intelligence product.
*/
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ArHudController : MonoBehaviour
{
    private Button m_HudBackBtn;
    private AppNavigationManager m_NavigationManager;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        m_HudBackBtn = root.Q<Button>("btn-hud-back");
        m_NavigationManager = FindAnyObjectByType<AppNavigationManager>();

        if (m_HudBackBtn != null)
        {
            m_HudBackBtn.clicked += OnBackClicked;
        }
    }

    private void OnDisable()
    {
        if (m_HudBackBtn != null)
        {
            m_HudBackBtn.clicked -= OnBackClicked;
        }
    }

    private void OnBackClicked()
    {
        Debug.Log("Saliendo de la Cámara AR y volviendo al menú...");
        if (m_NavigationManager != null)
        {
            m_NavigationManager.ShowMainMenu();
        }
    }
}
