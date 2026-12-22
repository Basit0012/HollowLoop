# Hollow Loop

A short first-person psychological horror game made in **Unity 6** and **C#** in 7 days.

You land in Shimla late at night and take a taxi to a village that is on no map. The driver will not stay. Find the key, open the village gate, and learn what was real. The story is told in Hinglish.

## Gameplay

1. **Intro:** typewriter story text and a flight video, then the game scene loads.
2. **Taxi ride:** the taxi drives itself and stops at a trigger, where you get out and take control.
3. **Village:** explore in the dark with a flashlight and find the Village Key.
4. **Gate:** it stays locked until you have the key, then opens slowly.
5. **Ending:** a fade to black, an ending video and the final story text.

## Controls

| Key | Action |
|---|---|
| W A S D | Move |
| Mouse | Look |
| F | Flashlight on/off |
| Space or Enter | Show the full line / next line in story scenes |

## What I built

| System | Script |
|---|---|
| Intro sequence with typewriter text, video and scene loading | [`IntroManager.cs`](Assets/Script/IntroManager.cs) |
| Self-driving taxi and hand-over to the player | [`AutoTaxi.cs`](Assets/AutoTaxi.cs), [`StopTaxiTrigger.cs`](Assets/StopTaxiTrigger.cs) |
| Key pickup and locked gate | [`KeyPickup.cs`](Assets/Script/KeyPickup.cs), [`GateUnlock.cs`](Assets/Script/GateUnlock.cs) |
| On-screen messages that create their own UI if none exists | [`SimpleUIMessage.cs`](Assets/Script/SimpleUIMessage.cs) |
| Ending sequence with video, story text and timeout handling | [`EndingSequenceManager.cs`](Assets/Script/EndingSequenceManager.cs) |

**Tech:** Unity 6 (6000.3), C#, URP, coroutines, trigger colliders, TextMeshPro, VideoPlayer, Git LFS

## Known issues and planned fixes

- [ ] **Not optimised.** The project is large and uses heavy textures. Next: profile it, compress textures, and add LODs and occlusion culling.
- [ ] **Unused assets** and demo scenes are still in the project and should be removed.
- [ ] **Key state is a static variable** that is never reset, so it can carry over if the scene is reloaded. It should move to a game-state object.
- [ ] **Key and gate have no sound** assigned in the scene yet.
- [ ] **No pause menu, settings or saving.**
- [ ] **No enemy encounter yet.** Tension comes from the setting and story.
- [ ] **Story text is Hinglish only.** English subtitles are planned.
- [ ] **No downloadable build yet.**

## Run it

1. Install [Git LFS](https://git-lfs.com), then clone this repository. It is a large download.
2. Open it in Unity 6000.3.10f1 or a later 6000.3 version.
3. Open `Assets/Scenes/IntroScene.unity` and press Play.

## Credits

The environment art, taxi, terrain tools and first-person controller are third-party assets and belong to their creators. They include Viking Village, Forest Pack, ADG Textures, ALP Assets, GVOZDY, Handpainted Free Taxi Pack, Tom's Terrain Tools, Unity Starter Assets and Mini First Person Controller. The scripts listed above are the project's own.
