# /create-fsm-states

## Tujuan
Menghasilkan seluruh kelas FSM untuk entitas pohon sawit secara cepat, konsisten, dan decoupled sesuai kontrak `IPlantState`.

## Input Wajib
- Namespace root (default: `PalmOilSim`)
- Folder target state (default: `Scripts/FSM/TreeStates`)
- Daftar state:
  - `PreNurseryState`
  - `MainNurseryState`
  - `VegetativeState`
  - `ProductiveState`
  - `PathogenInfectedState`
  - `DeceasedState`

## Langkah Workflow
1. Validasi keberadaan interface `IPlantState` dan base context `FSMBase`.
2. Generate file per state dengan struktur method:
   - `Enter(PlantContext ctx)`
   - `PerformAndTransition(PlantContext ctx, double delta)`
   - `Exit(PlantContext ctx)`
   - `GetGrowthModifier()`
   - `CanHarvest()`
   - `IsVulnerableToPathogen()`
3. Inject publish event ke `SignalBus.Dispatch_PlantStateChanged(...)` pada `Enter()`.
4. Tambahkan logika transisi deterministik berbasis umur, kesehatan, dan infeksi.
5. Generate `TreeStateFactory.cs` untuk mapping enum -> class state.
6. Generate/Update test scaffold:
   - `Tests/FSM/TreeStateTransitionTests.cs`
   - Verifikasi transisi normal, infeksi, dan terminal state.

## Aturan Kualitas
- Satu file satu state class.
- Tidak boleh ada referensi langsung ke View/UI.
- Seluruh komunikasi lintas sistem via `SignalBus`.
- Semua state harus idempotent terhadap `Enter()` ganda.

## Output
- 6 file state baru/terbarui.
- 1 file factory.
- 1 file test scaffold.

## Perintah Invoke
`/create-fsm-states`
