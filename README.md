<p align="center">
  <img src="docs/readme/readme-banner.svg" alt="Banner Game 1.0" width="100%" />
</p>

<h1 align="center">Game 1.0, Palm Oil Plantation Sim</h1>

<p align="center">
  <strong>Versi awal simulator perkebunan sawit 2D pixel art di Godot 4.x dengan C#.</strong><br>
  <em>Status arsip versi pendahulu, bukan rilis dan bukan demo yang bisa dimainkan dari halaman ini.</em>
</p>

## Konteks

Repo ini adalah iterasi awal eksperimen game simulasi perkebunan. Visi dan aturan mainnya ditulis pada `docs/PRD.md`. Build terakhir sudah dicoba dijalankan ulang untuk README ini dan gagal termuat, jadi yang didokumentasikan di sini adalah rancangan, struktur proyek, dan blocker buildnya, bukan janji bahwa loopnya playable.

## Rancangan pada PRD

Loop yang dirancang: tanam dan kelola pohon pada grid lahan, pantau siklus tumbuh, nutrisi, dan risiko penyakit, panen tandan buah segar saat fase produktif, pilih rute logistik darat atau sungai, jual berdasarkan harga CPO dan kualitas, lalu reinvestasi ke infrastruktur dan otomasi.

Siklus hidup pohon dirancang sebagai finite state machine lima state: Pre_Nursery, Vegetative, Productive, Pathogen_Infected, dan Deceased, tiap state dengan kontrak Enter, Update, Exit, dan evaluasi transisi.

Aturan khas rancangannya adalah degradasi 48 jam in-game: batch panen yang tidak sampai pabrik sebelum batas waktu nilainya menjadi nol. Komunikasi lintas modul dirancang lewat event bus SignalBus, dan parameter balancing disimpan sebagai data JSON tervalidasi schema.

Semua poin di atas adalah isi PRD. PRD adalah rencana, bukan bukti fitur selesai.

## Struktur Proyek

```text
Game-1.0/
├── project.godot                  # Godot 4.6, C#, viewport 1280x720
├── PalmOilPlantationSim.csproj    # Proyek .NET
├── Scenes/                        # Scene Godot
├── Scripts/                       # Audio, Core, FSM, Models
├── autoloads/                     # SignalBus, DatabaseManager, TimeManager, AudioManager
├── docs/PRD.md                    # Rancangan game
└── Workflows/                     # Catatan workflow proyek
```

Autoload yang terdaftar pada `project.godot`: SignalBus, DatabaseManager, GameClock, TimeManager, AudioManager, dan JsonSchemaHandler. Main scene yang ditunjuk adalah `scenes/main/Main.tscn`.

## Membuka Proyek

Prasyarat: Godot 4.6 edisi .NET atau Mono, karena proyek ini memakai C#, beserta .NET SDK yang cocok.

```bash
git clone https://github.com/RahmannCH/Game-1.0.git
cd Game-1.0
```

Buka `project.godot` dari Godot, biarkan editor mengimpor aset dan membangun solusi C#, lalu jalankan main scene.

Hasil percobaan 27 Desember 2026, Godot 4.6.stable.mono dan .NET SDK 8.0.428, mode headless pada salinan repo:

- Autoload `res://autoloads/DatabaseManager.cs`, `res://autoloads/TimeManager.cs`, dan `res://autoloads/AudioManager.cs` tidak ada di repo, folder `autoloads/` hanya berisi `SignalBus.cs`. AudioManager yang ada berada di `Scripts/Audio/`.
- Autoload SignalBus gagal diinstansiasi pada percobaan itu.
- Main scene yang ditunjuk `project.godot` adalah `res://scenes/main/Main.tscn`, sedangkan folder di repo bernama `Scenes/main/` dengan huruf kapital, jadi path itu tidak ketemu di filesystem yang peka huruf besar kecil.

Memperbaiki ketiganya adalah perubahan source terpisah di luar paket README ini.

Tidak ada screenshot gameplay pada README ini. Build dicoba dijalankan pada 27 Desember 2026 dengan Godot 4.6 edisi .NET dan .NET SDK 8.0.428, dan gagal sebelum main scene termuat, jadi tidak ada tangkapan layar yang layak ditampilkan sebagai bukti playable.

## Status dan Batasan

- Status: arsip versi awal, pendahulu eksperimen game perkebunan berikutnya.
- Tidak ada demo web, build rilis, atau tautan unduhan pada repo ini.
- Fitur pada PRD belum tentu seluruhnya terimplementasi, dan build saat ini gagal termuat karena autoload hilang dan path main scene tidak cocok huruf besar kecil, seperti dirinci di atas. Visual dan audio final memang dinyatakan non-goal fase pertama pada PRD.
- Provenance aset belum diaudit, jadi lisensi belum ditetapkan.

## Lisensi

Belum ditetapkan, menunggu audit provenance aset dan keputusan pemilik repo.
