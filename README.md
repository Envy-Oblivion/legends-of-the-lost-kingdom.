# Legends of the Lost Kingdom — GitHub cloud-build package

This package contains a Unity 2022.3 project skeleton, the playable prototype scripts, and GitHub Actions workflows for requesting a Unity activation file and building an Android APK with GameCI.

## Before starting
A GitHub account alone is not enough: Unity requires a valid license to run its Editor in cloud CI. Do not send your Unity password or license file in this chat, and never commit them into the repository. Add credentials only as GitHub Actions repository secrets.

Official GameCI docs:
- Activation: https://game.ci/docs/3/github/activation/
- Builder: https://game.ci/docs/github/builder/

## Step A — create a repository
1. Open https://github.com and sign in.
2. Create a new repository named `legends-of-the-lost-kingdom`.
3. For easiest upload from Android, open the repository in Chrome and enable **Desktop site**.
4. Create a GitHub Codespace from the repository (Code → Codespaces → Create codespace on main).
5. In the Codespace terminal, upload this ZIP through the Explorer's Upload Files control, then run:
   `unzip Legends_of_the_Lost_Kingdom_GitHub_Cloud_Build.zip`
   `cp -a LegendsOfTheLostKingdom_GitHubBuild/. .`
   `git add .`
   `git commit -m "Add Unity RPG prototype and Android cloud build"`
   `git push`
   (If you upload the ZIP into the Codespace root, adjust the unzip path to match its displayed filename.)
6. If Codespaces is unavailable on your GitHub plan, use the repository's Add file → Upload files page in Desktop site mode and upload the extracted project files.

## Step B — Unity Personal license activation
1. In the repository, open **Actions**.
2. Select **Request Unity activation file** and press **Run workflow**.
3. When it finishes, download the `Unity-Activation-File` artifact.
4. Extract the `.alf` file and open https://license.unity3d.com/manual. Upload the `.alf` file and follow the Unity license portal instructions to obtain a `.ulf` license file.
5. In GitHub repository **Settings → Secrets and variables → Actions**, add:
   - `UNITY_LICENSE` — the complete contents of the `.ulf` file
   - `UNITY_EMAIL` — your Unity account email
   - `UNITY_PASSWORD` — your Unity account password
6. Do not share these values with anyone or commit them into the repository.

**Important limitation:** Unity's current documentation warns that manual activation of Personal licenses may no longer be supported in some cases. If the Unity portal does not offer a Personal license for the generated `.alf`, this activation route may be blocked. Do not buy a license just to continue without first checking Unity's current options.

## Step C — build the APK
1. Open **Actions → Build Android APK**.
2. Press **Run workflow** and select the `main` branch.
3. Wait for the job to finish. If it fails, open the job log; license and Unity-version errors are common first setup issues.
4. On a successful run, open the run summary and download the artifact named `LegendsOfTheLostKingdom-Android-APK`.
5. Extract that downloaded ZIP. It contains `LegendsOfTheLostKingdom.apk`.
6. Open the APK on your Android phone and allow installation from that source if Android asks.

## Project setup
- Unity Editor: 2022.3.62f1
- URP package: 14.0.11
- Android target: ARM64, minimum Android API 23
- The build method generates a scene containing `GameBootstrap` and builds `Build/LegendsOfTheLostKingdom.apk`.

## Prototype scope and honest status
The current game is a small generated Green Valley arena. It includes player movement, a follow camera, touch joystick and HUD buttons, basic melee attacks, chasing enemies, one two-phase boss, XP/levels, a basic inventory, quest state, and PlayerPrefs save/load. It is not the full six-region commercial RPG. Primitive placeholder geometry is used. The project has not yet been validated in the Unity Editor or on physical devices.
