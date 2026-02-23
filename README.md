# Technical Test: UI Systems & Advanced Visuals (Unity 6 / URP)

## 📝 Project Overview
This project demonstrates a high-end, modular UI system for mobile platforms. It combines **Data-Driven architecture** with custom **HLSL shaders** to create a polished user experience. Built using **Unity 6** and the **Universal Render Pipeline (URP)**, the project emphasizes scalability, performance, and juice.

---

## 🚀 Technical Features

### 1. Dynamic Bottom Bar & UI Logic
* **Data-Driven Architecture:** Uses `ScriptableObjects` (located in `Assets/ScriptableObject/BottomBar`) to drive UI content, allowing for easy updates without code changes.
* **Modular Managers:** Features a centralized `BottomBarManager` for selection logic and a `UIManager` for global interface control.
* **UX Feedback:** Includes responsive layout handling with `SafeArea.cs` and smooth transitions powered by **DOTween**.

### 2. Custom Shader Suite (Tech Artist Workflow)
Beyond standard UI, this project features a dedicated suite of custom shaders in `Assets/Shaders`:
* **UI Blur URP:** Real-time background blurring for popups using `_CameraOpaqueTexture`.
* **Shine Button Shader:** An interactive "shine" highlight effect to increase button visibility and premium feel.
* **Gradient Shader:** Smooth color transitions for UI elements without relying on heavy textures.
* **Scrolling Texture Shader:** Dynamic moving backgrounds/elements to add life to the interface.

### 3. Integrated Audio System
* **Centralized Management:** A robust `AudioManager` (found in `Assets/Scripts/AudioManager`) using the Singleton pattern.
* **Multi-Pack Integration:** Combines assets from **Casual Music Pack** and custom audio resources for a rich soundscape.
* **Dynamic Chime Sync:** Coroutines synchronize coin collection SFX with visual animations, ensuring satisfying player feedback.

---

## 🛠️ Requirements & Setup

* **Unity Version:** Unity 6 (6000.0.x or higher).
* **Render Pipeline:** Universal Render Pipeline (URP).
* **Key Plugins:** * **DOTween (Demigiant):** Located in `Assets/Plugins/Demigiant`.
    * **TextMeshPro:** Advanced typography and material presets.

### ⚠️ Configuration Notes
To ensure all shaders (especially **UI Blur**) render correctly:
1.  Go to `Project Settings > Graphics > URP Global Settings`.
2.  Enable the **Opaque Texture** checkbox in the active URP Asset.


---

## 📂 Project Structure (Based on Assets)
* **Assets/Shaders**: Custom HLSL suite (Blur, Gradient, Scrolling, Shine).
* **Assets/Scripts**: Organized by module (`AudioManager`, `BottomBarManager`, `Scenemanager`, `Setting`, `UIManager`, `SafeArea`).
* **Assets/ScriptableObject**: Configuration data for `BottomBar` and `Settings`.
* **Assets/Prefabs**: Modular UI and Audio components.
* **Assets/Animation**: UI Motion and transition assets.
* **Assets/Plugins/Demigiant**: DOTween core files.
* **Assets/Casual Music Pack & BaykalArts**: Third-party art and sound resources.

---

## ✒️ Author
**Agustin Grassi** - *Technical Artist*

https://agustingrassi.com/