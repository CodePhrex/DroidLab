# Official Visual Experience Overhaul
Approved November 25, 2026. Prioritize UI-01–UI-08 before resuming Sprint 29. Preserve all functional modules and authorization safeguards.

| Stage | Deliverable |
|---|---|
| UI-01 | Design tokens, brand assets, component specifications |
| UI-02 | Windows icon and animated startup splash |
| UI-03 | Reusable interactive WPF controls: buttons, knobs, meters, progress, inputs, dropdowns |
| UI-04 | Icon navigation, workspace layout and transitions |
| UI-05 | Command Center, device thumbnails and contextual actions |
| UI-06 | All functional modules redesigned |
| UI-07 | Motion, notifications, dialogs and polish |
| UI-08 | Accessibility, performance, actual screenshots and interaction acceptance |

Palette: canvas #0B1119, surface #182433, accent #00E5B0, blue #398CFF, ink #F2F6FC. Orbitron/Inter with Segoe UI fallback. Use semantic dynamic resources, visible keyboard focus, reduced motion, unknown data states, no fabricated telemetry. Preserve light theme. Device thumbnails must use licensed assets or original generic vectors. Controls must support keyboard interaction and accessible names. CI is necessary but not visual acceptance. Track each stage separately; do not resume Sprint 29 before UI acceptance.

