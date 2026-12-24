# Meezan mobile app

Expo SDK 58, React Native, TypeScript. It opens in Expo Go: no custom native modules. The product rules are in `CLAUDE.md` §5.1 and §5.2, the API in `docs/contract.md`.

All commands run from `mobile/`, except the install.

```bash
pnpm install            # once, from the repository root
```

## Run it

**On a phone with Expo Go.** Use the Expo Go version that supports SDK 58. The phone and the computer must be on the same network.

```bash
EXPO_PUBLIC_API=mock npx expo start      # no server needed
```

Scan the QR code with Expo Go on Android, or with the Camera app on iPhone. If it does not connect, allow Node.js through the Windows firewall for private networks, or run `npx expo start --tunnel`, which sends the traffic through a third party.

**In a browser,** for quick checks only:

```bash
EXPO_PUBLIC_API=mock pnpm web            # http://localhost:8090
```

In PowerShell set the variable first: `$env:EXPO_PUBLIC_API = 'mock'; npx expo start`.

**With the real API on this computer.** Run the backend in its `Local` environment (`docs/contract.md`). `localhost` on a phone is the phone itself, so give it the computer's address, and let the backend listen on the network instead of `localhost` only:

```bash
EXPO_PUBLIC_API_URL=http://192.168.1.10:5080 npx expo start
```

## Every day: changes on the phone at once

The development build (`com.meezan.app` with `expo-dev-client`) is installed once. After that no APK is needed for changes in TypeScript, texts or images: they appear on the phone when a file is saved. Connect the phone by USB and run, from the repository root:

```powershell
powershell -ExecutionPolicy Bypass -File mobile\scripts\phone.ps1
```

It starts the local API when it is not running, links the phone to this computer over the cable, opens the app and runs Metro. Press `r` in that window to reload and `j` for the debugger. If the cable was unplugged, run it again.

A new development build is needed only when a package with native code is added or `app.json` changes: `npx expo prebuild -p android`, then `gradlew assembleDebug`. See "Build an APK" for what Windows needs. It is signed with the debug key, whose SHA-1 is registered for Google sign-in.

`expo-updates` is included but switched off in `app.json`. Turning it on needs the owner's Expo account.

## Environment variables

They are read when the bundle is built, so restart Expo after changing one (`npx expo start -c` if an old value stays). Everything that starts with `EXPO_PUBLIC_` ends up inside the app: never put a secret there.

| Name | Meaning | Without it |
| :-- | :-- | :-- |
| `EXPO_PUBLIC_API` | `mock` answers from inside the app | the real API is used |
| `EXPO_PUBLIC_API_URL` | Address of the API, without `/api/v1` | `http://localhost:5080` |
| `EXPO_PUBLIC_GOOGLE_WEB_CLIENT_ID` | Replaces the web client id written in `src/lib/features.ts`. The API needs the same one in `Google__ClientIds__0`, and the project an Android client with `com.meezan.app` and the SHA-1 of the signing key | the owner's project is used |
| `EXPO_NO_TELEMETRY` | `1` stops Expo from sending usage data | Expo's default |

## Mock mode

`src/lib/mock` answers with the same paths, envelope and status codes as the API and uses the same `@meezan/core` calculations. Any email and password sign in; the password `wrong` and the code `000000` are refused. Its data lives in memory and starts again on every reload.

In the browser another starting point can be chosen, then reload the page:

```js
sessionStorage.setItem('mock.scenario', 'gap')
```

`fresh` `new` `firstDay` `year` `over` `gap` `payday` `freelance` `investor` `beginner` `moved`

## Checks

```bash
pnpm typecheck
pnpm lint
pnpm test
npx expo-doctor
npx expo export -p android      # proves that the release bundle builds
```

`tests/structure.test.js` guards the rules: features never import each other, words come from the dictionary, colours from the palette, requests go through the API client, and every page is inside `(app)` or `(auth)`.

## Build an APK

It needs JDK 17 or later, the Android SDK and `ANDROID_HOME`. The `android/` folder is generated and not committed.

```bash
export EXPO_PUBLIC_API_URL=https://your-api.example
npx expo prebuild -p android --clean
cd android && ./gradlew assembleRelease
```

The file is `android/app/build/outputs/apk/release/app-release.apk`. Install it with `adb install -r <file>`.

- Android refuses plain `http` in a release build. Use `https`, or `EXPO_PUBLIC_API=mock` for a demo. To test against the API on this computer over USB, allow `http` for `localhost` only: add `app/src/main/res/xml/local_api.xml` with a `network-security-config` for that one domain, point `android:networkSecurityConfig` in the manifest at it, then run `adb reverse tcp:5080 tcp:5080`. Never ship that build.
- The generated project signs release builds with the debug key. That is fine for testing. Google Play needs your own key, kept outside the repository.
- Set `reactNativeArchitectures=arm64-v8a` in `android/gradle.properties` for a phone. An `x86_64` emulator needs its own build.
- After changing an `EXPO_PUBLIC_` value, delete `android/app/build/generated/assets` and `android/app/build/intermediates/assets`, or the old bundle is reused.

**On Windows** the native build breaks on paths over 260 characters. This worked on 24 December 2026:

1. Use a separate copy of the repository in a short folder, installed flat: `pnpm install --frozen-lockfile --config.node-linker=hoisted`.
2. Install `cmake;3.31.6` with the SDK manager. Its Ninja accepts long paths, the default one does not. Add `externalNativeBuild { cmake { version '3.31.6' } }` inside `android { }` in `android/app/build.gradle`. `LongPathsEnabled` must be 1 in Windows.
3. SDK parts used: platform `android-37.0`, build tools `37.0.0`, NDK `27.1.12297006`.

Xiaomi phones refuse `adb install` until **Install via USB** is on in Developer options. Copying the file to the phone and opening it works too.

## Where things are

```text
src/app/          routes only; (app) needs a session, (auth) does not
src/features/<x>/ api, components, hooks and screens of one part
src/components/   shared parts: ui, charts, wizard, questions, money, watch
src/lib/          theme, i18n, api, session, offline outbox, lock, mock
```

- Text: add the key to both `src/lib/i18n/ar.ts` and `en.ts`.
- Direction: use `start` and `end`, never `left` and `right`.
- An expense is written on the phone first and sent once. It belongs to the user who wrote it.
