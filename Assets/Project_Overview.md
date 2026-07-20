# Project Overview: AR Football Experience

This project is a mobile Augmented Reality (AR) application developed in Unity 6, designed to showcase 3D football-themed models (representing different countries like Brasil, Croatia, Spain, England, and Portugal) using image recognition. The application features a stylized futuristic UI built with UI Toolkit and manages AR state transitions via a centralized navigation system.

## 1. Project Description
The AR Football Experience is an interactive mobile application (Android) that utilizes Vuforia Engine to augment real-world image targets with stylized 3D football assets. Target users are football fans interested in a high-tech, futuristic visualization of national team icons. The core experience is built on three pillars:
*   **AR Visualization:** High-quality 3D models of iconic football elements linked to specific nations.
*   **Futuristic UI/UX:** A consistent "Sci-Fi/Tech" aesthetic across all interface panels using Unity’s UI Toolkit.
*   **Seamless Navigation:** A managed flow from a simulated system "boot-up" to the AR camera experience.

## 2. Gameplay Flow / User Loop
The user experience follows a linear progression controlled by the `AppNavigationManager`:
1.  **Boot Phase (Splash Screen):** The user is met with a simulated terminal-style loading screen. A progress bar fills while "system logs" (simulating satellite connections and module initialization) populate the screen.
2.  **Authentication/Ready:** Once "loading" is 100% complete, a "Start" button is enabled.
3.  **Command Center (Main Menu):** The user enters the main hub where they can choose to enter the "Camera Module" or "Configuration" (placeholder).
4.  **AR Session (AR Hud):** Activating the Camera Module shows the AR HUD. The user can then point their device at recognized image targets (like player images or national team logos) to see 3D models rendered in the real world.
5.  **Exit/Return:** Users can navigate back from the AR session to the Main Menu or Splash Screen at any time.

## 3. Architecture
The project uses a **Manager-Pattern** for UI orchestration and a **Component-Based** approach for AR behaviors.

*   **AppNavigationManager:** Acts as the central state controller. It holds references to UI root GameObjects and the AR Camera, toggling their active states to switch views.
*   **UI Controllers:** Each major screen (`SplashScreen`, `MainMenu`, `ArHud`) has its own controller class that handles logic local to that view and communicates with the `AppNavigationManager` for transitions.
*   **Vuforia Integration:** The `ARCamera` is maintained active even during the splash screen to ensure the AR Engine is ready by the time the user reaches the camera view.
*   **Data Flow:** UI interactions (Button clicks) trigger methods in `AppNavigationManager`, which manages the visibility of `UIDocument` objects.

`Location: Assets/UI`

## 4. Game Systems & Domain Concepts

### AR Tracking System
Uses Vuforia Engine to track Image Targets.
*   `ImageTargetBehaviour`: Standard Vuforia component used to detect specific images.
*   `DefaultObserverEventHandler`: Handles events when a target is found or lost (e.g., showing/hiding the 3D models).
*   **Models**: Specifically curated FBX models for nations like `BRASIL`, `ESPAÑA`, and `INGLATERRA`.
`Location: Assets/StreamingAssets/Vuforia` (Database) and `Assets/MODELOS 3D`

### Navigation & State System
Manages the transitions between application "states" (Splash, Menu, HUD).
*   `AppNavigationManager`: The singleton-like controller for switching between screens.
*   `SplashScreenController`: Handles simulated loading logic via Coroutines and dynamic text updates.
`Location: Assets/UI/AppNavigationManager.cs`

## 5. Scene Overview
The project currently operates within a single primary scene:
*   **SampleScene.unity:** Contains the entire application structure including the AR Camera, UI Documents, and Image Targets. 
*   **Structure:**
    *   **Management:** `AppNavigationManager` and Global Volume.
    *   **UI:** `SplashUI`, `MainMenuUI`, `ArHudUI` (each as a separate `UIDocument`).
    *   **AR:** `ARCamera` and various `ImageTarget` GameObjects (Bellingham, CR7, Croacia, etc.).

## 6. UI System
Built entirely using **UI Toolkit (UITK)**, moving away from legacy UGUI.
*   **Framework:** Uses `.uxml` for structure and `.uss` for styling (Sci-Fi/Futuristic theme).
*   **Binding:** Controllers (`SplashScreenController`, etc.) use `rootVisualElement.Q<T>("name")` to query and bind to UI elements.
*   **Screens:**
    *   `SplashScreen`: Features a `ScrollView` for simulated terminal logs and a `ProgressBar`.
    *   `MainMenu`: Simple button grid for module selection.
    *   `ArHud`: Overlay for the AR camera with a return button.
*   **Extension:** To add a screen, create a new `.uxml`, a corresponding Controller class, and add a reference to it in the `AppNavigationManager`.

`Location: Assets/UI`

## 7. Asset & Data Model
*   **3D Assets:** Organized by country folder in `MODELOS 3D`. Each folder contains the FBX, Textures, and Materials (Standard URP Shaders).
*   **AR Data:** Vuforia configuration and database files (`PROYECTO_PERSONAL.xml/.dat`) are stored in `StreamingAssets`.
*   **UI Assets:** Panel settings and global theme sheets are located in the `UI` and `UI Toolkit` folders.
*   **Naming Convention:** 3D models often retain their generator prefixes (e.g., `tripo_convert_...`), while code follows PascalCase for classes and `m_` prefix for private serialized fields.

## 8. Notes, Caveats & Gotchas
*   **AR Camera Lifecycle:** The `ARCamera` is kept active during the splash screen to hide the initialization latency of Vuforia. Do not disable it unless you want a delay when entering the AR HUD.
*   **Simulated Loading:** The Splash Screen progress is currently simulated (`SimulateLoading` coroutine) and does not reflect actual asset loading.
*   **Platform Target:** Optimized for Android; ensure the Vuforia license key is correctly set in `Resources/VuforiaConfiguration` for build deployment.
*   **UI Toolkit Version:** The project uses Unity 6's latest UITK features; ensure any new UI styles are compatible with `UnityDefaultRuntimeTheme`.