using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class EstadiosScreenController : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private AppNavigationManager m_NavigationManager;

    [Header("3D Stadium Models (scene objects)")]
    [SerializeField] private GameObject m_AztecaModel;
    [SerializeField] private GameObject m_MetLifeModel;
    [SerializeField] private GameObject m_VancouverModel;

    [Header("Preview Camera")]
    [SerializeField] private Camera m_PreviewCamera;

    private Button m_BackBtn;
    private Button m_ToggleAzteca;
    private Button m_ToggleMetLife;
    private Button m_ToggleVancouver;

    private VisualElement m_PreviewAzteca;
    private VisualElement m_PreviewMetLife;
    private VisualElement m_PreviewVancouver;

    private Image m_ImageAzteca;
    private Image m_ImageMetLife;
    private Image m_ImageVancouver;

    private GameObject m_CurrentActiveModel;
    private VisualElement m_CurrentOpenPreview;

    private bool m_IsDragging;
    private Vector2 m_LastPointerPos;

    private void OnEnable()
    {
        Debug.Log("EstadiosScreenController: OnEnable INICIO");

        var root = GetComponent<UIDocument>().rootVisualElement;

        m_BackBtn = root.Q<Button>("btn-back-menu");
        m_ToggleAzteca = root.Q<Button>("btn-toggle-azteca");
        m_ToggleMetLife = root.Q<Button>("btn-toggle-metlife");
        m_ToggleVancouver = root.Q<Button>("btn-toggle-vancouver");

        m_PreviewAzteca = root.Q<VisualElement>("preview-azteca");
        m_PreviewMetLife = root.Q<VisualElement>("preview-metlife");
        m_PreviewVancouver = root.Q<VisualElement>("preview-vancouver");

        m_ImageAzteca = root.Q<Image>("image-azteca");
        m_ImageMetLife = root.Q<Image>("image-metlife");
        m_ImageVancouver = root.Q<Image>("image-vancouver");

        if (m_NavigationManager == null) m_NavigationManager = FindAnyObjectByType<AppNavigationManager>();

        if (m_BackBtn != null) m_BackBtn.clicked += OnBackClicked;

        if (m_ToggleAzteca != null) m_ToggleAzteca.clicked += () => ToggleStadium(m_AztecaModel, m_PreviewAzteca, m_ImageAzteca);
        if (m_ToggleMetLife != null) m_ToggleMetLife.clicked += () => ToggleStadium(m_MetLifeModel, m_PreviewMetLife, m_ImageMetLife);
        if (m_ToggleVancouver != null) m_ToggleVancouver.clicked += () => ToggleStadium(m_VancouverModel, m_PreviewVancouver, m_ImageVancouver);

        RegisterDrag(m_ImageAzteca);
        RegisterDrag(m_ImageMetLife);
        RegisterDrag(m_ImageVancouver);

        // Todo cerrado y apagado al entrar a la pantalla
        SetPreviewVisible(m_PreviewAzteca, false);
        SetPreviewVisible(m_PreviewMetLife, false);
        SetPreviewVisible(m_PreviewVancouver, false);

        if (m_AztecaModel != null) m_AztecaModel.SetActive(false);
        if (m_MetLifeModel != null) m_MetLifeModel.SetActive(false);
        if (m_VancouverModel != null) m_VancouverModel.SetActive(false);

        m_CurrentActiveModel = null;
        m_CurrentOpenPreview = null;

        Debug.Log("EstadiosScreenController: OnEnable FIN");

    }

    private void OnDisable()
    {
        if (m_BackBtn != null) m_BackBtn.clicked -= OnBackClicked;

        // Apagar todo al salir de la pantalla
        if (m_AztecaModel != null) m_AztecaModel.SetActive(false);
        if (m_MetLifeModel != null) m_MetLifeModel.SetActive(false);
        if (m_VancouverModel != null) m_VancouverModel.SetActive(false);

        m_CurrentActiveModel = null;
        m_CurrentOpenPreview = null;
    }

    private void OnBackClicked()
    {
        if (m_NavigationManager != null) m_NavigationManager.ShowMainMenu();
    }

    private void ToggleStadium(GameObject model, VisualElement preview, Image image)
    {
        bool wasAlreadyOpen = (m_CurrentOpenPreview == preview);

        if (m_CurrentOpenPreview != null) SetPreviewVisible(m_CurrentOpenPreview, false);
        if (m_CurrentActiveModel != null) m_CurrentActiveModel.SetActive(false);

        if (wasAlreadyOpen)
        {
            m_CurrentOpenPreview = null;
            m_CurrentActiveModel = null;
            return;
        }

        if (model != null) model.SetActive(true);
        SetPreviewVisible(preview, true);

        if (image != null && m_PreviewCamera != null && m_PreviewCamera.targetTexture != null)
        {
            image.image = m_PreviewCamera.targetTexture;
        }

        m_CurrentActiveModel = model;
        m_CurrentOpenPreview = preview;
    }

    private void SetPreviewVisible(VisualElement preview, bool visible)
    {
        if (preview == null) return;
        preview.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void RegisterDrag(Image image)
    {
        if (image == null) return;

        image.RegisterCallback<PointerDownEvent>(evt =>
        {
            m_IsDragging = true;
            m_LastPointerPos = evt.position;
            image.CapturePointer(evt.pointerId);
        });

        image.RegisterCallback<PointerMoveEvent>(evt =>
        {
            if (!m_IsDragging || m_CurrentActiveModel == null) return;

            Vector2 delta = (Vector2)evt.position - m_LastPointerPos;
            m_LastPointerPos = evt.position;

            float rotationSpeed = 0.3f;
            m_CurrentActiveModel.transform.Rotate(Vector3.up, -delta.x * rotationSpeed, Space.World);
        });

        image.RegisterCallback<PointerUpEvent>(evt =>
        {
            m_IsDragging = false;
            image.ReleasePointer(evt.pointerId);
        });
    }
}