## Implementation evidence (2026-11-27)
- UI-01/02: branding, splash and native icon foundations merged (PRs #41–42); visual acceptance pending.
- UI-03: control foundations and workspace integration merged (PRs #43–48); Windows CI #96 successful for PR #48. PR #49 added static regression checks; PR #50 added runtime WPF accessibility and range smoke checks; PR #51 corrected pointer tick snapping and focus redraw (Windows CI #102 successful). Dedicated pointer mapping regression checks merged in PR #52 (Windows CI run 46051489168, successful for head 8c5e28115510b7d83b7cf9862ab0ef391f45a0c2); physical interaction, screenshots and visual acceptance remain pending.
- UI-04–08: pending. Sprint 29 remains deferred.

## UI-03 acceptance candidate
- [Windows x64 artifact](https://github.com/CodePhrex/DroidLab/actions/runs/46051489168/artifacts/15224512285) (PR #52 build; artifact metadata verified 2026-11-27).
- On Windows, verify splash and icon, keyboard focus, knob pointer snapping and endpoints, meter unknown states, inputs and dropdowns in both themes. Capture actual screenshots and record pass/fail with build SHA. Do not mark visual acceptance based on CI alone.

## Evidence update — 2026-11-29
- PR #60: live control theme regression merged; Windows CI #116 passed.
- PR #61: collapsible output merged; Windows CI #118 passed.
- PR #62: workspace regression merged; Windows CI #120 passed for head `a079cef224c08540fd3abf59ac50e2dc213711b2` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/46291107100)). [Release candidate](https://github.com/CodePhrex/DroidLab/actions/runs/46291107100/artifacts/15322046472) metadata verified unexpired.
- UI-04 navigation glyphs proposed on this branch; CI and runtime validation pending. Compact toggle and transitions outstanding.
- Issue #54 remains open; actual Windows screenshots, reference approval and owner acceptance outstanding. No scores assigned. Sprint 29 remains gated.

## Evidence update — 2026-12-01
- UI-04: PR #69 navigation transition regression merged; main Windows CI run 46609089580 passed. PR #70 production appearance selector and isolated preference regression merged at `178907a085cd8f7fc4f7c6a292b5a8220f2a9a0d`; exact-head Windows CI #143 ([run](https://github.com/CodePhrex/DroidLab/actions/runs/46682569927)) passed.
- UI-05: original generic theme-aware device-card vector proposed on this branch; CI and runtime visual validation pending. Illustration is not a device model identification or hardware evidence.
- Issue #54 remains open; UI acceptance, reference approvals, actual screenshots and scores remain outstanding. Sprint 29 remains gated.

## Evidence update — 2026-12-10
- UI-03: PR #75 merged into main at `4bfe9ad183769828ad45cad82336a2319511661b`; exact-head Windows CI #162 ([run](https://github.com/CodePhrex/DroidLab/actions/runs/48548524282)) passed, including Expander and horizontal scrollbar runtime regression. [Release candidate](https://github.com/CodePhrex/DroidLab/actions/runs/48548524282/artifacts/16408206412) metadata verified unexpired.
- PR #76 proposes rendered dropdown background binding and runtime override/restoration coverage; fresh CI required. Issue #54 remains open; no new Windows screenshots or owner acceptance. Sprint 29 remains gated.

## Evidence update — 2026-12-15
- UI-03: PR #78 exact-head Windows CI #178 ([run](https://github.com/CodePhrex/DroidLab/actions/runs/49490150029)) passed for `7e2efa22a78421d7f60a7f488b8bfce8c2597ce0`, including WPF smoke checks and installer smoke test. [Release candidate](https://github.com/CodePhrex/DroidLab/actions/runs/49490150029/artifacts/16854808066) metadata verified unexpired.
- Subsequent selection string-format binding and regression assertion (`7b93c5ae89917410a872c538d07f6c8e58cb900a`, `8bbbcb2d1195ec53708e102d6ed9a10703b23d99`) require fresh exact-head CI. Branch protection read denied; merge not performed. Issue #54, actual Windows screenshots and owner acceptance remain outstanding. Sprint 29 remains gated.

- 2026-12-15: exact-head Windows CI #183 passed for `86eff9c364c941e06f9116d3043110a8046f4ada` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/49653408169)); installer and standalone artifact metadata verified. Subsequent item alignment fix and regression (`a60ad686`, `b42d5bc8`) require fresh CI. Main protection detail read returned 403; no merge or visual acceptance.

- 2026-12-16: Windows CI #186 passed for `60e55e983fc1184b032b48391876cec16dc95efb` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/49666316035)). Popup scroll policy and theme regression commits `a8c5ced8`, `fd255f7f` require fresh exact-head CI. Visual acceptance remains withheld; no new screenshots.

## Evidence update — 2026-12-17
- PR #79 merged at `79257aab952d0ebcf0162c54be77dfacb53a3a2f`; main [Windows CI #192](https://github.com/CodePhrex/DroidLab/actions/runs/49994448962) passed. [Release candidate](https://github.com/CodePhrex/DroidLab/actions/runs/49994448962/artifacts/17089175372) metadata verified unexpired.
- Editable dropdown padding binding and runtime regression proposed on this branch; fresh CI required. Issue #54 remains open; screenshots and owner acceptance outstanding. Sprint 29 remains gated.

- 2026-12-17: PR #80 merged at `8bf3cb0cf3b1d616574ff684c9d1587b776c7e39`; main CI #194 passed. PR #81 CI #195 passed for `1b40b4e99a2f484a0462bf50371456a46c904345` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50065762644)); artifacts verified unexpired. Subsequent Expander detail foreground binding and theme regression (`632eb6ff`, `66a54167`) require fresh exact-head CI. Protection read returned 403; no merge. Issue #54 and visual acceptance remain outstanding.

- 2026-12-17: PR #81 Windows CI #197 passed for `d1dcd66be5e2895d8447675a02ec7e1db983d45e` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50116189042)); installer and standalone artifact metadata verified unexpired. Subsequent rendered Expander header access-key recognition and regression (`ac3e380a`, `7252cc17`) require fresh exact-head CI. Branch protection read denied; no merge or visual acceptance.

- 2026-12-17: PR #81 CI #198 passed for `c5d0e8c047f651ae3ec2acce28989b58e0a38dbb` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50152921393)); artifact metadata verified unexpired. Header presentation bindings and format regression (`82db1631`, `db460a07`) await fresh CI. Branch protection read denied; issue #54 and visual acceptance remain open.

## Evidence update — 2026-12-17 (20:36 ET)
- PR #81 Windows CI #200 passed for `0a8fe6f5d5e44441880675476b1daecc77f2b256` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50185970019)); artifact metadata verified unexpired. Scrollbar surface border bindings in both orientations (`a3ef5878c1fd52daf8b860b2d4349a4daffc1605`) and runtime override/restoration assertions (`493a16f05f3691ffddc5c8235d2191c8f89a69ff`) require fresh exact-head CI. Issue #54 remains open; no screenshot or acceptance score established. Sprint 29 remains gated.

- 2026-12-18: main CI #204 passed at `b31b61320bef276154781e652aef916ed0dca88c`. Proposed theme-ink scrollbar grip contrast correction and rendered grip regression assertions; fresh Windows CI and actual screenshots required. Issue #54 remains open; no visual acceptance or scores.

- 2026-12-18: PR #82 Windows CI #205 passed for `7fea6a0655960891e07089c9de21470de71f7d78` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50233425049)); both artifact metadata records verified. Subsequent semantic scrollbar border brush and theme restoration assertions (`290e830c`, `63ea6b38`) require fresh CI. Full branch protection read denied; no merge or visual acceptance. Issue #54 remains open.

- 2026-12-18: PR #82 Windows CI #208 passed for `9053535a1e7b671cf6eefc5fe165e019e60017f9` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50241260682)); [release candidate](https://github.com/CodePhrex/DroidLab/actions/runs/50241260682/artifacts/17200889471) metadata verified. Full protection read returned 403; remote workstation offline. Subsequent visible default scrollbar border and regression commits `2783afda`, `4352e6f6` require fresh CI. Issue #54 remains open; screenshots and owner acceptance outstanding.

## Evidence update — 2026-12-18 05:38 ET
- PR #82 head `7a49a534c842bfb13e3dda1e36c6bf09f2deb531`: [Windows CI #211](https://github.com/CodePhrex/DroidLab/actions/runs/50258694331) passed all 18 steps; [release candidate](https://github.com/CodePhrex/DroidLab/actions/runs/50258694331/artifacts/17209761366) and standalone metadata verified unexpired.
- Subsequent Expander hover theme feedback and template-contract regression proposed; fresh exact-head CI required. Full branch protection read returned HTTP 403; remote workstation offline. No visual acceptance, screenshots or scores; issue #54 remains open.

## Evidence update — 2026-12-18 07:43 ET
- PR #82 Windows CI #214 passed all 18 steps for `4408e48db34a300bf95e545b4d793d0982dd4ef3` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50277944342)); both artifact metadata records verified unexpired. Full branch protection read returned HTTP 403; remote workstation offline; no merge.
- Dropdown selection clipping (`caef090a`) and rendered template regression (`bf93728f`) proposed to prevent long selection text overlapping the arrow. Fresh exact-head Windows CI required. Issue #54 remains open; actual screenshots, scores and owner acceptance outstanding.


## Evidence update — 2026-12-18 10:44 ET
- PR #82: Windows CI #217 passed for `b3ab9a27d4430991c7cb253f1be235a69460db53`; windows-build succeeded, 18 steps listed. Both artifacts unexpired at inspection.
- Editable ComboBox now collapses the full selection surface; runtime mode-switch assertions added. New exact-head CI pending verification.
- Main is protected; protection API returned HTTP 403. No merge or visual acceptance. Windows workstation offline; screenshots outstanding.

## Evidence update — 2026-12-18 12:39 ET
- PR #82 exact-head Windows CI #219 passed all 18 steps for `784e4cb5e6dc266e17488f02bfa27c5a11839484` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50330081056)); both artifact metadata records verified unexpired.
- Editable dropdown alignment bindings (`88308fe7`) and runtime override/restoration assertions (`4cc58ddc`) require fresh exact-head CI. Protection read returned 403; remote workstation offline. Issue #54 remains open; no screenshots, scores or visual acceptance. Sprint 29 gated.


## Evidence update — 2026-12-18 17:43 ET
- PR #82 prior head `ea6a73abd22107e632db602e0ba3cff27bd07c80`: Windows CI [#222](https://github.com/CodePhrex/DroidLab/actions/runs/50351801802) successful.
- Editable dropdown clipping added in `6f0856da7037725a1f1036ca8b35cea3b0b58d22`; runtime property assertion in `3216dc22ef5cd9afb45657cd0ab5ab7bc77b4114`. Fresh exact-head CI pending verification. Branch protection read returned 403; no merge. Actual screenshots and owner acceptance outstanding.

- 2026-12-18: exact-head Windows CI #224 passed for `7c6b1d2b383ba79c19bfc8734638cf104f08fe8f` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50404204035)); release and standalone artifact metadata verified. Editable dropdown selection theme brushes and regression (`4100178`, `8642fc3`) require fresh CI. Branch protection read returned 403; no merge, screenshots or visual acceptance.


## Evidence update — 2026-12-18 21:44 ET
- PR #82 prior head `72ffbfe` passed Windows CI #226 (18 successful steps); both release candidate and standalone artifact metadata verified unexpired. Main CI #204 passed.
- Shared text input selection now uses Accent/AccentInk resources (`892d3fc`); runtime selection and resource assertions added (`527df80`). Fresh exact-head CI pending; no visual acceptance claimed.
- Branch protection GET returned 403; workstation offline. Issue #54 and screenshot/owner acceptance gates remain open. Sprint 29 remains gated.

- 2026-12-18 23:37 ET: PR #82 CI #229 passed for `915922ba60d27b10974c56862c70a061e4178319` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50433490730)); both artifacts unexpired. Regression commit `60e47b675ea2f5e03ade30d0d4d5fb0e5d2f6812` now replaces Accent and AccentInk during live theme switching; fresh exact-head CI required. Protection read denied (403), workstation offline, issue #54 and visual acceptance outstanding. No new screenshot evidence.


## Evidence update — 2026-12-19
- PR #82 exact-head Windows CI #230 passed for `6e7ea0106120b46d5dede542b2a9b9655e0d19a4` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50444374654)). Release candidate and standalone artifact metadata verified unexpired.
- Dropdown chevron now rotates when open; runtime smoke checks cover open/closed state in the theme loop. Fresh CI required. Branch protection read returned 403; no merge. Issue #54, actual screenshots, reference approvals and owner acceptance remain outstanding. Sprint 29 gated.

- 2026-12-20 (02:44 ET): PR #82 prior head `f9f03fd94173b1d9c9b5f1d0f76c37854b3f1173` passed Windows CI #233 ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50450390523)). Horizontal scrollbar minimum height and orientation regression added (`5c705f88`, `787916a5`); fresh exact-head CI required. Full protection read denied; no merge, screenshots or owner acceptance. Sprint 29 remains gated.

- 2026-12-20 04:39 ET: CI #236 passed for `6450c233490eb4a501a8551059190897f962fa13` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50598022919)); artifacts unexpired. Dropdown item stretch/center defaults and theme regression added (`707881b7`, `163d27b6`); fresh exact-head CI required. Protection read 403; Windows workstation offline. Issue #54 remains open; no visual acceptance or scores.

- 2026-12-20 11:36 ET: PR #82 Windows CI #240 passed all 18 steps for `4f784a97aa93def2f4bc3fa46d8102a114db3d29` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50645584176)); installer and standalone artifact metadata verified. Combined selected/highlighted dropdown indicator contrast fix (`a8af904e`) and template-state regression (`0c63e834`) require fresh CI. Protection details returned HTTP 403; no merge. Actual Windows screenshots and owner acceptance remain outstanding; no scores assigned.

- 2026-12-20 13:44 ET: Windows CI #243 passed all 18 steps for `c9f5edc58a62066ba92333434253f6f2ef3f972e` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50657825814)), confirming recovery from CS0104. Installer and standalone artifact metadata verified unexpired. Dropdown row minimum height and theme regression (`8da299b0`, `e214e3c6`) require fresh exact-head CI. Branch protection read denied (403); rulesets empty, alternate rules endpoint rejected (400). No merge or visual acceptance; issue #54 remains open.

## Evidence update — 2026-12-21 (12:39 ET)
- PR #82 exact-head Windows CI #253 passed for `14084d789d3ae6c9c64d81eb762d61d00ef1a697` ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50848993238)); installer and standalone artifact metadata verified unexpired. Track surface pixel alignment and runtime regression (`e57965469d9f3c999de05c3af61d3d6789f862ee`, `05131c75d93b6dbf17ba29bd3b24774eec7607d0`) require fresh exact-head CI. Full branch protection read returned 403; no merge. Issue #54 remains open; no screenshots or scores established. Sprint 29 remains gated.


## Evidence update — 2026-12-21 19:37 ET
- PR #83 merged at `4c017466298d0486ac78a470db057e0a3bc38cf4` after exact-head Windows CI #256 passed ([run](https://github.com/CodePhrex/DroidLab/actions/runs/50904958022)); installer and standalone metadata verified unexpired. PR #84 proposes compact navigation action feedback and theme regression. Fresh CI required. Issue #54 remains open; screenshots, scores and owner acceptance outstanding. Sprint 29 remains gated.

## Evidence update — 2026-12-22 06:43 ET
- PR #84 merged at `a1eb727a12b511ac76f3b88b867cb74d3a9cde01` after exact-head Windows CI #263 passed ([run](https://github.com/CodePhrex/DroidLab/actions/runs/51036550766)). PR #85 adds single-tab-stop workspace navigation and a runtime policy assertion; fresh CI required. Issue #54 remains open; actual screenshots and owner acceptance outstanding. Sprint 29 remains gated.

## Evidence update — 2026-12-23 11:40 ET
- PR #85 merged at `718926d0d3cea9cff9ec037efea90621ba3659b6`; main Windows CI #267 passed. PR #86 prior head `0b984aa186e82b8bcf9a0ea8228fed12f57a1c02` passed [Windows CI #268](https://github.com/CodePhrex/DroidLab/actions/runs/51323865288); artifacts verified unexpired. Rendered Expander toggle alignment and runtime regression commits `a5eb0b26`, `0c256214`, `a310778f` require fresh exact-head CI. Full branch protection read returned 403; no merge. Workstation offline; no screenshots, scores or visual acceptance. Issue #54 remains open; Sprint 29 gated.


- 2026-12-25 13:41 ET: PR #86 prior head `bab879dcd858f25678fa80f90258d2cf7a32fc4b` passed Windows CI #275 (run 51695321503); both artifact metadata records unexpired. Rendered Expander header padding binding (`8f121f73`) and both-theme override/restoration regression (`408c1435`) added; fresh exact-head CI required. Branch protection details unavailable; remote workstation offline. Issue #54 and visual acceptance remain open.

- 2026-12-25 15:43 ET: PR #86 prior head `85b70a262b76d9dfaad4bbb1921efad420436311` passed Windows CI #277 (run 51830972678). Header toggle border brush propagation and both-theme regression added (`5a3bfb49`, `4bf35f95c`); fresh exact-head CI required. No visual acceptance; issue #54 open, workstation offline, branch protection requirements unverified.


## Evidence update — 2026-12-29 09:43 ET
- PR #86 merged at `cc7a7b2112fda61639eae6ee28a3e317ee32983b` after exact-head Windows CI #278 passed. PR #87 binds the visible Expander header border and adds both-theme override/restoration checks (`a6b5b8f8`, `b9176239`); fresh CI required. Issue #54 remains open; workstation offline, screenshots and owner acceptance outstanding. Sprint 29 remains gated.


- 2026-12-30 01:42 ET: PR #87 prior head `a7490427035235741593d600b352c3cb648ef4a1` passed Windows CI #282, all 18 steps; both artifacts unexpired. Expander rendered border thickness propagation (`8611690e`) and runtime override/restoration assertions (`33426c78`) added; fresh exact-head CI required. Protection read HTTP 403; alternate rules endpoint unsupported. Issue #54 and visual acceptance remain open.


- 2026-12-30 21:45 ET: PR #87 exact-head Windows CI #286 passed all 18 steps for `5c7ae5e7c25e6a817034d2b8b6d8192f6e7d8109` (run 52845487311); both artifacts unexpired. Header overflow clipping and both-theme template regression (`98311367`, `6c7c2e67`) require fresh exact-head CI. Protection read HTTP 403; rulesets list empty, workstation offline. Issue #54 and visual acceptance remain open; no screenshots or scores.


- 2026-12-31 23:44 ET: PR #87 prior head `e122258ee02e96b3b1a2e5b03f3da96deecb033b` passed Windows CI #289 (18 steps); both artifacts unexpired. Expander header fractional-DPI layout rounding (`4be6d7e`) and both-theme regression (`c7da75b`) added; fresh exact-head CI required. Full protection read returned 403; workstation offline. Issue #54 remains open; no visual acceptance or screenshots.

- 2027-01-02 07:35 ET: PR #87 prior head `7bf4718d807f77dd4732a7a25e44cf617673f246` passed Windows CI #292 (18 steps); both artifact metadata records unexpired. Dropdown popup pixel alignment (`2244fd79`) and both-theme smoke assertion (`4921ceb6`) added; fresh exact-head CI required. Full protection read HTTP 403; workstation offline. Issue #54 and visual acceptance remain open.
