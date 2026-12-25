# Inclusive VR Art Exhibition: Multiplayer Scripts

Unity C# scripts for the synchronous multiplayer layer of a VR art exhibition prototype, developed for the study:

> **Designing Inclusive Virtual Reality Art Exhibitions for Blind and Low-Vision Audiences**
>
> Jingling Zhang, Hongsen Chen, Mingming Fan, and Rachel L. Franz (manuscript)

## Overview

The prototype was developed in Unity3D and deployed on Oculus Quest 3. It is a shared VR art exhibition in which blind and low-vision (BLV) visitors and their sighted companions can visit together. The exhibition uses [Netcode for GameObjects](https://docs-multiplayer.unity3d.com/netcode/current/about/) to keep all visitors in the same virtual space. The scripts in this repository implement the networking pieces of that prototype:

- starting a hosted or joined multiplayer session,
- synchronizing each visitor avatar's position and orientation,
- synchronizing each avatar's animation state, and
- animating a visitor's virtual hand from their own VR controller input.

The four files are the scripts extracted from the larger Unity project. They are provided as a record of the implementation and as a starting point for other research prototypes. The full exhibition (scenes, prefabs, artwork, audio descriptions, haptic feedback, and teleportation) is not included, so this repository is not a standalone, runnable Unity project.

## Contents

| File | What it does |
| --- | --- |
| [`Scripts/NetworkConnect.cs`](Scripts/NetworkConnect.cs) | The connection entry point. `Create()` calls `NetworkManager.Singleton.StartHost()` to start a session as host; `Join()` calls `NetworkManager.Singleton.StartClient()` to join an existing session as a client. Intended to be wired to UI buttons. |
| [`Scripts/NetworkTransformClient.cs`](Scripts/NetworkTransformClient.cs) | Subclass of Netcode's `NetworkTransform`. Overrides `OnIsServerAuthoritative()` to return `false`, so the owning client's locally tracked headset and controller poses are authoritative for its avatar's transform and are then synchronized to other visitors. |
| [`Scripts/NetworkAnimatorClient.cs`](Scripts/NetworkAnimatorClient.cs) | Subclass of Netcode's `NetworkAnimator`. Overrides `OnIsServerAuthoritative()` to return `false`, so the owning client drives its own avatar's animation state and that state is synchronized to other visitors. |
| [`Scripts/NetworkAnimateHandOnInput.cs`](Scripts/NetworkAnimateHandOnInput.cs) | Subclass of `NetworkBehaviour`. On the owning client only (`IsOwner`), reads the pinch and grip input actions every frame and writes them to the hand Animator's `Trigger` and `Grip` parameters, so the virtual hand follows the visitor's real hand. Other visitors see the synchronized animation state instead of running this input logic. |

Each script starts with a Chinese header comment that describes its purpose, its role in the multiplayer exhibition, and how it relates to the paper.

## How the scripts fit together

1. One visitor starts the exhibition with `NetworkConnect.Create()`, becoming the host; companions join with `NetworkConnect.Join()`, becoming clients.
2. Each visitor's avatar carries a `NetworkObject`, a `NetworkTransformClient`, and a `NetworkAnimatorClient`.
3. On each headset, `NetworkAnimateHandOnInput` lets the local owner turn their own pinch and grip input into hand gestures.
4. `NetworkAnimatorClient` and `NetworkTransformClient` share those gestures and the avatar's pose with the other visitors, whose copies do not run the owner-only input code.

This lets companions see each other's avatar, hand gestures, and posture while exploring the exhibition together.

## Requirements

- Unity with the Input System package
- Netcode for GameObjects
- An XR/OpenXR setup providing hand or controller animation input (the prototype used Oculus Quest 3)
- A rigged virtual hand with an Animator exposing float parameters named `Trigger` and `Grip`, plus two `InputActionProperty` fields for pinch and grip

The exact Unity and package versions were not part of the extracted files, so they are not pinned here.

## Known issue in the prototype code

In `NetworkAnimateHandOnInput.cs`, `gripValue` is read from `pinchAnimationAction.action` rather than `gripAnimationAction.action`, so `gripAnimationAction` is currently unused and the `Grip` parameter mirrors the pinch input. The code is published as it appeared in the research prototype. If separate grip input is intended, change that read to `gripAnimationAction.action.ReadValue<float>()`.

## Data availability and privacy

This repository releases implementation code only. It does not contain study recordings, interview transcripts, or participant information; such raw qualitative data can identify participants and are not publicly shareable. The interview guide and manuscript are not part of this repository.

## Contributors

Jingling Zhang，The Hong Kong University of Science and Technology (Guangzhou)
