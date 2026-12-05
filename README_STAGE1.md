# GTA KHAN – Stage 1 (Setup, Cinematic Intro, Main Menu, Settings, Save)

## 0. What you need (all free)
1. **Unity Hub**: https://unity.com/download
2. In Unity Hub > Installs > Install Editor: choose **Unity 2022.3 LTS** (latest 2022.3.x).
   Tick these modules: **Android Build Support**, and under it **OpenJDK** and **Android SDK & NDK Tools**.
3. An Android phone (Android 7.0+), a USB cable, and on the phone: Settings > About phone > tap *Build number* 7 times > Developer options > **USB debugging ON**.

## 1. Create the project
1. Unity Hub > New project > template **3D (Built-in Render Pipeline)** (NOT "Universal 3D"/URP: the procedural materials use built-in shaders).
2. Name it `GTAKhan`, create it.
3. Close Unity. Copy the **Assets/Scripts** folder from this package into your project's **Assets** folder (merge, so you get `Assets/Scripts/Core`, `Audio`, `UI`, `Cinematics`, `World`, `Game`, `Editor`). Open the project again and wait for compile (bottom-right spinner). The Console must show **no red errors**.

## 2. One-click setup
Menu bar: **GTA KHAN > 1 - Setup Project (run this first)**. It creates the 3 scenes (Intro, MainMenu, City), puts them in Build Settings in that order, sets package name `com.khanstudio.gtakhan`, landscape, IL2CPP, ARM64, OpenGL ES3, and adds the needed shaders.

## 3. Test in the editor (press Play on the Intro scene)
- Black screen ~1-2 s (music is synthesised), then fade-in on the aerial shot; subtitles appear at the bottom.
- ~27 s: white flash, boom, GTA KHAN title slams in with a shine; tagline "RULE YOUR CITY. WRITE YOUR STORY." fades in at ~29 s; then auto-load of the Main Menu.
- SKIP (top-right) or Esc jumps straight to the menu.
- Menu: CONTINUE is greyed out until you start a game. NEW GAME -> City test scene. In the City: "+$1,000 (TEST)", "SAVE NOW", then MAIN MENU -> CONTINUE: money must still be there. Settings sliders change volume live; DELETE SAVE asks for confirmation.
- Menu > MISSIONS lists the 8 campaign missions with status from your save.

## 4. Build the APK
1. File > Build Profiles (Unity 6) or Build Settings > **Android** > **Switch Platform** (takes a few minutes the first time).
2. **GTA KHAN > 2 - Build Android APK**. Output: `<project>/Builds/GTAKhan_Stage1.apk` (opens in Explorer/Finder when done). First build is slow (IL2CPP).
3. Install: phone connected by USB, then `adb install -r GTAKhan_Stage1.apk` (adb is inside the Unity Android SDK `platform-tools` folder), or copy the APK to the phone and open it (allow "install unknown apps").

## 5. Optional free fonts (recommended)
Download from Google Fonts (SIL Open Font License, free for commercial use):
- **Bebas Neue** -> rename file to `KhanTitle.ttf`
- **Rajdhani** (or Roboto) -> rename file to `KhanUI.ttf`
Put both in `Assets/Resources/Fonts/`. The code picks them up automatically; without them it falls back to Unity's built-in font.

## Not in Stage 1 (honest list)
- Urdu text and recorded voice acting: Urdu needs a shaping-capable text setup + font, so it is done together with real dialogue audio in Stage 2. The intro subtitles are English-only for now and there is no recorded voice yet (the audio is synthesised music/effects).
- KHAN is a primitive-built placeholder; real animated character, drivable car, open world and missions are Stages 2-5.
