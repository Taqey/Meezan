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

## Environment variables

They are read when the bundle is built, so restart Expo after changing one (`npx expo start -c` if an old value stays). Everything that starts with `EXPO_PUBLIC_` ends up inside the app: never put a secret there.

| Name | Meaning | Without it |
| :-- | :-- | :-- |
| `EXPO_PUBLIC_API` | `mock` answers from inside the app | the real API is used |
| `EXPO_PUBLIC_API_URL` | Address of the API, without `/api/v1` | `http://localhost:5080` |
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

- Android refuses plain `http` in a release build. Use `https`, or `EXPO_PUBLIC_API=mock` for a demo.
- The generated project signs release builds with the debug key. That is fine for testing. Google Play needs your own key, kept outside the repository.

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
