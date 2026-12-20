<!-- STACK DESIGN SNAPSHOT — vendored from github.com/IngPleb/design-language
     version 4.13.0, commit 5b56a10, synced 2026-12-19. READ-ONLY: never edit this file;
     change Stack upstream and re-run scripts/sync-design.sh from the design-language repo.

     SCOPE: sufficient for small edits, restyles, and additions to existing screens.
     NOT sufficient for new screens, new apps, landing pages, or big visual reworks —
     for those, use the canonical clone: read src/stack/* and inspect the preview site
     or its screenshots/sections/ captures (see the stack-design skill). The preview
     site is the golden base — every rendered screen is owner-approved, definitive
     direction. Never guess a treatment the site already answers; find the specimen
     and copy real code.

     Freshness: if ~/code/design-language exists, compare the commit above against
     `git -C ~/code/design-language log -1 --format=%h` and re-sync when it differs.
     If you cannot check, proceed but state the snapshot date in your handoff.
     Product-local deltas live in workspace_design.md, which wins locally. -->

---
version: 4.13.0
name: Stack
owner: Staxzs
description: "Stack is the Staxzs house design language — one language for SaaS dashboards, portfolio sites, cinematic marketing pages, and FiveM interfaces that float over a live game render. Stack began with Linear's restraint — a graphite surface ladder (#08090b canvas through #20242c surface-4, near-neutral with a barely-cold tint), hairline borders, one default glacier-blue accent (#4e7ef5) spent like money — and Vercel's white system founded its light register (#fafafa canvas, white cards, ink CTAs). Those are compatible foundations, not permanent boundaries: agents may continue to learn from them when the result is adapted through Stack's own material, hierarchy, and composition laws. Duration chooses the opaque ground: canvas-led Graphite serves presentation and short visits; prolonged reading, editing, and repeated operation begin on surface-1 and route quiet structure to surface-2, functional visibility to surface-3, and the highest opaque layer to surface-4. The primary material ladder is Graphite, Basalt, Slate, Frost, and optional Clear: Basalt is the bezeled command material; Clear spends the blur contract only when legal. FiveM release customization is an owner-declared, post-design capability: resources are always built and approved with Stack's default material tint, accent, and semantic colors before any settings are added to expose them. Inter carries all text; JetBrains Mono carries the technical layer; Raleway is the display face for brand/marketing moments (it may own a landing page's headings; UI text stays Inter). Controls carry explicit heights: 44px marketing pill, 36px product default, 32px compact and game sheets. Lit edges are licensed by register, role, density, and confusability: command surfaces machine their jumps with rims; small ambient panels spend edge light only on pressables, the chosen sibling, badges, and clearly informational cards that cannot be mistaken for controls; dense ambient sheets may rim section-level groups when actions remain unmistakable."

colors:
  canvas: "#08090b"
  surface-1: "#0e1014"
  surface-2: "#13151b"
  surface-2-bright: "#14171d"
  surface-3: "#191c23"
  surface-4: "#20242c"
  hairline: "rgba(255,255,255,0.07)"
  hairline-strong: "rgba(255,255,255,0.13)"
  hairline-faint: "rgba(255,255,255,0.04)"
  ink: "#f4f6f9"
  ink-muted: "#b4bcc8"
  ink-subtle: "#87909d"
  ink-faint: "#5b6471"
  accent-300: "#9ab8ff"
  accent-400: "#719aff"
  accent: "#4e7ef5"
  accent-600: "#3b63d4"
  accent-700: "#2c49a3"
  on-accent: "#08090b"
  accent-soft: "rgba(78,126,245,0.14)"
  focus-ring: "rgba(78,126,245,0.55)"
  success: "#41c98a"
  warning: "#f2a33c"
  danger: "#ef5f6b"
  danger-soft: "rgba(239,95,107,0.14)"
  glass-veil: "rgba(16,16,18,0.62)"
  glass-panel: "rgba(13,13,15,0.86)"
  glass-smoke: "rgba(6,7,9,0.55)"
  glass-clear: "rgba(15,16,18,0.46)"       # Clear material fill — legal only when its element owns an outermost data-blur region
  glass-clear-edge: "rgba(255,255,255,0.14)"
  glass-edge: "rgba(255,255,255,0.10)"
  glass-highlight: "rgba(255,255,255,0.09)"
  scrim: "rgba(2,3,5,0.45)"
  light-canvas: "#fafafa"
  light-card: "#ffffff"
  light-soft: "#f5f5f5"
  light-ink: "#171717"
  light-body: "#4d4d4d"
  light-mute: "#888888"
  light-hairline: "#ebebeb"

typography:
  display-xl:
    fontFamily: Inter
    fontSize: 56–72px
    fontWeight: 600
    lineHeight: 1.05
    letterSpacing: -0.035em
  display:
    fontFamily: Inter
    fontSize: 40px
    fontWeight: 600
    lineHeight: 1.1
    letterSpacing: -0.03em
  headline:
    fontFamily: Inter
    fontSize: 22px
    fontWeight: 600
    lineHeight: 1.25
    letterSpacing: -0.015em
  title:
    fontFamily: Inter
    fontSize: 16px
    fontWeight: 600
    lineHeight: 1.4
    letterSpacing: -0.01em
  body:
    fontFamily: Inter
    fontSize: 15px
    fontWeight: 400
    lineHeight: 1.6
  body-sm:
    fontFamily: Inter
    fontSize: 13.5px
    fontWeight: 400
    lineHeight: 1.55
  caption:
    fontFamily: Inter
    fontSize: 12px
    fontWeight: 500
    lineHeight: 1.4
  eyebrow:
    fontFamily: JetBrains Mono
    fontSize: 12px
    fontWeight: 500
    lineHeight: 1.4
    letterSpacing: 0.14em
  mono:
    fontFamily: JetBrains Mono
    fontSize: 13px
    fontWeight: 400
    lineHeight: 1.5
  display-alt:
    fontFamily: Raleway
    note: "the display face for brand/marketing moments — on a landing page it may own ALL display type (h1 + section h2s,
      weight 600, letter-spacing -0.02em); body stays Inter, and inside embedded product mockups everything reverts to Inter"

rounded:
  xs: 6px   # checkboxes, kbd capsules, chips
  sm: 8px   # menu rows, nested tags
  md: 10px  # buttons, inputs, slots, segmented
  lg: 14px  # cards, panels, menus
  xl: 18px  # stages, HUD panels, modals
  pill: 9999px # marketing CTAs and badges only — never inside product UI

spacing:
  s1: 4px
  s2: 8px
  s3: 12px
  s4: 16px
  s5: 24px
  s6: 32px
  s7: 48px
  s8: 64px
  chapter: 140px
  container: 1180px

motion:
  control:
    duration: 140ms
    travel: 1px
    law: "action must answer: user-operated controls respond immediately, remain interruptible, and never borrow landing-page travel"
  product:
    cssFallbackDuration: 220ms
    travel: 12px
    law: "spring-driven where supported; 220ms is the CSS fallback, not a universal duration. Movement must explain
      continuity, origin, destination, hierarchy, or state, retarget from the visible presentation, and remain interruptible."
  kinetic:
    discrete: "small state changes and ordinary control feedback; short, controlled, normally no bounce"
    physical: "spatial surfaces and directly manipulated objects; physics spring where velocity handoff matters"
    inertial: "drag, swipe, scrub, and scroll behavior that continues from momentum supplied by the person"
  editorial:
    duration: 480ms
    travel: 32px
    law: "expressive motion is encouraged when it creates exceptional product storytelling, rhythm, atmosphere, technical character, or delight"
  scroll:
    law: "scroll may be smoothed, intercepted, pinned, or remapped; every meaningful input must still produce visible or proportional progress, with no timer gate"
  reduced:
    law: "alternate modes preserve hierarchy and meaning: collapse surplus travel, replace translucent materials with denser Stack equivalents, and strengthen contrast without weakening the default mode"

components:
  button-primary:
    backgroundColor: "#f0f2f6"   # ink — on dark, white is the conversion color (Linear/Vercel/shadcn)
    textColor: "#0b0c0f"
    rounded: "{rounded.md}"
    padding: 9px 14px
    shadow: "0 1px 2px rgba(0,0,0,.35) only — the tiny ink-button drop"
    hover: "#ffffff"
    pressed: "#d9dee6 + translateY(1px)"
  button-accent:
    backgroundColor: "{colors.accent}"
    textColor: "{colors.on-accent}"
    rounded: "{rounded.md}"
    shadow: "none — color already supplies hierarchy"
    note: the single colored action a screen is allowed (HUD confirm, "Use")
    hover: "{colors.accent-400}"
    pressed: "{colors.accent-600}"
  button-secondary:
    backgroundColor: "{colors.surface-2}"
    borderColor: "{colors.hairline}"
    textColor: "{colors.ink}"
    rounded: "{rounded.md}"
    extra: "inset top edge-light, no outer drop unless it is a detached menu/toast"
  button-ghost:
    backgroundColor: "rgba(255,255,255,0.04)"  # faint body — present at rest, never invisible
    textColor: "{colors.ink-muted}"
    hover: "rgba(255,255,255,0.08)"
    glassNote: "BANNED on glass materials — auto-hardens to the milled body (.btn-glass) so it can't vanish over a live scene"
  button-danger:
    backgroundColor: "{colors.danger-soft}"
    borderColor: "rgba(239,95,107,0.30)"
    textColor: "{colors.danger}"
  control-heights:
    pill: 44px          # marketing CTAs
    default: 36px       # .btn — web/product (--ctl-md)
    compact: 32px       # .btn-sm — compact + game sheets (--ctl-sm); matches icon-glass keys and glass fields
    law: "one control height per row, in practice per sheet; heights are explicit, never derived from padding + line-height"
  button-glass:
    role: "text actions on AMBIENT glass panels (ATMs, prompts, pickers — surfaces the player uses while half in the world);
      command takeovers keep solid ink/accent primaries. The milled-key recipe at text scale: tint carries rank, not luminance."
    neutral: "rgba(255,255,255,0.08) body · rgba(255,255,255,0.26) border · ink text"
    accent: ".btn-glass-accent — rgba(0,0,0,0.2) floor + rgba(78,126,245,0.26) field · rgba(78,126,245,0.6) border · {colors.accent-300} text (the panel's one primary; measured ≥5:1)"
    danger: ".btn-glass-danger — rgba(0,0,0,0.24) floor + {colors.danger-soft} field · rgba(239,95,107,0.32) border · {colors.danger} text (measured ≈4.8:1)"
    floorNote: "tinted commit actions carry the dark legibility floor (the danger icon key's move) — bare tinted fields drift with the scene and sat under AA; do not thin the floors"
    lift: "bezel + contact ({--btn-lift-glass-strong}); whisper on Frost/Clear ({--btn-lift-glass-quiet}); press collapses to bezel"
  button-pill:
    rounded: "{rounded.pill}"
    height: 44px
    padding: 0 22px
    scale: marketing only — hero CTA pairs (ink pill + lifted dark secondary pill); never mixed with app-radius buttons
  icon-glass:
    role: icon-only action keys on glass panes (Use / Give / Drop rails, close, filter, sort)
    decided: MILLED KEY — the shipped default. A present body (8% white) + a 1px machined
      bezel (inset top-light over inset base-shadow) so the key reads as a raised, pressable
      object from its OWN geometry on every material — weight and clickability that don't
      depend on a surface ladder the gameplay behind it can't supply.
    backgroundColor: "rgba(255,255,255,0.08)"
    borderColor: "rgba(255,255,255,0.26)"
    bezel: "{--btn-glass-bezel}"   # inset top-light + base-shadow; the default control bevel
    shadow: "density-scaled contact — --btn-lift-glass-strong on Slate/Basalt/Graphite,
      --btn-lift-glass-quiet (a whisper) on Clear/Frost; pulled hard-negative so it tucks
      under as contact, never blooms into a card halo"
    is-accent: "{colors.accent-soft} body + accent border — one per view (the primary action)"
    is-danger: "{colors.danger-soft} body + red icon; on Clear/Frost a thin dark legibility
      floor under the tint keeps the red glyph ≥AA over the brightest scene (measured)"
    pressed: "translateY(1px) + the lift collapses (key settles); bezel stays"
    alt: ".icon-glass.is-flat — the pre-bezel FLAT key, a faithful copy of the original
      (transparent-ish body, hairline, inset edge-light only, bare 1px press, no lift). RETAINED,
      not deprecated. Use it (a) when restraint is genuinely warranted — a HUD where the world
      must dominate and chrome should recede — or (b) as the control arm when running an A/B test
      where two screenshots are shown side by side to people. Default is the milled key."
  input:
    backgroundColor: "{colors.canvas}"
    borderColor: "{colors.hairline}"
    rounded: "{rounded.md}"
    height: 40px
    shadow: none — recessed by tone (one step darker than the card), Linear-flat
    hover: border "{colors.hairline-strong}"
    focus: accent border (65%) + 3px soft accent halo
    materialRule: "Graphite and other opaque sheets keep the structural hairline. On Basalt, Slate, Frost, and Clear, the
      field defaults to a borderless translucent-black recess with quiet contact depth; no decorative perimeter ring."
    depthRing: ".input.has-depth-ring is an optional directional perimeter enhancement for a genuinely emphasized field.
      It is not a focus treatment and never replaces the mandatory accent focus halo."
  reactive-modifier:
    class: .m-reactive (R primitive; opt-in, hoverable glass only)
    effect: faint 150px light pool follows cursor (--mx/--my) + 1px rim brightens toward cursor (--ring conic)
    cost: two CSS vars on mousemove, no blur — CEF-safe
  menu:
    backgroundColor: "{colors.surface-3} on canvas-led Graphite; {colors.surface-4} when a workfield-led composition already uses surface-3 for its functional plane"
    rounded: "{rounded.md}"
    elevation: floating
  badge:
    rounded: "{rounded.pill}"
    padding: 2.5px 9px
    fontSize: 11.5px
  keycap:
    quiet: ".kbd — integrated 19px-min physical-key badge for Graphite, repeated menus, footer help, and small informational shortcuts"
    prominent: ".kbd.kbd-prominent — compact 48×22px hybrid shortcut object for a command the person should notice and learn;
      directional rim + bezel + contact shadow, no local blur"
    law: "Material sets the default and role may escalate it: Graphite and low-salience information prefer quiet; a
      conspicuous shortcut instruction may use prominent on any material. The prominent recipe is deliberately smaller than
      the 58×26px laboratory arm."
  card:
    backgroundColor: "{colors.surface-1}"
    borderColor: "{colors.hairline}"
    rounded: "{rounded.lg}"
    extra: inset top edge-light, no drop shadow by default
  hud-veil:
    backgroundColor: "{colors.glass-veil}"
    borderColor: "{colors.glass-edge}"
    shadow: edge highlight + faint vignette + floating stack
  hud-panel:
    backgroundColor: "{colors.glass-panel}"
    borderColor: "{colors.glass-edge}"
    use: text-heavy floats over gameplay (inventory, dialogs)
  inventory-slot:
    model: TILES (default) — lifted flat cards; rgba(255,255,255,0.04) fill, strong hairline, r-md, hover lift 1px
    elevation: filled slots carry the level-2 floating stack; empty slots stay flat
    selected: 1px accent border + accent-soft wash + floating stack, no glow
    empty: rgba(255,255,255,0.015) fill, faint hairline
    note: "the recessed WELLS alt-model was retired with the seamless-inventory study; tiles won"
  action-link:
    anatomy: 32px circular icon container + 14px/500 label beside it
    tones: ink (white circle, dark icon — one per view, same budget as primary) · surface (quiet default)
    use: section CTAs, card footers, empty states on web surfaces — not dense product UI or HUDs
  segmented:
    decided: INK FILL — flat 3% container with hairline; the active tab is a small primary button (btn-ink fill,
      dark label, 1px drop). Selection reads instantly over bright gameplay; white = the current truth.
  skeleton:
    class: .sk (+ .sk-caption / .sk-title / .sk-circle / .sk-chip / .sk-ctl / .sk-rect)
    fill: "{colors.surface-2} on Graphite; on glass a translucent white wash that strengthens as the fill drops
      (basalt 6% → clear 10%) — an opaque bar punches a hole through the sheet"
    motion: "one shared PULSE, all bars in phase (opacity 0.55→1, 1.2s alternate). The traveling gradient sweep/shimmer
      is banned — it is the loading-template tell and spends the traveling-shine budget inside working UI"
    static: ".is-static is the solid arm; prefers-reduced-motion collapses the pulse to the same solid read"
    law: "a skeleton mirrors the layout it replaces — text bars at text heights, controls at explicit control heights —
      and stands in for CONTENT only; a busy control disables and labels itself. Never a lone spinner."
  popover:
    class: .pop
    graphite: "{colors.surface-3} + strong hairline + Level-2 floating stack by default; {colors.surface-4} when a
      workfield-led composition already uses surface-3 for its functional plane and the detached float needs one further step"
    glass: "{colors.glass-panel} + {colors.glass-edge} — PANEL; in the canonical in-place picker it stays blur-free because
      it is a descendant of the sheet's blur owner. A portaled Panel outside that ancestor may own data-blur."
    anatomy: "5px pad, r-md shell, r-sm rows; mono group headers; recessed type-ahead field for long lists
      (canvas on Graphite, {--jump-field} on glass)"
  select:
    trigger: the .input recipe + chevron; open borrows the focus ring so open and focused are one vocabulary
    option: "32px rows; selected = ink text + accent-300 check (tint marks the truth, the row stays quiet); mono
      right-aligned meta (latency, counts) at ink-subtle; disabled rests at ink-faint and refuses the hover wash"
  date-picker:
    class: .pop.cal
    anatomy: "title + quiet 26px nav keys; mono uppercase tracked weekday row (taxonomy ≠ content); 7-wide grid of
      32px day keys at r-xs"
    selected: "the panel's accent spend — accent-soft wash + accent line + accent-300 numeral (inventory-selected
      pattern). Solid accent under a white numeral is refused: 12.5px white on accent misses AA (documented debt)"
    today: quiet inset hairline-strong ring; neighbor-month days rest at ink-faint
  time-picker:
    class: .pop.timelist
    decided: a narrow mono listbox at sensible steps — times are technical values, so the whole list speaks mono
  color-picker:
    class: .pop.cp
    default: "PRESET grid — a project defines its legal colors and the picker offers exactly those; the chosen swatch
      wears an INK ring (white is the current truth; a colored ring on a colored chip would lie)"
    custom: "licensed extension for genuinely free color (liveries, label palettes): SV field + hue track are sunken
      wells (the receives semantic) whose gradients are the control's DATA, not decoration; hex is mono; live preview well"
  stepper:
    class: .stepper
    anatomy: the input recipe with two flat keys machined off by vertical hairlines; mono value; explicit 36/32px heights
  radio:
    class: .radiorow / .radio
    decided: mirrors the checkbox exactly — same 16px control, same accent commit, a dot instead of a check
  file-well:
    class: .file-well
    decided: "the drop target OWNS the sunken receives semantic: recessed fill (canvas on Graphite, {--jump-recess} on
      glass) and the system's single licensed dashed hairline (a drop affordance, not decoration); drag-over spends the
      accent as the commit signal"
  picker-note: "These are the DEFAULT looks — native Chromium selects, calendars, and color wells never ship on a Stack
    surface. An agent may restyle any picker to fit a specific project provided the laws hold: material decides the
    popover (surface-3/surface-4 vs Panel), fields recess into their sheet, selection spends the accent once, control heights stay
    explicit, and loading pulses instead of shimmering."
---

## How an agent uses this repo

<a id="stack-authority-study-001"></a>
**`STACK-AUTHORITY-STUDY-001` — Search routes evidence; study establishes authority.**

**The preview is one site with two authority modes.** The default **Language** view (`npm run dev`, port 4641) carries the
owner-approved foundations and Applied baselines: the golden base, not a gallery of options. The linked **Library** view
(`/?view=library`) is a searchable mixed-maturity index; every item carries lifecycle and proof badges, and candidates are
prototype inputs rather than silent shipping authority. This file is the written guide to both. Search locates the right door,
but it never replaces reading this contract, seeing the relevant chapter, or opening the real source. In short: **search never
replaces contract, preview, Applied, and source study.** **Never guess.** If a
settled treatment exists, copy its real code. Extensions build on the foundation; they do not erode it.

<a id="stack-composition-open-001"></a>
**`STACK-COMPOSITION-OPEN-001` — Keep the foundation; compose a task-shaped experience.** When Stack is selected, its
established materials, typography, colors, tokens, geometry, controls, accent economy and treatment contracts are the starting
grammar. Use the settled answer when it satisfies the job. Composition is not closed: a specimen is a worked answer to its own
task, not a template for yours, and designers remain free to invent structure, story, assets, motion, responsive transformation
and new compatible treatments. Extend the grammar when the product has a real need Stack does not answer. Change a foundational
answer only for a structural product need: name the unmet need, explain why the existing answer fails, record the scoped
deviation, and prove that the resulting system remains coherent. Novelty, preference, or the mere ability to deviate is not a
reason. Runtime, accessibility, input and FiveM/CEF safety laws remain non-negotiable. Official Stack canon remains stricter and
accepts a new treatment only through its library proof lifecycle.

**Validated exemplars are evidence, not universal recipes.** Canonical status proves that a surface is approved for the job
it solves. It does not license copying its page topology at every crossroads. Before borrowing a specimen, name the element
or interaction role that matches the new task and what treatment is being reused. Copy page topology only when the underlying
user, task, information model, and consequence structure genuinely match. Otherwise build a new composition from settled
Stack vocabulary and run an anti-cloning check: if the hierarchy can be explained only by naming the specimen it resembles,
the composition has not yet been shaped for its own product.

**Greenfield / big-tier brief gate.** Visual work starts only after the accepted brief establishes: the primary user and
physical/use context; primary outcome and action; critical journey, risk states, and failure cost; truthful content and
realistic data ranges; available assets and claims; runtime, input, and responsive constraints; success evidence; and at
least one anti-goal. The user need not invoke a companion skill or fill a template when the supplied brief already answers
these. If material fields are missing, resolve them with the user or use an accepted UX-shaping workflow before composing.
Polishing an unproven task model is not Stack-complete.

**Stack with Impeccable.** Stack supplies the foundation: non-negotiable platform/runtime/accessibility laws plus its established
materials, typography, colors, tokens, geometry, controls, accent economy and treatment contracts. Impeccable is the primary
creative author and owns story, persuasion, information architecture, art direction, composition, imagery, components, assets,
motion, responsive transformation and the creative wager. It builds on Stack rather than redesigning the base by default. It may
create new compatible treatments whenever the product needs them. A foundational deviation requires a structural product need,
an explanation of why Stack's existing answer is insufficient, a scoped record in the product overlay, and proof that the whole
result remains coherent. This burden protects identity without turning Stack specimens into page templates or limiting creative
concepts.

Work at the right depth:

- **Small-to-medium edits** (restyle a control, tweak a component, add a piece to an existing surface): this file plus the
  surrounding project code carries you — but stay grounded in the site: when touching a pattern, look at the specimen that
  answers it (live or in `screenshots/sections/`) rather than guessing a treatment.
- **Big overhauls / greenfield builds**: this file alone is NOT enough. Read it in full — a register route or summary never
  replaces the contract — then go into the site's source and understand the register
  you are building in before designing. Copy real code, not descriptions: `tokens.css` (values), `stack.css` (recipes, heavily
  commented), `ui.jsx` (visual proof helpers: Button, Segmented, Badge, cursorLightHandlers, useEdgeTravel), `sections/` (complete
  worked surfaces). Re-open the active register laws and matched source immediately before composition, delegation, and final
  judgment so long runs do not rely on compacted memory. For FiveM / game work, reading the Applied chapter
  (`sections/GameSamples.jsx`) directly is required context, not optional. Significant new screens, compound interactions,
   landings, and meaningful motion systems run general component sourcing early enough to influence the concept. Search 21st.dev,
   Motion and Stack Components first; then broader visual/motion catalogues; then specialist libraries or original construction.
   Stack Scout is optional and searches Stack's own library rather than gating external discovery.
- **One significant-work record.** After the brief is accepted, create or resume `.stack/tasks/{task-id}.json` with
  `node scripts/stack-task.mjs`. Its repository-relative root keeps it portable across clones. The schema-backed record carries
  the task, Stack commit, study conclusion, optional relevant catalog IDs, studied sources, dimensional gaps, motion purpose,
  provenance, implementation decision, evidence, and judge verdict. Generate audience views
  from that one record instead of rewriting separate hunt, builder, and judge capsules. It is project coordination state, not
  design authority: it never replaces this file, the preview, real source, runtime proof, or independent judgment. Small-tier
  work does not create a record. A study conclusion may be `matched-baseline`, `vocabulary-only`, or `no-relevant-specimen`;
  zero matches are legal and must never force a borrowed topology.
- **Registers map to evidence by role.** Product app → `sections/ReleaseGate.jsx` + `release-gate.css` (the `.ro-*` product)
  as a validated operational-product exemplar, never a universal app topology.
  **FiveM / game overlay → start in `sections/GameSamples.jsx` (Applied / `#ingame`) and survey the chapter before picking a
  specimen.** The Applied chapter is authorized visual/composition work — the register's baseline library, not a shortlist of two
  flagships and not a study session. Scan its section heads and match your job: Basalt dissection + bevel discipline,
  composition law, garage fleet, faction command, ambient actions + density, the ATM (controls on glass), the interaction
  menu, vehicle control, the daylight toast, the inventory / radio / edge specimens, the clothing-store composite, and the
  Graphite settings takeover. Copy the specimen whose job matches yours, while reading its proof badge: many compound entrances
  remain static motion baselines rather than final choreography. SaaS landing → `sections/WatchdogLanding.jsx` +
  `watchdog.css` as the minimum acceptable Stack floor: below it fails, matching it is acceptable, surpassing it is the goal;
  it is not a top-1% ceiling or default anatomy. All marketing work studies the Motion chapter. Cinematic/product-reveal or
  explicitly scroll-narrative work additionally studies the standalone `stack-robotics/` project and
  **`landing-robots.md`**. Do not load Robotics merely because a page should feel impressive.
- **Canonical CSS route index.** The full-file read remains required for big tier; this index prevents landing in an adjacent
  recipe by accident. Materials and blur → `.m-*`, `.jump`, `[data-blur]`; ordinary controls → `.btn`, `.input`, `.seg`,
  `.switch`; glass controls → `.btn-glass`, `.icon-glass`; pickers/loading → `.pop`, `.picker-*`, `.sk`; motion/sourcing →
  `.motion-*` plus `motion.js`; FiveM worked surfaces → the component-named blocks in `stack.css`; product → `.ro-*` in
  `release-gate.css`; SaaS marketing → `.wd-*` in `watchdog.css`. Search the named selector, then read its complete surrounding
  comment block and the matched JSX—never copy a lone declaration.
- **Source precedence.** When sources disagree: this file → `stack.manifest.json` (machine-readable register status and
  retired doctrine) → the canonical source files it names → `handover.md` → git history. `handover.md` is the research
  journal — read it when the reasoning behind a law matters; it is historical evidence and never overrides this file. After
  changing doctrine, tokens, versions, or canonical paths, run `npm run check:canon` — it pins this file, `tokens.css`, and
  the vendored copies to one version and rejects retired phrasing.

## Overview

Stack is the house design language: one system that has to hold up on a marketing page, in a SaaS dashboard, and floating above a
live GTA V render inside FiveM's CEF. It resolves that range with a strict layering of roles:

- **Linear is the foundation.** Stack began with Linear's graphite restraint, hairline hierarchy, tight display type, and scarce
  accent. Agents may keep taking inspiration from Linear where it solves a real problem; the pattern becomes Stack when it is
  adapted through this contract rather than copied as a finished composition.
- **Glass is a modifier, not the language.** Flat opaque cards on pages; neutral translucent panes by default for things that float
  over the game. Glassmorphism is what the language wears over a live render, never the default card chrome.
- **Built to float.** FiveM is the first customer. Depth comes from stacked shadows + a 1px top edge-light; a scrim under full-screen
  takeovers buys contrast so glass can stay translucent.
- **Vercel founded the light register.** Its soft canvas, white-card ladder, ink actions, and shadow restraint are compatible
  source material for Stack's web surfaces. They are a reliable starting point, not a ceiling on how the register may evolve.

These foundations are acknowledged on purpose. Stack is not required to look frozen at one moment in either product's history,
and it is not prohibited from learning from them again. Inspiration is welcome when it survives Stack's own tests: one accent,
material appropriate to the environment, explicit hierarchy, restrained depth, and a composition that fits the task at hand.

### The base-color decision (navy vs. charcoal)

The v1.x navy base (`#070a10` / `#0c1118`) was retired as the surface family. Reasoning: a blue surface plus a blue accent are two
blues competing, and over warm game light (sunsets, neon) a blue-tinted panel can clash. Pure Linear charcoal (`#010102`) was also
rejected: it is so crushed that over a dark scrim the UI melts into the game instead of floating above it. The base is **graphite**
(`#08090b` → `#20242c`): near-neutral with a barely-cold tint. Surface-4 is the correctly scaled high opaque rung: it closes some
of the long-session brightness gap toward Atom / One Dark Pro while remaining darker and more neutral than its `#282c34` editor
field. The glass family originally kept a subtle blue-leaning tint on top
of that ("float is cold"), but the fixed cold cast read synthetic over warm scenes and was retired along with the temperature
switch (see "No temperature switch" below): today **ground and glass are neutral by default** — the world behind supplies the
temperature, and identity lives in the accent discipline, the material behavior, and the machining. The optional release
customization capability later in this contract does not change that starting point.

### The inset-shadow verdict

The broad TGN inset (`inset 0 0 3vh 1vh rgba(0,0,0,.2)`) is **not** a card default — on ordinary cards it makes every surface read
as a hole, and a floating language can't be built from sunken boxes. It survives in exactly two places:

1. **Glass vignette** — on glass-over-gameplay at roughly a third of the strength (`inset 0 0 48px rgba(0,0,0,.16)`), darkening the
   rim so the pane reads as cut glass and edge text stays legible.
2. **Sunken wells** — the "receives" semantic where it still earns it: slider and progress tracks, glass search fields, drop
   targets, and readout wells. The recessed Wells *inventory* model is retired — tiles won (see `inventory-slot`). App inputs
   left the wells (v2.1): they recess by tone — one step darker than the card, hairline border, no inset.

## Colors

One chromatic voice: glacier blue `{colors.accent}` is the canonical default, with a five-step ramp (300–700). An owner-activated FiveM release
may derive this family from another core accent, but it still has one chromatic voice and the same spend. Allowed on the primary
action, selected states, focus rings, progress fills, link emphasis. Not allowed on borders by default, icons by default, every
hover, large fills, or glows. Semantic colors (success/warning/danger) exist at caption scale — badges, dots, hints — and only the
danger tone may fill a button, softly. The dark ladder runs canvas → surface-1/2/3/4 with hairline borders at three opacities;
hierarchy is lift on the ladder, not shadow. The Vercel-derived light ladder is an equal Stack foundation, not a secondary
fallback. In consuming projects, a product-specific palette extension may depart from the default voice only when a structural
product need is not served by the Stack family; record that reason, keep the change scoped, prove accessibility, and carry it
through the whole system. A desire for novelty or differentiation alone is insufficient. Official Stack canon and the default
FiveM release remain stricter.

<a id="stack-graphite-workfield-001"></a>
**`STACK-GRAPHITE-WORKFIELD-001` — Duration chooses the opaque ground.**

`--canvas` is the environmental and presentational ground: landing pages, cinematic framing, sparse storytelling, and other
surfaces where prolonged reading or repeated operation is not the primary job. When a person is expected to read, edit, study,
monitor, or operate the system for sustained sessions, the main Graphite workfield begins at `--surface-1`; outer chrome,
gutters, and true recesses may still return to canvas.

Once `surface-1` owns the workfield, do not mechanically lift every nested rectangle one step. `surface-2` is a quiet structural
step: useful for secondary regions, low-salience systems, and compositions where tone works together with a hairline, geometry,
type, or another cue. `surface-2-bright` remains a slightly separated member of this same quiet family, not a functional-visibility
shortcut. Because `surface-1 → surface-2` is only about 1.043:1, it must not be the sole visibility cue for a region
the person repeatedly operates, must notice, or must distinguish quickly. Those functional or attention-bearing regions climb
directly from `surface-1` to `surface-3` (about 1.117:1) or gain an equivalently explicit non-color boundary. `surface-4`
`#20242c` is the highest opaque rung: use it for detached/topmost surfaces, a workfield popover above a `surface-3` functional
plane, or the rare region that genuinely needs the strongest opaque separation (`surface-1 → surface-4` is about 1.224:1).
It is not a new default card fill and not permission to turn every important object bright.

The Petakova lifted exercise composition is valid evidence for the nuance: its combined `surface-2` and `surface-3` regions
work because tone, hairlines, typography, geometry, and content structure cooperate. The rule does not ban that combination;
it bans asking the shallow `surface-1 → surface-2` tone change to carry important prolonged-use hierarchy by itself.

Attention states do **not** default to colored side rails. The 2px left-border/tick on cards, rows, callouts, and alerts is a
recognizable AI/dashboard trope; avoid it unless the user explicitly asks for it or the composition genuinely earns it. Prefer
semantic text, a status dot, a compact badge, a full subtle rim, or a measured local tint.

### Known contrast debt (be honest in handoffs)

Two measured debts exist in the current palette; remediation is sequenced, not denied. New work must not expand these uses:

- `ink-faint` fails AA as normal text — reserve it for disabled and genuinely nonessential content, never body or metadata.
- `light-mute` is not body text on the light ladder.

## Typography

Inter carries everything from display to caption — weight (400/500/600) and tracking do the hierarchy, weight 600 is the display
ceiling. Display sizes track negative (−0.035em at hero scale); eyebrows go the other way (+0.14em, JetBrains Mono) so taxonomy and
content can never be confused. JetBrains Mono is the technical layer: code, server IDs, keybinds, money, spec labels. Its styling
follows the information-value test in Copy and voice: Mono emphasizes relevant technical or scan-worthy information that has
already earned a place; it never makes redundant copy useful. Raleway is an optional display face for brand moments, never UI.
Over gameplay: body never below 13.5px, muted ink never below `{colors.ink-subtle}`, and floating panels may add a single tight
text-shadow (0 1px 2px, ~45%) — no other text effects exist.

### Font loading contract

Stack font tokens name real font families; a fallback stack is failure behavior, not the typography implementation. Web previews
and consuming projects must load the Stack families before applying Stack CSS. The canonical web contract is:

```html
<link rel="preconnect" href="https://fonts.googleapis.com" />
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
<link
  href="https://fonts.googleapis.com/css2?family=Inter:opsz,wght@14..32,100..900&family=JetBrains+Mono:wght@400;500&family=Raleway:wght@500;600;700&display=swap"
  rel="stylesheet"
/>
```

Self-hosted equivalents are allowed when they provide the same families and weights. Merely declaring `Inter`, `JetBrains Mono`,
or `Raleway` in a `font-family` fallback does not satisfy this contract.

<a id="stack-type-legibility-001"></a>
**`STACK-TYPE-LEGIBILITY-001` — Reading hierarchy never depends on miniature type.**

Comfortable is the default. Product and web reading copy starts at 16px; dense secondary copy uses 14px. Ordinary titles use
17px or a larger heading role, and metadata uses 12.5px. The 11.5px micro role is exceptional: nonessential technical metadata,
space-constrained proof annotation, or an explicitly scaled preview specimen. It never carries an action, instruction, error,
description, task state, or other text the person must read to proceed. FiveM may use 13.5px body at 1080p when density genuinely
requires it, but not as a universal default.

Density comes from selecting information, shaping rows, controlling measure, and tightening spacing before shrinking useful
text. Muted reading copy stays at least `{colors.ink-subtle}`; `ink-faint` remains disabled or genuinely nonessential. Long copy
gets a readable measure or enough lines to preserve its meaning instead of becoming a tiny single-line ribbon across unused
space. Documentation may scale a complete specimen to show composition, but that preview scale is not a shipping type recipe.
Agents port the semantic tokens and inspect the specimen's intended runtime size rather than copying pixels from a reduced frame.

## Materials

Primary ladder:

- **Graphite** — opaque and system-owned. Canvas-led Graphite begins at `{colors.canvas}` for presentation and short visits;
  workfield-led Graphite begins at `{colors.surface-1}` for websites, dashboards, terminals, settings, long forms, and any
  interface the user reads or operates for sustained sessions. It can host the full opaque ladder through surface-4.
- **Basalt** `.m-basalt` — **the bezeled material**, and the first-class dense-glass surface for serious game/command UI. 93% fill,
  blur 6, glass by a thread, with a machined **bezel** edge (a bright inner top hairline over a dark inner base-line) so the sheet
  reads as a milled panel, not a flat tint. Default fill is the calm Basalt whisper `rgba(13, 14, 18, 0.93)` — near-charcoal with a
  barely-cold lean. This is the **Clear → Basalt** direction: game UI that used to reach for Clear now reaches for Basalt when density
  wins. Use for dispatch, faction management, inventory detail, garages, business management, shops with tables — any glass surface
  where text must never fight. Basalt is the native home of the **jump system** (below).
  The preview site's **glass tint rail** is the proof for the optional FiveM release-customization capability. Two modes —
  (1) calm **presets**, (2) **custom** `{ hue, strength }` — both write `--glass-sheet-*` / `--glass-lift-*` /
  `--glass-sink-*` on the resource root, recoloring Clear → Basalt (and Veil/Panel) together. Custom never accepts a raw fill:
  Stack **derives** sheet/lift/sink so glass stays calm. Resource config shape: `{ mode: "preset", id }` or
  `{ mode: "custom", hue, strength }`. The rail is a preview laboratory, not a control agents add to new resources.
- **Slate** `.m-slate` — 84% fill, blur 6. Use for medium-density panels and controls where the world should survive as glow and
  motion but the UI still needs clear row separation.
- **Frost** `.m-frost` — 62% fill, blur 16. Use for atmospheric panels and low-to-medium density mockups. It is beautiful, but it
  gives out under data tables.
- **Clear** `{colors.glass-clear}` — optional, blur-native tier. Thinnest fill over a *blurred* backdrop; the game is the surface and
  the glass object only organizes it. Legal only when that object owns an outermost `data-blur` region. No blur available means
  no Clear.

Utilities:

- **Veil** `{colors.glass-veil}` and **Panel** `{colors.glass-panel}` — small HUD utilities, not main vocabulary. Veil is for a
  glanceable HUD float (the MDT incoming call is the shipped example); Panel is for a text-heavier float. Either may be
  blur-free when the world should stay sharp or when it is nested under another blur owner, and either may own `data-blur`
  when it is a standalone outermost glass object. If a Veil/Panel surface grows into a real workspace it wants Slate or
  Basalt, not a heavier Veil.
- **Smoke** `{colors.glass-smoke}` — neutral framing for imagery where a color cast would lie.
- **Accent rim** — the one permitted special effect: a quiet accent edge on the selected or hero element. One per screen.

Every glass pane carries: 1px `{colors.glass-edge}` rim, top edge-light, faint vignette, floating shadow stack. Full-screen
takeovers put `{colors.scrim}` under everything first — or a *directional* scrim (`data-scrim="left"`) that darkens only the
panel side when the scene should keep its exposure.

### The blur contract (binding — humans and agents)

<a id="stack-fivem-blur-001"></a>
**`STACK-FIVEM-BLUR-001` — FiveM blur ownership follows DOM ancestry.**

In FiveM, blur is **not CSS**. A game-render component collects every element carrying the `data-blur` attribute and blurs the
game behind its bounds in WebGL. Conditions:

1. `data-blur` may go on **any standalone / outermost glass object whose own screen bounds should blur the game**: a sheet,
   detached control, tile, tooltip, menu, popover, or other glass object. Size and component role do not decide legality.
2. The hierarchy decides legality. Within one DOM containment chain, only the outermost blur owner may carry `data-blur`.
   Mechanically: a `[data-blur]` element is illegal when it has a `[data-blur]` ancestor. A descendant must never blur again
   through the same glass hierarchy; standalone siblings may each own blur.
3. Visual detachment does not override DOM ancestry. An overlay still nested beneath a blur owner must remain blur-free or be
   portaled / restructured outside that ancestor before it may own `data-blur`.
4. The attribute value is the strength in pixels (`data-blur="14"`); no value means the engine default, roughly 10px.
5. **Everything inside a blurred material must be a translucent jump/wash** (`--jump-white-1`, `--jump-neutral-1`, `--jump-recess`, `--jump-field`, …)
   — an opaque inner card punches a hole in the material and remains illegal even though it carries no second blur attribute.
6. On web targets the same attribute is honored with real `backdrop-filter`, so one markup contract serves both. Raw CSS
   `backdrop-filter` in shipped FiveM/CEF remains banned (it flickers, including via the game-render trick others use).
7. Repeated tiny standalone blur owners are legal, but each adds a region for the game-render path. Use them deliberately and
   performance-test the named FiveM/CEF target; do not reject them merely for being small.
8. No blurred backdrop available (the world must stay sharp, or the object must remain nested)? Clear is illegal — use a
   denser blur-free utility/material instead.
9. <a id="stack-fivem-color-scheme-001"></a> **`STACK-FIVEM-COLOR-SCHEME-001` — Never set `color-scheme: dark` (or `<meta name="color-scheme" content="dark">`) in FiveM NUI.** CEF/native form
   controls break under it. Legal on the web preview and marketing sites; omit it when porting tokens into a resource.

On the web, glass is **decorative or interactive accents only** — a reactive card, a hero ornament. Core website surfaces stay
on the graphite/Vercel-light system; in game, glass-first is the rule, with Clear for immersive low-density takeovers and
Basalt/Slate when density starts winning.

**Reactive (cursor light)** is the opt-in R primitive for hoverable glass: a faint 150px pool of light follows the pointer
inside the pane and the 1px rim brightens toward the cursor angle — felt, not seen. Implemented as two CSS variables set on
mousemove (no blur, no repaint storms); apply `.m-reactive` to cards and interaction rows, never to static panels. The vars are
never cleared on mouseleave — the light fades out in place instead of warping back to center.

### Glass jumps (the nested-depth system)

A **jump** is a washed/tinted nested surface that creates perceived depth *inside* a single glass material — without opaque child
cards or child drop-shadows. The sheet stays one piece of material; the jumps organize its interior. This is the canonical
vocabulary for anything stacked inside Basalt, Slate, Frost, or Clear, and it replaces the ad-hoc inner backgrounds that earlier
mockups improvised. (The legacy `--wash-*` names remain valid aliases of the white jump scale.) Stack exposes **two explicitly
named ladders** because neither is a universal glass default. **Jump Neutral** supplies calm, stable grouping on large sheets and
on Basalt/Slate where the ground is dense enough to hold it. **Jump White** supplies fast separation when an element is selected,
requires attention, or sits on a small sheet over a bright or complex scene where neutral grouping can disappear. On opaque
Graphite, the existing surface/material ladder remains the default; do not transplant translucent glass jumps into solid work.

Lift goes up, sunken goes down, and a sheet's regions get their own tint:

| Token | Role |
|---|---|
| `--jump-neutral-1/2/3` | Dense Neutral ladder — calm structure on large sheets and Basalt/Slate panels whose stable ground keeps grouping visible |
| `--jump-white-1/2/3` | White ladder — small or scene-vulnerable glass structure, plus live, selected, actionable, or otherwise attention-bearing regions that must not disappear |
| `--jump-recess` | sunken region — tracks, chart wells, gauge wells |
| `--jump-field` | input / search field on glass |
| `--jump-line` / `--jump-line-soft` | divider hairlines between zones and inside dense lists |
| `--jump-rim` | inner edge-light on a raised jump — the thing that makes it read as a step, not a stain (licensed by register, role, and density — see Rim licensing below) |
| `--jump-header` / `--jump-footer` | region tints: a header lifts a touch, a footer sinks a touch, so one sheet reads as header / body / footer |

**Jump depth law:** a jump never casts its own drop shadow. Separation comes from tone (up or down), the rim, and hairlines only.
The sheet floats; its contents do not. That single rule is the whole difference between Stack's dense glass and generic
glassmorphism — an opaque inner card punches a hole through the material and stops the blurred world dead at its edge; a jump
lets the world keep flowing underneath while still reading as a distinct, raised surface. The Applied chapter dissects a full
Basalt garage pane built entirely from this scale.

**Context chooses the ladder.** Start with the sheet, not a universal token alias. Use `--jump-neutral-*` when the panel is large
or its Basalt/Slate ground is stable enough that calm neutral grouping stays legible. Use `--jump-white-*` when the region is live,
selected, actionable, otherwise needs the eye, or when a small Frost/Slate sheet crosses a bright or visually busy scene and
neutral structure would blend away. White is therefore both an attention spend and a scene-separation tool; it is not a global
default. The worked proof is explicit: Garage Fleet and Faction Command use Neutral structure; Vehicle Control Frost Layering,
the glass ATM, Ambient Density, and Ambient Density badges use White. Recess and the black control/well family remain distinct:
`--jump-recess` communicates containment or receiving, while `--jump-field` communicates editable input. Neither is replaced by
the white or neutral ladders.

**Material-aware jump law (how a jump survives across materials).** A jump is built from **three cues, always authored
together**: **tone** (the wash), **edge** (the `--jump-line` hairline), and **rim** (the `--jump-rim` inset light). A jump that
only sets a tone — the older faction panels did this — looks solid on Basalt and goes *fuzzy on Frost*, because a wash is only a
step when it sits on an opaque-ish ground. As the fill drops, the same markup must shift its weight from tone to edge. So the
jump tokens are **re-weighted per material** (`.m-slate` / `.m-frost` / `.m-clear` override `--jump-rim`, `--jump-line`,
`--jump-recess`, `--jump-field`): on Basalt/Graphite the **tone leads** and the edge is a whisper; on Frost/Clear the **rim +
hairline lead** (an edge cue that may include a tiny base line) and the wash is only a hint; recessed jumps deepen their translucent
black as fill drops so fields and wells never lose to a bright scene. The markup never changes — flip the material and the jumps
re-balance themselves. This is the same governing idea as the milled button: **over a transparent ground depth comes from edges;
over an opaque ground depth comes from tone.** (One scope note: "rim + hairline lead on Frost" describes jumps that are licensed
to wear the rim at all — on ambient panels, rim licensing below withholds the rim from structure, so ambient structure on Frost
leads with the hairline alone.)

**Regions re-weight; objects persist.** The per-material re-weighting above applies to *regions* — jumps, wells, fields, rows:
things made of the sheet's own material. Keys and glass buttons are *objects* set onto the sheet, and they keep **one constant
recipe on every material** — that is the founding clause of the milled-key decision ("pressable from its own geometry on every
material"). Only the parts that belong to the ground adapt: the cast lift (strong on Slate/Basalt/Graphite, a whisper on
Frost/Clear) and the legibility floors. This is deliberate: pressability is a learned signature, and it must look the same at
the ATM, the garage, and the store. Do not "harmonize" button bodies to the material — a documented A/B arm exists for exactly
that comparison (`.is-harmonized-actions`, demoed in the clothing store) and it is **test-only, never a shipping default**.

**Rim licensing — the edge budget.** Agents decide in this order: **register** (scrim/full takeover = command, live world =
ambient), **role** (pressable / chosen / badge / structure), **density** (small prompt vs. dense sheet), then the ambiguity test
(would the rimmed thing still be clearly non-button if labels vanished?). On a **command surface** rims are standard jump
machining — raised jumps wear tone + hairline + rim as one anatomy, the instrument look is the point, and selection rides **tint**
(the accent line) because the rim budget is spent. On a **small ambient panel** a lit edge is a **promise, not texture**. It goes
only to: **pressables** (milled keys, the glass button family), **the chosen sibling** (the selected chip
outshines its hairline-resting row — uniform edges read as elevation, the differential edge reads as state), and **minted badges**.
Structure — cards, rows, containers — rests at fill + soft hairline; wells recess. A two-box / two-button prompt, ATM, picker, or
confirm panel never rims its content boxes: the rim would compete with the few controls in the frame.

**The confusability license (informational structure).** The underlying variable behind both the small-panel ban and the dense
carve-out is **control-confusability** — the rim on ambient structure looks genuinely good only when the rimmed element cannot
be mistaken for a button. Clearly informational cards *may* therefore wear the rim even on a small ambient panel, when they pass
all three tells (any *yes* → hairline): (1) is it pressable or selectable? (2) is it at control scale — ~32px control height,
button-shaped? (3) does it sit in or adjacent to the action row? The vehicle panel's gauge cards are the worked example: non-
pressable, twice control height, a full region away from the actions well — rimmed, they read as machined instruments and give
the panel its soul; the same rims one row above a button pair would be noise (tested: cards + buttons adjacent = busy). This is
a **may**, not a default: rest is still hairline, and the license is spent on one informational group, deliberately. The
selectable-cards verdict is unchanged — a choice is a control, and choices rest at hairline with the differential edge marking
the chosen one.

**Material preference (A/B note, not law).** The rim reads most premium on **Basalt and Slate** — a machined lip over stable
tone. On **Frost** the ground is the live scene, so the lit edge competes with scene luminance and its craft value thins;
prefer restraint there, or step the density before spending rims.

**Dense ambient carve-out.** A large ambient sheet with many content boxes may spend a limited rim on **section-level groups**
(a stats band, detail pane, inventory/list region, or large module) to regain polish and hierarchy, because the buttons are already
obvious by placement, height, tint, and action copy. The carve-out is section-level only: do not rim every repeated row, tile,
cash reading, transaction, gauge, or option card. If the UI has only one or two content boxes, no section-level budget exists. If
removing labels would make a rimmed content region look like the commit button, remove the rim. If many boxes need rims just to
separate them from the scene, the material is too thin — move from Frost/Clear toward Slate/Basalt instead of spraying edges.

The contracts-board study is the cautionary case: when every ambient card wore the same light as the controls, pressability stopped
being findable and the eye fell back to reading content. That was a small-n directional tiebreaker, not universal proof, but it
matches the role logic above. The hairline is still mandatory at rest — a bare 4% fill has no reliable edge over a moving scene.

**The register boundary test (the scrim contract).** A surface that takes a scrim or a full takeover **owns the screen** —
command register. If the world stays live behind it, it is **ambient**. Phones, MDTs, and half-screen panels are judged by that
line, never by size: a phone UI over live gameplay is ambient; the same screens inside a scrimmed takeover are command.

**The badge list is closed.** Two entries: **crest/emblem tiles** (the panel's identity mark) and **kbd keycaps** (depictions of
physical keys). Nothing else. The test when tempted: a badge is a **thing, not a reading** — an emblem stands for an identity; a
live value (a cash counter, a timer, a gauge) is content and rests as structure, no matter how coin-like it feels. If you can
name the vibe ("money is an object") but its role is displaying data, it is not a badge.

**Depth budget by material.** Nesting depth scales with fill. **Graphite / Basalt** carry the full stack (zones → raised cards →
selected tiles → recessed wells). **Slate** carries two levels. **Frost** carries one level, edge-led. **Clear** carries none —
delineate by rim + hairline only; if you need raised cards on Clear you have outgrown it, go Basalt. This is why heavy command
UIs pick Basalt and immersive ones pick Frost: it is a depth-budget decision, not just a look.

Full takeovers use a few large sheets with zones inside, not piles of cards. Management-heavy UIs can split into separate floating
panes when the workflow needs it; dense immersive UIs should keep their sheet count low and let washes, hairlines, and shadows carry
the structure. Test every material against bright gameplay, not just night scenes: the sun is the real adversary.

### Bevel discipline (agent-facing)

A **bevel** is stronger than a jump rim: paired top light + dark base edge, sometimes with a tight contact shadow, so an object reads
as physically pressed out of its sheet. Stack allows bevels, but they are not the first move. The default content language is still
**jumps**: tone, hairline, and `--jump-rim`, with no child drop shadow. If a nested card only needs ordinary hierarchy, use a jump. If
it needs legibility, move up the material ladder, add a scrim, or simplify the density before reaching for a bevel.

**The trigger is physical role, not status.** A bevel is licensed by *what an object is*, not by how important it is. The licensed
roles are a **closed list** — if the object is none of these, it gets a jump:

1. **Controls / keys** — pressable things (glass icon buttons, a web action/CTA button, a tactile toggle).
2. **Shells / bezels** — milled outer frames (Basalt sheets, a product-mock shell, a device frame).
3. **Detached / floating objects** — things genuinely lifted off the surface, not nested content.
4. **One proposed hero/CTA emphasis object** — the gated case in path 2 below.

"Premium," "professional," and "important" are **never** the reason on their own; those are hierarchy's job (size, weight, the one
blue accent, position). If you can name the prestige of the element but not which role it fills, you do not have a bevel case — use a
jump. (The FiveM reason a glass control *needs* the bevel — it can't cast a shadow or climb the opaque surface ladder — is just one
instance of role 1; the role is the principle, the shadow physics is why glass relies on it.)

Two licensed paths only:

**1. Role-licensed (the default cases).** Here the bevel is on by default because the object's role carries the affordance:

- **Basalt outer sheets** (role 2) are bezeled by default. At 93% fill with blur by a thread, a hairline is too weak to define a
  floating milled panel, so the edge does the work a shadow would do on an opaque page: top light, dark base line, vignette, floating
  stack. Its children still use jumps.
- **Glass icon buttons** (`.icon-glass`, role 1) are milled keys by default. They are pressable controls over a live render where a
  flat outline gives the eye nothing to press and clear glass can't receive a cast shadow, so geometry carries the affordance. Use the
  default milled key unless restraint is explicitly requested. Bevel intensity tracks material opacity — full contact shadow on
  Slate/Basalt/Graphite, a whisper on Clear/Frost.
- **Web controls and shells** (roles 1–2) — a primary action/CTA button, a tactile toggle, a product-mock or device shell — may carry
  a bevel even though CSS shadows are available, because the bevel is role-logic, not an exception. Still one tactile control treatment
  per region; do not bevel ordinary buttons site-wide.

**Register economy.** On FiveM, the *only* default bevels are the two above (Basalt sheets, milled glass keys); anything else —
selected rows, stat cards, content modules, toasts — is an A/B proposal tested against its jump version. On web/product, bevels are a
brand/interaction accent: at most one per screen or section, on a CTA, product frame, hero object, or tactile control — never on
dashboard cards, table rows, form fields, or "important" content.

**2. Deliberate emphasis (opt-in, rare, gated).** Beyond role-licensed controls and shells, one genuinely non-control standout — a
featured card, a hero object or frame — *may* earn a bevel to lift it off the page. This path is off by default and fenced hard:

- **At most one beveled emphasis element per screen.** Same economy as the accent rim — spend it like money. A bevel that competes
  with a second bevel has already lost; it must not dominate or define the hierarchy, only punctuate it.
- **Run the with/without comparison before suggesting it.** Build the element both ways (jump vs bevel) and judge the bevel against
  Stack's four attributes: **professional, clean, modern, premium.** The bevel must *clearly win on all four* — if it merely "doesn't
  hurt," or any one attribute is a tossup, **the jump wins.** Default-loser bias is deliberate: a bevel that adds local chrome reads
  busier (fails clean), and a heavy emboss reads dated/skeuomorphic (fails modern), so a close call is a fail.
- **Present it as a proposal, never silent.** Surface the comparison and the trade-off in the handoff so the user makes the call.

**Beveled content cards / rows** (stat cards, table rows, fields, toasts, panel sections) are *only* reachable through path 2, and only
when the row or panel is itself a pressable control or a genuinely detached, floating object — never to make a static card "feel alive."
Do not silently bevel ordinary content.

Agent decision rule: first choose the sheet material; then build inner hierarchy with jumps; then use default milled keys for icon
actions (path 1); only then, for at most one hero/CTA element, consider an emphasis bevel — and only after the four-attribute
comparison clears it (path 2). Flat glass keys (`.icon-glass.is-flat`) remain interoperable for the restraint case: use them when
asked, when the world must dominate a quiet HUD, or as the control arm in an A/B test. Whenever you add any bevel outside path 1, call
out the trade-off in the handoff: bevels can improve tactility and perceived craft, but they also add local chrome and can make
transparent materials feel heavier.

### FiveM release customization (owner-opt-in, post-design only)

<a id="stack-fivem-customization-001"></a>
**`STACK-FIVEM-CUSTOMIZATION-001` — FiveM release customization is owner-opt-in and post-design.**

**Default law.** Tinting and palette controls are **not part of Stack's default presentation**. Every FiveM resource is designed,
implemented, reviewed, and accepted using Stack's canonical neutral glass channels, glacier accent, and semantic colors. The
presence of tint-ready CSS variables, preset data, or the explicitly gated capability preview is plumbing, not permission. The
default preview and canonical captures stay neutral and control-free; the preview appears only at
`?capability=release-customization`. Agents must not add, suggest, scaffold, or demonstrate customization during greenfield work,
and must not infer permission from the existence of a settings screen. Activation requires an explicit owner declaration for that
resource after its default UI is approved — language such as “bring over the tinting/customization process” is the gate.

**What activation adds.** Treat customization as a small release-stage capability, never a redesign:

1. Add one **Appearance / Colors** section to the resource's existing settings.
2. Reuse the resource's existing persistence, permission, and save/apply behavior; do not invent a parallel settings store.
3. Expose only the color families declared for that resource: glass material tint, the accent family, semantic colors, and any
   resource-specific identity tokens. A resource may expose all of them when the owner asks for open customization.
4. Apply choices at the resource root through CSS custom properties. Components, markup, layout, material selection, opacity,
   blur, jump depth, rim licensing, control heights, and accent economy do not change.
5. Keep **Default / Reset to Stack** exact and lossless. Installing the capability must render identically to the approved resource
   until a user deliberately chooses another value.

**Families, not loose swatches.** The material control stores a preset id or `{ hue, strength }`; Stack derives the coordinated
sheet/lift/sink channels and keeps each material rung's alpha fixed. An accent choice derives the complete accent ramp
(`accent-300` through `accent-700`, `accent-soft`, `focus-ring`, and readable `on-accent`) from one core choice. Semantic controls
may replace success, warning, and danger families, but their roles and caption-scale restraint remain fixed. Implementations must
clamp unsafe values and preserve text/control contrast: derived accent/semantic text and `on-*` foregrounds must meet 4.5:1
against their intended ground, or the input is adjusted/rejected. Customization may not expand the known default contrast debt.
“Customizable” changes token values; it never suspends Stack's composition or accessibility laws. The canonical
`releaseCustomization.js` helper is pure token derivation/application; preview-only browser storage is a separate adapter.
Shipping resources connect the derived values to their existing server-authorized permissions and persistence.

**No temperature switch (retired).** Stack used to ship a built-in cold/neutral material toggle as ordinary presentation. That
default fork remains retired: a fixed cold cast over a warm scene read synthetic, so neutral charcoal won as the canonical base.
The owner-declared release capability above is different — absent by default, added only after approval, scoped to one resource,
and always able to restore the neutral Stack values exactly.

### Choosing a glass material — note for AI agents

Work through these questions in order; stop at the first answer.

0. **Has the owner explicitly activated release customization for this already-approved resource?** If no, use the canonical
   neutral material, glacier accent, and semantic palette and add no customization controls. Tint-ready tokens do not count as
   activation. If yes, add the release capability without revisiting layout or material selection.
1. **Is the surface shipped to FiveM/CEF?** Blur exists ONLY through the `data-blur` contract above — one outermost owner per
   DOM containment chain, value in px, translucent content inside. Raw CSS `backdrop-filter` stays banned. If the object is
   already beneath a blur owner, keep it blur-free or portal/restructure it outside that ancestor before it owns blur. If the
   world must stay sharp, design blur-free: fill opacity, scrim, text plates.
2. **Is it an in-game takeover the player lives inside (inventory, shops, phone)?** Use the density ladder. Clear keeps the most
   world for low-density layouts; Frost holds simple panels; Slate handles medium controls; Basalt is the bezeled pick for dense
   command UI. One sheet per region; inside the sheets only washes, hairlines, and glass icon buttons. A directional scrim may
   darken the dense side only.
3. **Is it a full-screen app context (settings, admin, dashboard, character creator)?** Use **Graphite**. Glass is atmosphere;
   when the user must read and work for minutes, atmosphere loses to legibility. Apply `STACK-GRAPHITE-WORKFIELD-001`: begin
   the main workfield at surface-1, not canvas, then route quiet structure to surface-2, functional visibility to surface-3,
   and only detached/topmost opaque layers to surface-4.
4. **Is it framing imagery or item art?** Use **Smoke** — any tint would lie about the content's colors.
5. **Is it a small HUD element?** Use **Veil** (glanceable) or **Panel** (text-heavy), per pane — the charcoal HUD utilities.
   It may own blur when standalone and wanted; keep it blur-free when the world must stay sharp or it remains beneath another
   blur owner. The world supplies the color; do not reach for a tinted card cluster.
6. **Is it a web surface (marketing, SaaS, docs)?** Graphite/Vercel-light surfaces carry the page; glass (real
   backdrop-filter) appears only as decorative or reactive accents — never as the page's structural material.

Constants regardless of choice: every pane carries rim + edge-light + floating shadow; text over a moving world gets the
single permitted text-shadow; fields on glass recess with translucent black (`--wash-field`), not opaque canvas, so the pane
keeps reading as one material. Their default glass edge is borderless and ringless; `.input.has-depth-ring` is an optional
directional enhancement for a genuinely emphasized field, never a substitute for focus. Shortcut keycaps split by role:
the integrated `.kbd` remains the Graphite and quiet/informational default, while the smaller 48×22px `.kbd-prominent` hybrid
is the conspicuous instruction cue when shortcut discovery matters; neither owns blur. Icon-only actions on glass are
`icon-glass` — **milled keys**: a present body plus a machined
bezel (inset top-light over inset base-shadow) so each action reads as a raised, pressable object from its own geometry on
every material, not from a cast shadow clear glass can't receive. **The decision was deliberate: buttons should carry weight
and read as clickable** — over a live render a flat outline gives the eye nothing to press, and the surface ladder that lifts a
button on an opaque page isn't available behind translucent glass, so the lift is built into the key itself. Density adds the
contact shadow (real on Slate/Basalt/Graphite, a whisper on Clear/Frost). The pre-bezel **flat key is retained, not
deprecated**, as `.icon-glass.is-flat` (a faithful copy of the original — see the radio spatial-clarity study): ship the milled
key by default, and reach for flat only when restraint is genuinely warranted (a HUD where the world must dominate) or as the
control arm of an A/B test where two screenshots are shown side by side to people. The danger key carries a thin dark floor on
Clear/Frost so the red glyph clears AA over the brightest scene (do not thin that body). Accent appears once per screen.

## Shapes & Spacing

- **Radius scale** (4px base + 2 — two points softer than Linear, friendlier at HUD scale): 6 / 8 / 10 / 14 / 18 / pill.
  Buttons, inputs and slots sit at 10px; cards and menus at 14px; stages, HUD panels and modals at 18px.
- **Nesting rule**: an inner radius = outer radius − the gap between them; never repeat the same radius across a nesting level.
- **Two radius scales never mix**: pills are marketing scale (hero CTA pairs), 6–18px is product scale; one screen commits to one.
- **Spacing ladder** (4px base): 4 / 8 / 12 / 16 / 24 / 32 / 48 / 64, with 140px between documentation chapters and a 1180px
  container. Rhythm is large gaps outside, tight stacks inside (8px headline-to-body).

## Applied Composition

Material is chosen at the **sheet** level. Agents should not invent a pile of mixed glass cards inside one pane.

1. Pick one recipe per region: Graphite, Basalt, Slate, Frost, or Clear. Basalt is the bezeled mode.
2. For each blurred visual region, put `data-blur` on its outermost glass owner. Never put it on a descendant of another
   `[data-blur]` element. Separate sibling panes may each own blur; a nested overlay must stay blur-free or portal outside.
3. On glass, nested zones choose an explicit **jump** ladder. Use `--jump-neutral-1/2/3` for large sheets and stable
   Basalt/Slate structure; use `--jump-white-1/2/3` for selected or attention-bearing regions and for small glass whose grouping
   would disappear into a bright or complex scene. Recess and black control/well roles keep `--jump-recess` and `--jump-field`.
   Hairlines and region tints (`--jump-header`/`--jump-footer`)
   organize the sheet. Opaque child cards punch holes through the material and are illegal. On Graphite, use the opaque
   surface/material ladder instead.
4. On Graphite, choose the ground by duration. Canvas-led presentation may use surface-1/2/3 above it. Sustained work begins on
   surface-1: surface-2 is quiet structure or one cue in a combination; repeatedly operated or attention-bearing regions use
   surface-3 or an equivalently explicit boundary; surface-4 is reserved for the highest opaque layer. Nested objects may become
   real cards with a strong hairline, top edge-light, and at most Level 1 raised shadow for interactive tiles.
5. Buttons read as pressable. Lift is hierarchy: the screen's one primary (ink **or** accent) gets the most prominent shadow
   (`--btn-lift-primary`); secondary and danger get a restrained `--btn-lift-raised`; ghost stays flat; on press the lift collapses.
   Co-equal CTAs (a hero pill pair) share one tier so neither out-ranks the other. The shadows are tactile, never ghost-card drops.
6. **Control heights are explicit, never derived.** `.btn` 36px, `.btn-sm` 32px, `.btn-pill` 44px (`--ctl-md`/`--ctl-sm` for
   density overrides). One control height per row — in practice per sheet; 32px matches the milled icon keys and glass fields, so
   a game sheet's whole control chrome shares one height. Padding-derived heights land on sub-pixels and drift the moment an icon
   outgrows the line box.
7. **Actions follow surface role — command vs ambient.** A *command takeover* (a faction terminal, a full app sheet) has already
   taken the screen: its one solid ink/accent primary stays. An *ambient panel* (an ATM, a confirm prompt — used while the player
   is still half in the world) must not out-shine the world: its actions are the milled-key recipe at text scale — `.btn-glass`
   (neutral), `.btn-glass-accent` (the primary: dark floor + accent field, accent-300 text, 0.6 accent border), `.btn-glass-danger`
   — bezel lift, whisper shadow on Frost/Clear. **Tint carries rank, not luminance.** One accent action per panel still holds.
8. **Ghost is banned on glass.** A 4% borderless body vanishes over a live scene; glass materials (`.m-basalt/.m-slate/.m-frost/
   .m-clear`) auto-harden `.btn-ghost` to the milled body in CSS so old mockups heal. On solid Graphite, true ghost stays — the
   recede is the point there.
9. **The lit edge is licensed — register, role, density, confusability.** Command surfaces keep rims as standard jump machining
   (tone + line + rim; selection rides tint). Small ambient panels spend light only on pressables, the chosen sibling, and minted
   badges (closed list: crest/emblem tiles, kbd keycaps — a badge is a thing, not a reading); cards and rows rest at fill + soft
   hairline, wells recess. Clearly **informational** structure may wear the rim when it cannot be mistaken for a control — not
   pressable, not control-scale, not adjacent to the action row (any miss → hairline). Dense ambient sheets may rim section-level
   groups, never every item, when buttons remain obvious by placement, tint, height, and copy. Register is decided by the scrim
   contract — takes a scrim/full takeover = command; world stays live behind = ambient. A/B note: rims read most premium on
   Basalt/Slate; on Frost prefer restraint. See "Rim licensing" under Glass jumps for the reasoning.

10. **Selection anatomy — rest decides the edge.** A selected state may only intensify cues its siblings already carry at
   rest. *Content picks* — tiles, chips, slot rows, option cards that rest with a visible edge (a hairline or a reserved
   transparent border) — select with the accent wash **plus** the accent edge: the differential edge marks the chosen
   sibling (`inventory-slot`, the clothing store's `.cs-row.is-on`, the ATM quick chips). *Navigation and menu rows* —
   app-nav rails, menu rows, listbox options: regions of their rail that rest edgeless — select with the accent wash and
   tint **only** (`.st-nav button.active`, `.menu button.active`, `.opt[aria-selected]`). A border minted only for the
   selected row introduces a shape no sibling carries, reads as a focus ring rather than location, and spends the accent a
   second time against the content pane (blind-judged 2–0 against on the settings nav — see handover round 14). Never
   introduce an edge on selection that does not exist somewhere in the sibling set at rest.

11. **Release customization is never inferred.** Build and approve FiveM resources with the default material tint, accent, and
    semantic colors. Only an explicit owner request after approval licenses an Appearance / Colors settings section and token
    overrides. The optional pack changes values, never anatomy or hierarchy.

This is the layering answer: **outer sheets float; nested zones clarify**. Use shadows to establish the sheet in the world, then use
color, border, and wash to organize the content inside it.

### Product register — SaaS

`ReleaseGate.jsx` + `release-gate.css` is the canonical validated product exemplar. It is an original release-operations
product, not a reskin of a preserved reference and not a cross-category recipe. Study its task logic and `.ro-*`
implementation to understand how Stack behaves inside system-owned operational work; copy its topology only for a genuinely
matching operator journey:

- **Graphite owns the workfield.** Long-running product work starts its main field at surface-1, not canvas; quiet structure may
  use surface-2, functional visibility uses surface-3, and surface-4 is the scarce top opaque layer. Glass, bloom, and the fx
  layer never enter the working UI.
- **Regions follow the operator's reasoning.** Context, current state, evidence, guardrails, and consequence are continuous bands
  separated by tone and hairlines, not a dashboard pile of equal cards.
- **One Signal Thread carries glacier.** Accent connects the selected truth, the current evidence event, focus, and no more. The
  primary decision remains ink-white unless a colored action is the product's single required emphasis.
- **The decision states its consequence first.** Scope, what remains safe, automatic pause behavior, reviewers, and recovery are
  visible before the operator acts. Risky actions confirm inline instead of escaping into a generic modal.
- **Product controls are 36px and task-shaped.** Navigation, filters, form fields, and actions share one radius and height family;
  semantic colors remain at status and caption scale.
- **The shared topology survives state.** Ready, canary, telemetry-blocked, promoting, partial failure, hold, rollback, complete,
  loading, empty/no-results, invalid form, export progress, recovery, and narrow-width layouts use the same product vocabulary.

The Release Gate screen's task-specific signature is a three-part chain: the compact context band, the glacier Signal Thread
through decision-relevant evidence, and the consequence-first decision shelf. Other product categories do not inherit that
chain by default. They inherit its level of task-specific reasoning and state completeness, then create the topology their
own users and consequences require.

### Light-source discipline

The Edge Light and Reticla laboratories resolve to four primitives. Treat these as rules, not styles to collect.

- **A1 / base card.** The default Stack card is just surface, hairline, and the standard edge-light. It has no authored light source.
- **A2 / soft top catch.** The calibration card is a card reacting to a fixed light source above it. Default direction is `top`; move
  the source only when the parent scene explicitly declares a different direction. The border catch uses the source color
  (`--le-ambient-rgb` in the lab): white for material light, glacier only when the actual ambient/accent source is glacier. It should
  earn attention through a crisp top rim and a tiny interior top glint, not through a washed body gradient or cloudy surface field.
- **R / reactive light.** Hover light is one configurable mechanism layered onto A1 or A2. White light is material response; glacier
  light is accent spend. Keep the mechanism tokenized/configurable (`--le-light-rgb`, `--le-light-edge`, `--le-light-fill` in the lab)
  so production can swap white, glacier, or a service accent without creating new card variants.
- **I / shared light field.** For groups, prefer one shared cursor/source field over separate per-card glows. The default shared field
  is **border light only**; inner fill is a separate opt-in. When the cursor is between cards, the facing borders must visibly catch the
  same source. A coherent field counts as one light spend; unrelated cards each generating their own glow count as spray.

Ambient light and interaction light are different jobs. Ambient belongs to the scene/section and stays visible at rest; reactive light
belongs to pointer/focus interaction and appears only when the user is acting. Do not use glow as hierarchy, do not use blue for ordinary
hover, and do not let every card invent its own source.

### Ambient light — the fx layer (presentation shells, web only)

The Linear teardown resolved its panel effects into one Stack vocabulary with one physical story: **a presentation shell slides
past ONE viewport-fixed light beside the page.** Three pieces, tokenized in `tokens.css` (`--fx-glow-a`, `--fx-shine`,
`--fx-beam`) and implemented as `.fx-*` in `stack.css`:

- **`fx-shine`** — a lit segment of the shell's **own 1px edge**, revealed through a radial mask at (`--fx-x`, `--fx-y`). The
  catch lives on a **side edge**: `--fx-x` is pinned to `0%` or `100%` (Linear's live homepage does exactly this — `--mask-x: 0`,
  scroll drives `--mask-y`). Static without the hook (a fixed catch partway down the edge). Production alpha is **0.5** — with
  the bloom demoted the catch carries the whole effect. Keep `--fx-beam` **shorter than the edge it lives on**: a beam wider
  than the panel lights the whole border evenly and the travel becomes invisible.
- **the traveling shine** — `useEdgeTravel()` (ui.jsx) walks `--fx-y` along that side edge as the shell scrolls past the fixed
  source. Strictly scroll-linked (it never moves on its own), rAF-throttled, and static under `prefers-reduced-motion`. This is a
  presentation-shell move only. The preserved `sp-*` frames use a static edge catch because their side edges are masked; the
  canonical Release Gate carries no fx because it is working UI.
- **`fx-glow`** — the bloom of that same light, **demoted to marketing hero specimens only**. On any shell that frames working
  UI the light lives on the border and nowhere else — no bloom. Where a hero specimen does use it: radial white,
  `mix-blend-mode: lighten`, peak alpha `--fx-glow-a` with **0.05 as the ceiling**, and it must ride the catch (`.is-source`) —
  beam + bloom = one light. An unanchored bloom floating over content is an AI tell; if you cannot say what is glowing, delete it.
- **`fx-fade-*`** — presentation masks that let a specimen bleed out of the page. Specimens only.

**Where the fx layer is legal:** presentation shells — a product frame, a hero specimen, a marketing panel. **One traveling shine
per screen**, same economy as the accent.

**Where it is not:** working UI (dashboards, tables, forms, settings), anything the user reads or edits for minutes, and **anything
in game**. Over a live render a moving edge light is distraction, not craft — in game the ambient vocabulary stays scene light,
bezels, jumps, and the reactive cursor light, and even a full-screen opaque takeover gets **no glow**: it is a working app with no
source story. Nothing moves that the player didn't move; nothing glows that nothing lit.

**Shell anatomy (the pseudo-element technique).** Linear builds its floating cards from three layers, and Stack adopts this for
floating shells: the **host** carries geometry, the outer drop, and `isolation: isolate`; the **paint** (fill + edge-light) lives
on `::before` at **`z-index: -1`** (the isolated context keeps it above the page but under every child); the **ring** (1px
hairline) lives on `::after` at `z-index: 3`, ABOVE the content, so masked fades and scrolling rows can never cover or soften the
edge; the fx overlays sit at `z-index: 2`. **Children need no scaffold rule at all — never lift them with a `> *` position rule.**
A `> *` scaffold silently wins position battles against absolutely-positioned overlays (same specificity, source order or
`:not()` escalation decides) and collapses them into in-flow dots; sinking the paint to −1 makes the whole problem structurally
impossible. Use the anatomy when a shell's content touches its edges (masked chat, scrolling lists) or when paint and ink need
separate treatment; a plain card with padded static content does not need the ceremony — border + background is fine.

The Intake/Plan comparison in Applied Product is a preserved translation study: the `sp-*` screens show Linear geometry adapted
through Stack tokens, while `.linear-ref` keeps the source-matched specimen beside them. Their presentation frames use a static
border catch and no bloom. Agents building new product compositions use Release Gate as validated operational evidence; they
copy its topology only when the user, task, information model, and consequences match. They use `sp-*` and `.linear-ref` to
study how a foundation was analyzed and translated, not as the finished composition.

### The marketing register (landing pages)

Marketing surfaces speak the same tokens at a different scale. Watchdog is the approved SaaS **quality floor**, not the
creative ceiling: falling below its coherence fails, matching it is acceptable, and surpassing it with task-specific art
direction is expected for top-tier work. Stack Robotics is one cinematic exemplar, loaded only when the chosen story and
medium make cinematic/product-reveal motion plausible; **`landing-robots.md`** documents that method end to end. Neither
surface supplies universal page anatomy. The register's laws:

- **Persuasion needs a story and props.** A flagship landing identifies the audience's belief progression, shows the product,
  and gives decisive scenes real visual owners: truthful UI, capture, illustration, generated production assets, video, 3D,
  symbols, diagrams, typography or hybrids. A page made only from headings and generic dark cards has not met the register.
  Motion should reveal meaning, continuity or product behavior. Autonomous ImageGen may create scoped production assets but
  must not choose a one-shot website concept; ImageGen concept probes require an owner-in-the-loop selection.

- **Pill scale.** CTAs are pills (44px, `--r-pill`): ink pill takes the eye, dim glass pill sits beside it, both sharing one lift
  tier. Pills never mix with 10px product buttons on one screen. Over film/photography the dim pill is real glass —
  `backdrop-filter` is legal on web — with a present body (≥0.08), never a bare outline.
- **Raleway may own the page's display type** (h1 + section h2s) — this is the brand-moment role it was reserved for. Body stays
  Inter; the technical layer stays JetBrains Mono. Inside any product mockup embedded on the page, everything reverts to Inter.
- **Hero discipline:** at most four text elements (h1, one sub ≤20 words, one CTA row, one quiet cue). One declarative h1 over
  the real subject — the full product shot or the film — never a fake screenshot.
- **Imagery is generated or real, art-directed to the palette** (graphite studio, cool rim light, near-monochrome scenes) so
  photography reads as the tokens. B&W macros carry the craft beat. Full-bleed photo bands take a directional scrim for copy.
- **Cinematic scroll is one licensed method, not the page formula.** A canvas image sequence may power a hero, a contained
  product inspection, or another bounded explanatory beat; engine, reduced-motion collapse, asset pipeline, and gotchas are
  specified in `landing-robots.md`. No page owes Stack a scrub hero, a fixed number of animated chapters, or a prescribed order.
  Build a cadence for the actual story, and keep information scannable before, between, and after its expressive moments.
- **The one traveling shine** goes on the page's product shell; with the bloom demoted, marketing heroes are the only place
  `fx-glow` may still appear, riding the catch.
- **Section cadence varies.** No eyebrow kicker scaffolding on every section; at most one numbered sequence per page, and only
  where order carries information (a deployment timeline). Manifesto pattern: bright first sentence, dim continuation span,
  three text-only principles on top-hairlines.

### Motion and sourced behavior

Motion is a **first-class Stack design material**, not an apology added after layout. License it by register, object role, and one
or more of five purposes:

- **Continuity** preserves origin, destination, hierarchy, and relationship.
- **Tactility** gives direct interaction weight, anticipation, response, and release.
- **Rhythm** shapes cadence, sequencing, emphasis, and reading tempo.
- **Expression** contributes authored character, memorability, and emotional tone.
- **Vitality** makes a live system feel active and inhabited without stealing focus.

The test is not whether motion introduces new information. The test is whether its experiential value is proportionate to its
attention, interruption, performance, and accessibility cost. A quiet setting page and a cinematic product launch should not
move with the same intensity, but neither should feel unfinished or indifferent to input. **Professional does not mean static.**
Every screen should decide how it answers the person and how it earns life, even when the decision is restrained CSS feedback.

Motion has two complementary domains. They may coexist, but their obligations differ:

- **User-operated motion** belongs to objects the person is directly controlling, *such as* buttons, menus, sheets, drags,
  swipes, scrubs, rearrangement, dismissal, and repeated toggles. This is an open list, not a component whitelist. Its first
  obligation is immediate response and retained control.
- **Authored presentation motion** belongs to entrances, text and section reveals, SVG/timeline sequences, illustration,
  product rotation, lighting, shadow, parallax, camera movement, pinned scenes, and cinematic scroll chapters, *such as* these
  rather than limited to them. Its first obligation is a coherent expressive purpose and meaningful response to navigation or
  scroll where those inputs drive it.

<a id="stack-interaction-answer-001"></a>
**`STACK-INTERACTION-ANSWER-001` — Action must answer; user-operated objects remain interruptible.**

When a person presses, opens, closes, drags, swipes, scrubs, or changes direction, the interface answers immediately. A moving
object remains operable: a close command may reverse an opening menu; a reopened sheet retargets from the position currently on
screen; a drag keeps its grab offset; repeated input does not queue stale timelines; keyboard, pointer, touch, and controller
express equivalent intent where the component supports them. New motion begins from the live presentation value, not from a
hidden start/end assumption, and no component disables input merely because its animation is still settling.

This law governs the relationship between the person and the object they are operating. **It does not prohibit or shrink
expressive motion.** Enter-in animation, arrow treatments, content reveals, text choreography, Anime.js SVG sequences, lights,
shadows, spinning product objects, section transitions, ambient presentation motion, and other authored effects remain legal
and encouraged when they make the experience feel modern, premium, alive, and specific. They still obey their register's
attention, source-light, performance, accessibility, and composition laws; they do not inherit a 1–2px control ceiling merely
because a button somewhere on the page does.

**Expressive and cinematic license.** Marketing and product storytelling should aim above competent static composition. Stack
welcomes ambitious Motion, Anime.js, CSS, WebGL, image-sequence, and sourced choreography when it gives the actual product a
memorable explanation or atmosphere. 21st.dev, React Bits, Kokonut UI, shadcn registries, Motion examples, and other catalogues
may expose useful effects and mechanics; the hunt searches them for a named job, then the result returns through Stack's visual
and motion character. Do not make the page timid because a source is external, and do not paste spectacle because a demo is
impressive. The standard is an exceptional whole: authored, coherent, performant, and unmistakably Stack.

<a id="stack-motion-kinetic-001"></a>
**`STACK-MOTION-KINETIC-001` — Spatial origin and kinetic behavior explain how objects move.**

Spatial motion begins from a meaningful relationship: a context menu from its invocation point, a popover from its trigger, a
detail surface from the selected object, a submenu from its parent, and a screen-level command palette from the screen rather
than an arbitrary corner. Exit normally preserves that relationship. This does not force literal scaling from a point; subtle
translation, opacity, clipping, shared layout, light, or another treatment may establish origin.

Choose one kinetic profile by role, then tune it to the register:

- **Discrete** — small state changes and ordinary controls. Short, controlled, normally no bounce. It says “the state changed.”
- **Physical** — menus, sheets, drawers, overlays, shared elements, and directly manipulated surfaces that should feel as if
  they have mass. Use a restrained physics spring when interruption or velocity handoff matters. It says “an object moved.”
- **Inertial** — drag, swipe, scroll, carousel, throw-to-dismiss, and other movement where the person supplies momentum. Carry
  measured direction and velocity into settlement or snapping. It says “the object continued from the action I gave it.”

Velocity-aware does not mean bouncy. A dense Graphite or Basalt sheet may be heavy and critically damped; a light popover may
settle more quickly. A duration-authored spring is a timing recipe, not proof of velocity handoff. Gesture-driven physical and
inertial behavior must begin from the live presentation value and measured input velocity. Do not spring everything: ordinary
feedback stays discrete, authored editorial motion follows its story, and static is valid when movement adds no tactile,
spatial, rhythmic, expressive, or vital value.

Stack therefore has no single global animation intensity:

- **Control response** remains calm and immediate. Buttons, tabs, fields, toggles, and ordinary rows move no more than 1–2px;
  tone, edge, opacity, and the milled press carry tactility.
- **Product choreography** may travel farther for continuity, rhythm, or direct-manipulation confidence. Entrances, filtering,
  shared-element changes, contextual menus, media transitions, and list reflow may feel alive even when an instant state change
  would remain understandable. User-operated pieces stay interruptible and never delay the next action; authored pieces remain
  coherent with the state they introduce.
- **Editorial motion** may lead, arrive late, recur, or persist at low cost. Marketing and presentation can be expressive without
  forcing every page into one hero/cards/inspection formula.
- **Celebration** remains event-bound and rare. A larger flourish is legal only when a meaningful completion warrants it.

#### Screen and view transitions

<a id="stack-view-transition-001"></a>
**`STACK-VIEW-TRANSITION-001` — Screen changes preserve continuity without turning navigation into ceremony.**

Transitions are motion. A single-page application does not get to treat a route, mode, workspace, or major screen replacement as
an unrelated instant swap merely because no browser navigation occurred. Every new multi-view product records one decision:
planned transition, or a substantive reason that an immediate replacement better serves the task. This is a consideration gate,
not a requirement that every screen slide.

Choose the relationship before the effect:

- **Peer** views keep the shell stable and use a restrained lateral, opacity, clip, or shared-layout change.
- **Drill-in / back** preserves direction and the selected origin; back reverses the established relationship.
- **Overlay** surfaces originate from their trigger, invocation point, or owning region and return there on dismissal.
- **Replacement** keeps any truthful persistent chrome stable and changes the smallest owner that actually changed.
- **Shared object** transitions preserve the selected object's identity between summary and detail instead of dissolving it into
  an arbitrary full-screen effect.

Animate the changing owner, not every descendant. Stable navigation, application chrome, focus context, and live status should
not remount or drift merely to make the transition visible. The person's action answers immediately; rapid navigation retargets
from the visible state; reverse intent reverses or redirects promptly; no transition queues stale screens or blocks the next
action. Content readiness is part of choreography: avoid blank flashes and false intermediate state, keep the previous truthful
state until the next owner can render when appropriate, and move focus to the semantic destination without waiting for decorative
settlement. FiveM resource stop, reconnect, error cleanup, and emergency focus release remain immediate even when the ordinary
open/close path animates.

Working product and FiveM transitions usually begin in the control/product range: roughly 140–260ms, restrained travel, and no
decorative stagger across every row. Marketing or explanatory transitions may run longer when rhythm or expression earns the
attention. CSS is sufficient for a simple discrete change; Motion is preferred when exit/entry overlap, shared layout,
interruption, or retargeting matters. Reduced motion preserves the same state relationship with lower travel and a stable result;
it does not force an unrelated implementation or erase all transition feedback.

#### Responsive scroll mediation

<a id="stack-motion-responsive-001"></a>
**`STACK-MOTION-RESPONSIVE-001` — Authored motion remains responsive to the person.**

Stack permits smooth-scroll mediation, sticky scenes, pinning, progress scrubs, and long authored chapters. Robotics is the
canonical proof: its 470vh and 330vh sequences are legitimate because length serves coherent product-reveal ideas and the page
still responds to the person driving it. The prohibition targets captivity, not interception or section height.

A mediated sequence is legal when every meaningful wheel, touch, keyboard, or scrollbar action receives a perceptible answer:
progress, resistance, redirection, or an immediate state response that honestly reflects what the chapter is doing. Progress
remains materially coupled to input; reversing input reverses or redirects the input-owned sequence promptly; rapid input
advances through or escapes proportionally; no elapsed animation timer must finish before progress, navigation, or content becomes
available; and the page never forces a person back into a sequence they passed. Local lights, text acting, SVG details, and other
secondary effects may run on authored time inside the chapter, but they cannot gate the person's progress. Reduced motion reveals
a stable state and removes surplus scroll travel. Important content remains semantic and reachable. Judge captivity across the
whole page: individually impressive chapters can still become exhausting when accumulated. There is no arbitrary `vh` ceiling
and no requirement to restore literal native scrolling between every sequence.

<a id="stack-motion-proof-001"></a>
**`STACK-MOTION-PROOF-001` — Prove motion in operation and adapt materials without weakening the default.**

A still screenshot proves appearance, not motion. Meaningful interactive motion is exercised at the beginning, middle, and end
of travel; reversed while moving; rapidly repeated; operated during settlement; and checked through every supported input mode.
Proof records the named browser or FiveM/CEF target, frame stability, bundle or asset cost where material, and the stable failure
state. A browser demo does not become FiveM proof. Direct motion proves no jumps, stale queued timelines, input locks, lost focus,
or incorrect restoration. Scroll motion proves fast travel, reverse travel, skipped navigation, resize, and the absence of timer
gates. Authored entrances prove that essential state and content remain available when the effect is skipped or fails.

Accessibility is an alternate rendering of the same Stack hierarchy, not a reason to dilute the default experience:

- **Default** is designed first for exceptional appearance, function, tactility, and expression.
- **Reduced motion** removes surplus spatial travel, momentum, autoplay, and vestibular intensity while preserving feedback,
  order, state, and a stable final result. It does not automatically erase every transition.
- **Reduced transparency** maps Frost, Clear, Veil, or Panel toward a denser Stack material, removes blur where needed, and
  preserves geometry and hierarchy. Clear may never remain Clear without a dependable blurred backdrop.
- **Increased contrast** strengthens readable ink, focus, hairlines, and surface separation without inventing a second accent,
  neon outlines, or a new theme.

Use platform media queries where dependable and an explicit application/data-attribute mode where the target runtime, including
FiveM/CEF, cannot prove that preference propagation. Alternative modes must be validated, but they are not the default art
direction and must not silently replace it.

#### Component construction and discovery routing

<a id="stack-component-routing-001"></a>
**`STACK-COMPONENT-ROUTING-001` — Search before reinventing substantial UI.**

The main designer/builder owns sourcing and integration. Optional Luna scouts broaden the catalogue; they never gate the builder.

1. Inspect proven project-owned components.
2. **Level 0:** search 21st.dev, Motion, and Stack Components when Stack is selected or deliberately reached for.
3. **Level 1:** search React Bits, Kokonut UI, Anime.js, shadcn and other fitting visual/motion catalogues.
4. **Level 2:** search specialist technical libraries, then build original signature work where existing source would weaken the concept.
5. Inspect source, behavior, access/license, dependencies, accessibility and runtime. Once selected, official retrieval and
   installation are normal implementation actions. Adapt the visible system to the product; never paste a template unchanged.

Small settled controls still stop at native semantics. Stack Scout remains useful for Stack's own library and proof gaps but is
not the exclusive source broker for consuming projects.

`ui.jsx`, Applied, and the picker chapter are canonical **visual/composition evidence**, not automatically production-ready
behavior or complete motion packages. Copy approved anatomy and CSS, then inspect their proof badge. Applied was largely built as
pure Stack before compound motion became an explicit library concern: a context menu that appears statically proves its material,
edge, shadow, density, and composition, but does not establish the final entrance choreography. Release Gate proves operational
composition and state presentation without becoming a universal behavior package. Watchdog is a marketing quality floor with
limited motion claims. Robotics explicitly proves cinematic motion.

Shipping wrappers separately prove state ownership, refs, forms, focus, keyboard behavior, portals, SSR/hydration, localization,
adverse states, and accessibility. In FiveM, focus-managed overlays additionally prove the resource-owned portal root, full NUI
focus lifecycle, background inertness/click-through, Escape and gamepad Back, focus restoration, input modes, bundle cost, and
frame stability on the named CEF build. Browser claims are not FiveM evidence.

#### Runtime, source, and promotion policy

Stack supplies the foundational color, typography, spacing, materials, geometry and controls. Impeccable owns the final
consuming-project composition and may add compatible treatments where the product needs them; replacing a foundational answer
requires the recorded structural-need gate above. External sources may contribute complete editable ingredients after adaptation.

- **Motion for React** is the preferred React animation runtime. Retune timing, easing, travel, interruption, and decoration to
  the active Stack register.
- **Motion UI** currently supplies public behavioral references only. Motion+ source and AI Kit are unavailable. Agents may
  study publicly observable demos and build original Stack implementations, but never extract premium source, redistribute it,
  or claim exact parity. If Motion+ is purchased later, activate its official tooling without changing this workflow.
- **React Bits** and **Kokonut UI** expose public registries for animated and editable-source candidates. Search through official
  registry tools, inspect exact dependencies and license terms, and rebuild the visible layer through Stack.
- **shadcn** supplies the official multi-registry MCP/CLI and source-inspection route. Catalogue membership is never approval.
- **21st.dev** is the first catalogue for substantial website components. Query it live through its official skill, CLI or MCP,
  shortlist before metered retrieval, keep credentials outside repositories, and style selected source to the product.
- **Bklit** remains a chart specialist and **Anime.js** an SVG/timeline/scroll specialist. Their output still obeys Stack.

Before sourced work ships: record exact provenance, access and license status, selected ingredients, dependencies, modifications,
and why it improves the job; remove incompatible defaults; complete keyboard, focus-visible, reduced-motion, loading, empty,
error, narrow-width and long-copy states; then judge it in the full composition.

<a id="stack-candidate-authority-001"></a>
**`STACK-CANDIDATE-AUTHORITY-001` — Candidate visibility is not canonical Stack authority.** The Stack Library may show badged candidates for human and agent prototyping. A candidate cannot silently become official Stack canon: it requires
owner promotion with complete target proof. This lifecycle governs the design-language library, not ordinary consuming-project
use of an external component or compatible visual extension. Promotion is manual: isolate the reusable job,
remove project assumptions, apply Stack vocabulary, prove behavior/motion/runtime, obtain owner approval, and only then publish
the generalized component through the Stack registry.

### Solid, Gradient, and sunken

A zone can be lifted three ways; reach for them in this order.

- **Solid (default).** Flat surface-tone + hairline. This is the reference read — calm, severe, professional. Most product UI never
  needs anything else. The Solid faction terminal is the baseline the whole library is measured against.
- **Gradient (optional).** A linear gradient from the lighter step to the base step adds perceived material depth and groups
  a zone faster than flat tone. It also makes the surface busier and less severe, so it is a **deliberate exception, used sparingly** —
  reach for it only when a specific screen earns the extra depth, and judge it in the full composition, never as an isolated card.
  **Gradient obeys the same opacity gate as tone** (it *is* tone, ramped): production gradient is legal on **Graphite and Basalt
  only** (both near-opaque, so an opaque surface gradient reads clean and the milled identity is reinforced), never on
  Slate/Frost/Clear where it would go as fuzzy as a wash. The default everywhere stays **Solid** — gradient is the exception, not the
  baseline. *(Experiment on file — the "gradient ladder": a **translucent gradient jump** (top-light→base wash, blur-legal) pushed down
  to Frost, where the gradient sheen thins and the 3-cue edge takes over carrying the step. It validates the gate; it is not shipped
  default.)*
- **Sunken (sparing).** A `--jump-recess`-style well suits a thing you *read* — a stat block, a gauge, a log, a callout. Useful, but
  never the default for every zone. **Translucent jump fills are a glass mechanism, not a Solid one:** spread across a Solid UI they
  read washed-out and start screaming. On Graphite, separate zones with real tone, hairlines, or a real card.

### Composition over protocol

Components that pass in isolation can still fail together. A screen is right when the **whole** is task-correct, functional,
legible, trustworthy, professional, and clean — that judgment outranks any single rule in this document. Build it, run it,
screenshot it, and look before calling it done; if it reads as AI-generated it is wrong no matter what the tokens say, and if
it solves the wrong task it is wrong no matter how polished it looks.

## Pickers, popovers, and loading

Native Chromium widgets — the default `<select>` dropdown, calendar, time list, and color well — never ship on a Stack surface.
The replacement family is defined in the components table (skeleton, popover, select, date-picker, time-picker, color-picker,
stepper, radio, file-well) and proven in the **Pickers & skeletons** chapter of the preview site (`sections/Pickers.jsx`). These
are the **default looks**: an AI agent may restyle any of them to fit a specific project and its look, provided the laws below
survive the restyle.

- **One popover ladder, decided by the sheet.** Every picker opens into `.pop`. On canvas-led Graphite that float is surface-3;
  on a workfield-led composition that already spends surface-3 on its functional plane, the detached float may use surface-4.
  Both carry a strong hairline and the Level-2 floating stack. On any glass
  material the float is **Panel**, the text-heavy utility. In the canonical one-markup picker it stays in place beneath the
  sheet's blur owner, so it must remain blur-free. A production popover portaled outside that ancestor may own `data-blur`;
  Panel's role does not forbid it.
- **Fields recess into their sheet.** Triggers, type-ahead fields, hex inputs, and steppers use recessed canvas on Graphite and
  translucent black (`--jump-field`) on glass — automatic via the material overrides, so the sheet stays one piece of material.
- **Selection spends tint, not luminance.** A chosen option is ink text + the accent-300 check; the chosen day is accent wash +
  accent line + accent-300 numeral (never solid accent under a white numeral — that expands the documented AA debt); the chosen
  swatch wears an ink ring, because white is the current truth and a colored ring on a colored chip would lie about both.
- **Control heights stay explicit.** Option rows and day keys sit at the 32px compact height; product triggers at the input's
  40px; game-sheet chrome drops to 32px (`.input-sm`, compact stepper) to match the milled keys.
- **Loading pulses; it never shimmers.** Skeletons (`.sk`) mirror the layout they replace and breathe as one system — a shared
  opacity pulse, all bars in phase, collapsing to the solid `.is-static` read under reduced motion. The traveling gradient sweep
  is banned: it is the loading-template tell, and inside working UI it would spend the traveling-shine budget the fx contract
  reserves for presentation shells. On glass, skeleton bars are translucent washes that strengthen as the material thins
  (Basalt 6% → Clear 10%); an opaque bar punches a hole through the sheet.

## State contract

A surface is not done when the happy path renders — it is done when the adverse states hold the language. Every interactive
component defines: default, hover, focus-visible, active/pressed, disabled, loading, and — where applicable — error and
success. Every consequential workflow additionally proves: empty/no-results, permission failure, partial failure,
retry/recovery, long-running cancellation, long and short content, and narrow-width composition. Skeletons carry content
loading (never a lone spinner in an empty frame); empty states teach the next action; error copy states what happened, what is
still safe, and what the user can do next. Focus stays visible on every control, and reduced motion is honored everywhere
motion exists.

Release Gate is the worked product proof: its shared shell covers loading/no-results in the queue, invalid preparation, stale
evidence, partial failure, recovery decisions, promotion, rollback, export progress, and the mobile topology without changing
the system's component vocabulary.

## Copy and voice

Stack copy is operational and concrete. Name the target ("Roll back cohort C", not "Continue"); state the consequence before a
risky action; active voice, short sentences. IDs, money, timestamps, keybinds, and telemetry are mono; prose never imitates a
terminal. Mock data in docs and previews must be plausible, not decorative — never invent precision (fake telemetry, fake
metrics, fabricated live values) to make a mockup feel real, and never write slogans about how unlike other interfaces Stack is.

### Information value — small labels and Mono

Small labels and JetBrains Mono should introduce **relevant information the user would not otherwise have at that point in the
interface**. They may clarify context, scope, changing state, limits, consequences, recovery, or intrinsically technical values.
They must not narrate what the surface already makes obvious, repeat information visible nearby, expose implementation or material
vocabulary without a user need, fill negative space, or manufacture a technical / premium tone.

Before adding a kicker, caption, overline, footer, status rail, or Mono label, answer four quick questions:

1. **What specific user question does this answer?** Name the question, not the visual role.
2. **Is the answer already obvious from the interface or stated nearby?** If yes, remove the label.
3. **Would removing it reduce orientation, understanding, safety, or decision quality?** If no, usually remove it.
4. **Why is Mono appropriate?** The information should be intrinsically technical or especially useful to scan; typography alone
   cannot justify the copy.

The first worked decisions are explicit:

| Label | User value | Verdict |
|---|---|---|
| `stakschat · session feed` | The surface is visibly a chat feed; this narrates the interface and adds no context. | **Remove** |
| `Server material: Frost · server` | It repeats nearby settings information, exposes material vocabulary, and changes no user decision. | **Remove** |
| `Nearby · 20 m · current routing bucket` | It answers who can receive the message and over what scope. | **Keep** |
| `Local` | It identifies the active channel and changes how the user interprets sending. | **Keep**; Mono is not required |

For a small ambient panel, start with at most one secondary context line outside the main content. A header kicker and footer rail
may coexist only when each answers a different necessary user question. Empty edge space is not a request for copy.

## Elevation

Stacked shadows, never one heavy blur:

| Level | Treatment | Use |
|---|---|---|
| 0 flat | hairline border only | default cards on canvas |
| 1 raised | 2 stacked small offsets | interactive Graphite cards, hover objects |
| 2 floating | 3 stacked offsets, long + soft | top-level glass sheets, HUD panels, menus, popovers |
| 3 modal | deepest stack | true overlays only |
| sunken | inset well | inputs, slots, tracks |

Depth should stay within 1–2px when animated. Hover lifts, press settles; avoid bounce. Nested glass zones generally stay Level 0: they
stand out through washes, borders, and local contrast, not through child shadows.

## Do's and Don'ts

### Do
- Treat Language foundations and approved Applied entries as the preview site's golden base. Library entries keep their
  displayed lifecycle and proof scope: candidates are visible research, never approved copy sources. When unsure how
  something should look, find the approved specimen that answers it (live or in `screenshots/sections/`) and copy real code —
  never guess a treatment the site already answers.
- Keep the stage neutral; ink-white is the primary action on dark, the accent is spent like money (selection, focus, one colored action).
- Choose the Graphite ground by duration: canvas for presentation and short visits; surface-1 for sustained reading, editing,
  study, monitoring, or operation. From a surface-1 workfield, use surface-2 for quiet/combined structure, surface-3 for
  functional visibility, and surface-4 only for the highest opaque layer.
- Use glass only for things that float over the game.
- Pair every floating panel with a scrim or a dense-enough material before putting text on it.
- Stack small shadows and add the 1px top edge-light.
- Declare one ambient light source when a surface needs it; keep shared fields border-only unless inner fill is explicitly earned.
- Spend the fx layer on presentation shells only: one glow (≤.05), one traveling shine per screen, scroll-linked and
  reduced-motion safe.
- Reserve the inset for wells and the faint glass vignette.
- Signal attention with semantic text, dots, badges, licensed full subtle rims, or measured tint.
- Give every control an explicit height — 44px pill / 36px product / 32px compact + game; one control height per row.
- On ambient glass panels (ATMs, prompts), cut actions from the sheet's own glass: `.btn-glass` family, tint carrying rank.
- Name the ladder explicitly. Use Jump Neutral on large sheets and stable Basalt/Slate structure; use Jump White for selection,
  attention, and small glass over bright or complex scenes where neutral grouping would disappear. Keep Graphite on its opaque
  surface ladder.
- Keep glass inputs borderless and ringless by default; use the directional depth ring only as an explicit enhancement, while
  preserving the accent focus halo. Use the compact hybrid keycap when shortcut discovery matters and canonical `.kbd` for
  quiet/informational or Graphite contexts.
- Replace every native Chromium picker with the Stack family: `.pop` floats (surface-3 on canvas-led Graphite, surface-4 when a
  workfield-led composition already uses surface-3, Panel on glass; blur-free
  while nested, optionally blur-owning when portaled outside the sheet), recessed fields, accent-check selection, ink-ring
  swatches — restyle per project only within those laws.
- Load content behind `.sk` skeletons that mirror the final layout and pulse in phase; controls that are busy disable and label
  themselves.
- License the lit edge by role and density: on small ambient glass, rim/bezel only for pressables, the chosen sibling, and minted
  badges; on dense ambient sheets, section-level rims are allowed only when controls remain unmistakable. On command surfaces,
  rims stay standard jump machining and selection rides tint.
- Select by what rests there: content picks that rest with an edge brighten it (wash + accent edge); nav and menu rows that rest
  edgeless select by wash + tint alone — never mint a border that exists only on the selected row.
- Make action answer: user-operated objects respond immediately, remain interruptible, and retarget from the visible state.
  Separately, encourage expressive entrances, reveals, SVG/timeline work, lighting, product motion, and cinematic chapters when
  they make the whole genuinely more modern, premium, alive, and specific.
- Give spatial motion an origin and choose a discrete, physical, or inertial profile by role. Scroll mediation may intercept
  input when every meaningful action receives a perceptible answer and rapid travel advances or escapes proportionally.
- Route components through the lowest sufficient layer: canonical Stack/native HTML for simple controls, one vetted headless
  foundation for complex behavior, Motion only for justified choreography, and sourced composites only for an earned advantage.

### Don't
- No backdrop-filter in anything that ships to FiveM.
- No `color-scheme: dark` in FiveM NUI (`:root`, `<html>`, or `<meta name="color-scheme">`) — CEF form controls break;
  web previews may keep it.
- No second chromatic accent; semantic colors stay at caption scale.
- No glow as hierarchy and no neon rims. Bloom is legal only for the one source-anchored marketing hero specimen described in
  the fx contract; it never enters working UI or gameplay.
- No sprayed inner glows: unrelated cards do not each get their own hover light or ambient source.
- No generated optical rig on every card. The retired automatic SVG generator does not ship. Chromatic aberration remains
  unverified and off unless a future single-case study proves it.
- No broad inset vignette on ordinary cards or buttons.
- No pure #000 canvas, no pure #fff text, no pure-white light canvas.
- No canvas-by-default dogma for prolonged work, and no mechanical one-step lift of every nested rectangle. Surface-2 alone
  cannot carry important prolonged-use visibility; surface-4 is a scarce top rung, not the new default card.
- No pills inside product UI (pills live at marketing scale only), no decorative bevels, and no gratuitous tilt, bounce, hover
  growth, or 10px control travel. Editorial and explanatory sequences may move farther when their role earns it. The bevel trigger is
  **physical role, not status** — license it by what the object *is* (control/key, shell/bezel, detached object, or one proposed
  hero/CTA emphasis), never by how important it is; "premium/important" alone is never a reason (see Bevel discipline).
  **Role-licensed bevels (default on):** Basalt outer sheets, milled `icon-glass` keys, and web controls/shells (CTA buttons, product
  frames). **Emphasis bevels (opt-in, gated):** at most one non-control hero/CTA element per screen, and only after a with/without
  comparison clears it on all four attributes — professional, clean, modern, premium — with ties going to the jump. On FiveM, anything
  past the two glass defaults is an A/B proposal; do not turn ordinary cards, rows, fields, or toasts into embossed objects by default. Gradients are not decoration — the sanctioned gradients are the sparing Solid→Gradient zone-lift (see Applied
  Composition) and the danger key's dark legibility floor on Clear/Frost; never a decorative gradient fill.
- No colored side rails / 2px left-border status ticks as the default attention pattern.
- No gamer-UI clichés: hexagons, scanlines, decorative HUD strokes.
- No template slop: gradient text, hero-metric rows ("10k+ users"), repeated icon+heading+copy card grids, over-rounded
  cards, hand-drawn/sketchy SVG scenes, repeating diagonal-stripe backgrounds.
- No decorative telemetry or invented precision — a mock value must be plausible; a live-looking value must be real.
- No fx ambient inside working UI and none in game at all — over gameplay the vocabulary stays scene light, bezels, jumps, and
  reactive cursor light. No orphan glows anywhere: a bloom must ride its source (`.is-source` on the shine catch) — and on any
  shell that frames working UI there is no bloom at all; the light lives on the border.
- No ghost buttons on glass — glass materials auto-harden ghost to the milled body; design with `.btn-glass` directly.
- No rims on small ambient structure — a card floating over the live world states its shape with a hairline; if every card glows,
  nothing reads as pressable. Dense ambient sheets may rim big sections, not repeated items, only after controls remain obvious.
  Command surfaces keep rims as standard machining.
- No solid ink/accent button slabs on small ambient panels — solid primaries belong to command takeovers.
- No `> *` position scaffolds inside shells — paint sinks to `z:-1` under `isolation`; a child scaffold silently collapses
  absolutely-positioned overlays (the `.m-reactive` trap generalized).
- No `width: auto` on a `<canvas>` that a resize handler measures — canvas is a replaced element, so auto resolves to its
  attribute size and the two feed each other until the canvas grows unbounded. Canvas width is always an explicit length.
- No native Chromium pickers on any Stack surface, and no skeleton shimmer: the traveling gradient sweep is the loading-template
  tell — skeletons pulse (or hold static), never sweep. No lone spinner in an empty frame.
- No static-by-default interpretation of professionalism. Do not use the direct-interaction law to suppress enter-in animation,
  authored effects, or ambitious landing motion; and do not use expressive license to attach cursor-following tilt, elastic
  cards, or sprayed PowerPoint-style transitions where they explain nothing.

## Verification checklist (before handing off)

- [ ] Accepted brief evidence exists: primary user/context, outcome, critical journey and failure cost, truthful data/assets,
      runtime/input constraints, success evidence, and anti-goal.
- [ ] Register named (command vs ambient, decided by the scrim contract) and material chosen at sheet level to match density.
- [ ] One accent spend per screen; lit edges pass rim licensing; any bevel passes the physical-role test.
- [ ] Controls carry explicit heights; one control height per row/sheet.
- [ ] Every `[data-blur]` owner has no `[data-blur]` ancestor; standalone sibling owners are intentional and repeated tiny
      owners have named-target performance evidence.
- [ ] No `backdrop-filter` shipped to FiveM, no `color-scheme: dark` in FiveM NUI, no ghost-on-glass, no fx over gameplay, no orphan bloom.
- [ ] State contract proven: loading, empty, error, success, recovery, long copy, narrow widths.
- [ ] Every kicker, caption, overline, footer, status rail, and Mono label passes the information-value test: it answers a named
      user question, is not obvious or repeated nearby, and has a meaningful removal cost. Small ambient panels start with at most
      one secondary context line outside the main content.
- [ ] Focus-visible preserved. Reduced motion, reduced transparency, and increased contrast have stable Stack results where the
      target supports or explicitly exposes those modes; the default remains the intended high-craft experience.
- [ ] Every user-operated moving object answers immediately, stays interruptible, retargets from its live visible state, and
      survives reversal and rapid repeat without stale queued timelines or input locks.
- [ ] Spatial origin and kinetic profile (discrete / physical / inertial) are named where applicable. Expressive sequences have
      a purpose, a boundary, meaningful input response when input-driven, and a stable destination or fallback.
- [ ] Component construction stopped at the lowest sufficient layer; any headless primitive has one clear owner, a Stack-owned wrapper,
      complete keyboard/focus/dismissal behavior, and target-runtime evidence.
- [ ] Any external source has exact provenance/version/license/modifications recorded, improves a named user job over a simpler
      baseline, has its visible layer retokenized, and removes forbidden defaults.
- [ ] Primary journey was walked end to end with realistic content; recovery, 200% zoom/reflow, keyboard, screen-reader dynamic
      announcements, touch/coarse pointer, long strings/locales where applicable, and slow/failed media were evidenced.
- [ ] Performance targets are measurable and project-specific (loading/Web Vitals, payload, animation frame stability and memory
      on a named device/browser); results are recorded rather than described as a “budget.”
- [ ] `npm run check:canon` passes; the affected build passes.
- [ ] Desktop and mobile screenshots inspected by eye — composition over protocol is the final judge.
- [ ] Big-tier work (greenfield screens, medium-to-large reworks, landing pages): at least one independent judge subagent ran
  the **stack-judge** skill against the finished work and its report is in the handoff. Every P0 is fixed — hard runtime
  constraints and closed laws are never waivable. P1 findings are fixed unless upstream explicitly permits variation and the
  owner accepted that specific exception; record such exceptions in `workspace_design.md`, never in a code comment alone.

## Project map

- `DESIGN.md` — this file: the quick-reference contract (tokens, laws, decision rules).
- `stack.manifest.json`, `stack.catalog.json`, and `npm run check:canon` — machine-readable authority, register entries,
  proof dimensions, discovery sources, registry policy, and retired doctrine. `npm run scout -- --query "<job>"` searches the
  same catalog used by the browser; it never installs code.
- `AGENTS.md` — the sole canonical repo working rules for agents (read order, verification discipline, git etiquette).
- `landing-robots.md` — one cinematic marketing specimen documented as a reusable method, never a required page anatomy.
- `src/stack/` — the language and its one documentation site, served on port 4641. `/` is the approved Language curriculum;
  `/?view=library` is the searchable mixed-maturity Library with binding lifecycle/proof badges. Browser search and the CLI
  share `stack.catalog.json`.
- `public/r/registry.json` + `public/r/{name}.json` — shadcn-compatible distribution for approved, generalized, installable
  Library items only. Foundations, Applied, studies, and candidates stay reference-only.
- `stack-robotics/` — the standalone cinematic landing (Vite + React + TS, port 4642): scrub engine in `src/lib/scrub.tsx`,
  tokens vendored as the version-stamped canonical marketing subset in `src/styles/tokens.css`.
- `research/` — captured references (linear-reference/), Playwright capture scripts, and verification screenshots.
- `handover.md` — the running build journal: every round's decisions, gotchas, and verdicts, newest at the bottom.
  Historical evidence, not the contract — when it disagrees with this file, this file wins.
- Skills source of truth for AI Personal repository-owned skills: `~/code/ai-personal/skills/`; their entries under
  `~/.agents/skills/`, `~/.claude/skills/`, and the native-Windows equivalents are derived discovery copies installed from
  that repository. Unrelated skills may coexist in those roots. **stack-design** is the distribution layer
  (any agent in any folder resolves this repo through it; skill edits land in AI Personal only, while language edits land
  here and propagate by push/pull; vendored DESIGN.md copies carry a version + commit-hash header). **scroll-page** plans the
  story cadence and selects CSS, Motion, Anime.js, or a cinematic sequence; **scroll-cinematic** is the image-sequence specialist,
  not the default landing-page workflow.
- `src/legacy/` — the pre-Stack explorations (extraction gallery, crafting recreation, Aurora lab v1.x), kept but unmounted.
- Foundational sources: Linear (base restraint), Vercel (light tokens, stacked shadows), tgiann resources (HUD ergonomics).
  They remain compatible places to learn from; patterns are adapted through Stack rather than copied wholesale.

### What to copy, and what things are

The Language view and Applied chapters are the golden base: their approved vocabulary and job-shaped visual/composition
decisions are definitive direction. The Library is intentionally different: it may display badged candidates, which are useful
for prototyping but are not copy authority or shipping Stack. Proof is dimensional. `visual: approved` does not silently mean
production behavior, final motion, or FiveM/CEF runtime evidence. The map:

- **FiveM starting rule — survey Applied first.** For any game / NUI screen, open `GameSamples.jsx` (Applied / `#ingame`) or its
  live chapter before locking onto a single flagship. `FrostLayering.jsx` and `ClothingStore.jsx` are strong ambient composites,
  **not** the only things to copy. Every rendered screen in the chapter is approved visual/composition direction: ATM and interaction menu in
  `GameSamples.jsx`, ambient action + density proofs in `AmbientActions.jsx`, Basalt garage dissection + fleet, faction command,
  vehicle control, clothing store, Graphite settings takeover, toasts, and the milled-key / bevel specimens. Match the job, then
  copy that specimen's markup and CSS — do not invent a glass panel from tokens alone after skimming two files. Much of Applied
  predates explicit compound-motion design; static menu/popover entrances are baselines to improve, not bans on choreography.
- **Worked surfaces — inspect and reuse by matched job.** Product app → `ReleaseGate.jsx` + `release-gate.css` (the `.ro-*`
  product) as a validated operational exemplar; reuse its primitives and state rigor, and copy its topology only after the
  topology-match gate passes.
  FiveM command → `FactionTerminalPro.jsx`, `GarageFleet.jsx` (+ Basalt dissection), `SettingsTakeover.jsx`. FiveM ambient →
  the ATM / controls-on-glass and interaction menu in `GameSamples.jsx`, `FrostLayering.jsx` (vehicle panel / jump layering),
  `ClothingStore.jsx` (large two-sheet composite). SaaS landing → use `WatchdogLanding.jsx` + `watchdog.css` as the quality
  floor, never the default anatomy or creative ceiling. Cinematic/product-reveal or explicitly scroll-narrative marketing →
  study `stack-robotics/`; do not route ordinary landing work there merely because it should feel polished.
- **Studies — the verdict is canon; the arms are not.** A study's rendered default IS approved direction; what never ships is
  its losing comparison arm. `AmbientActions` (and its density panel) minted the ambient-action and rim-license
  laws — use the shipping ATM / Frost / clothing specimens for production markup; keep the A/B arms out of shipped UI.
  `StackProduct.jsx` / `sp-*` is the preserved Linear-to-Stack translation study; `PanelStudies`, `RadioShadowStudy`,
  `RadioRefinedStudy`, and `LiveEdge` show *why* a rule won. Their losing/comparison arms (`.is-flat-actions`,
  `.is-harmonized-actions`) are test-only and never ship. `.icon-glass.is-flat` is the one **retained** alternative — not
  deprecated: use it when restraint is genuinely warranted (a HUD where the world must dominate) or as an A/B control arm.
- **The foundation clause.** Experimentation for a special case is welcome on top of this base — a product may need something
  the site does not yet show, and the open personality knobs exist for exactly that. But the base itself is never redesigned
  ad hoc: extensions build on the foundation, they do not weaken or replace it. Creation is part of the workflow, not an
  exception to it — copy the vocabulary, compose the screen: a task with a matching specimen copies it; a new task gets a new
  composition built from the settled parts, and a genuinely new reusable pattern earns its place through the product overlay
  or an upstream proposal. When the user deliberately asks for Stack, deliver the language the site proves — not an
  improvisation in its general direction.
- **Preserved references — research until adapted and proven.** The source-matched components inside `AppliedProduct.jsx` and
  the `.linear-ref` blocks are kept for comparison. They may inform a new solution, but source-matched output stays research;
  task-shaped work becomes canonical only after it is adapted through Stack and proven in the full composition. Product work
  studies Release Gate's operational reasoning and state completeness, then composes for its own topology; `sp-*`
  demonstrates the translation method.
- **Retired — git history only.** The inventory Wells model, the glass temperature switch, in-game static fx, and the automatic
  optical-card SVG generator. Chromatic aberration is unverified rather than retired: off, noncanonical, and available only for
  a future single-case study.
