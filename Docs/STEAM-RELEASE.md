# Steam Release Preparation

This is a preparation checklist. Steamworks integration and platform builds are **not implemented or validated yet**.

## 1. Steamworks partner setup

- [ ] Create or join a Steamworks partner account.
- [ ] Complete the required identity, tax and banking steps with Valve.
- [ ] Create the app and record its App ID privately in the release configuration.
- [ ] Do not commit Steam publisher credentials, private keys or account tokens.

## 2. Unity player settings

- [ ] Product Name: `Build a Ai`
- [ ] Company Name: choose the final publisher name.
- [ ] Set a release version and platform-appropriate icons.
- [ ] Configure URP quality levels and test low, medium and high presets.
- [ ] Add and verify all production scenes in Build Profiles / Build Settings.

## 3. Windows and Linux builds

- [ ] Install the Windows Build Support module.
- [ ] Install the Linux Build Support module.
- [ ] Build Windows x86_64 and test on a clean Windows machine.
- [ ] Build Linux x86_64 and test on a supported Linux distribution.
- [ ] Test controller, keyboard/mouse, save/load, resolution changes and quit/relaunch.
- [ ] Keep build outputs outside source control.

## 4. Steamworks features

- [ ] Integrate and pin a tested Steamworks.NET version.
- [ ] Initialize Steam only when the Steam client is available; provide an offline fallback.
- [ ] Create achievements in Steamworks and map stable API names in code.
- [ ] Implement Cloud Save with conflict handling and local-save fallback.
- [ ] Add lobby invitations only after multiplayer host migration and disconnect cases are tested.
- [ ] Never ship Steam Web API keys or publisher credentials in the client.

## 5. Store page

- [ ] Final capsule art, screenshots and trailer.
- [ ] Short and long descriptions, supported languages and feature list.
- [ ] Accurate system requirements and accessibility information.
- [ ] Review age rating, content survey and regional requirements.
- [ ] Verify all store assets use licensed or original material.

## 6. Release validation

- [ ] Run a clean install test for both platforms.
- [ ] Test save migration from the previous release.
- [ ] Verify achievements and Cloud Save in Steam's test environment.
- [ ] Complete QA for crashes, performance, networking and accessibility.
- [ ] Upload depots with SteamPipe and test a password-protected beta branch.
- [ ] Publish only after all blocking tests pass.
