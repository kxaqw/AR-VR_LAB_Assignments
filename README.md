# AR/VR Systems and Applications — Lab Assignments

Student: **Sharapova Elizabet**, ID **240372**  
Module 4-ARV-10-826 · Unity 6.6 (6000.6.6f1), URP, OpenXR + Meta XR SDK 209, XR Interaction Toolkit 3.6.1

## Open the project
1. Unity Hub → Add → this folder (Unity 6000.6.6f1, Android build support).
2. Scenes are in `Assets/Scenes/Labs/`. Every scene can be rebuilt from code: **XR Lab → Build → …** (`Assets/Editor/LabBuilder*.cs`).
3. Desktop testing uses the XR Interaction Simulator (Starter Assets sample).

## Labs
| Week | Scene(s) | Scripts |
|---|---|---|
| 1 | `Lab1_Scene` | project setup (OpenXR on Android + Standalone, Meta Project Setup Tool) |
| 2 | `Lab2_Transform`, `Lab2_AssetPipeline` | ProBuilder crate → OBJ (cm) → Scale Factor 0.01 → `Prefabs/Crate` |
| 3 | `Lab3_StereoLayers`, `Lab3_Vection` | per-eye culling masks, Animator `Speed` 0/1/2 |
| 4 | `Lab4_Lifecycle`, `Lab4_Grab` | `Spin`, `Bobber`, `Pulser`, `GrabFeedback` |
| 5 | `Lab5_Interaction`, `Lab5_Menu` | `InteractionFeedback`, `MenuActions`, `HeadLockedMenu`, `MenuAttachmentSwitcher` |
| 6 | `Lab6_ThirdPerson`, `Lab6_VRLocomotion` | `ThirdPersonController`, `OrbitCamera`, `ComfortVignette`, `CratePushTest` |
| 7 | `Lab7_Tracking`, `Lab7_Anchors` | `PoseReadout`, `ThreeDofSimulator`, `TrackingLossDetector`, `SceneQuery`, `AnchorPersistence`, `SurfacePlacer` |
| 9 | `Lab9_Performance`, `Lab9_AudioHaptics` | `PerfSampler`, `AudioCue`, `ControllerHaptics` |
| 10 | `Lab10_Passthrough`, `Lab10_InfoTags` | `DepthOnlyOccluder.shader`, `OcclusionTestPlacer`, `EnvironmentalTagger` |
| 11 | `Lab11_ColorSync`, `Lab11_SharedRoom` | `NetworkLauncherUI`, `NetworkColorSync`, `PlayerAvatarDriver`, `PushableCrateNetwork`, `AvatarSpawner` |
| 12–13 | done in my semester project VR-Music-Room (`Assets/VRMusicRoom/CourseLabs`) | copies in `Assets/Labs/Week12`, `Week13` |

Measured data and CSV templates: `Results/`. Ratings that need a person in the headset are marked *pending*.
