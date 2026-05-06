# Product Requirements Document (PRD)

## Project
Palm Oil Plantation Simulator (Godot 4.x, C#)

## Vision
Membangun simulator perkebunan sawit 2D pixel-art yang menggabungkan agronomi realistis, otomasi scripting ala Bitburner, serta ekonomi rantai pasok yang dinamis.

## Core Gameplay Loop
1. Tanam dan kelola pohon pada grid lahan.
2. Pantau siklus tumbuh, nutrisi, dan risiko penyakit.
3. Panen TBS saat fase produktif.
4. Pilih rute logistik (darat vs sungai) untuk pengiriman.
5. Jual hasil berdasarkan harga CPO global dan kualitas fraksi.
6. Reinvestasi ke infrastruktur, RAM mainframe, dan otomasi terminal.
7. Ulangi loop dengan skala yang lebih besar.

## FSM Palm Tree Lifecycle
- `Pre_Nursery`: bibit awal, pertumbuhan sangat sensitif.
- `Vegetative`: pertumbuhan biomassa, belum dapat dipanen.
- `Productive`: menghasilkan TBS, siap panen berkala.
- `Pathogen_Infected`: pohon terinfeksi, produktivitas menurun.
- `Deceased`: terminal state, tidak dapat dipulihkan.

FSM wajib berbasis interface dan tiap state mengimplementasikan kontrak yang sama untuk `Enter`, `Update`, `Exit`, serta evaluasi transisi.

## 48-Hour Degradation Rule (ALB/FFA)
- Setiap batch TBS yang dipanen memulai countdown 48 jam in-game.
- Jika batch tidak sampai ke pabrik sebelum batas waktu, batch dianggap terdegradasi.
- Nilai batch terdegradasi menjadi `$0`.
- Sistem wajib berbasis delta-time tick agar deterministik dan konsisten di seluruh modul.

## Decoupled Event-Driven Architecture Plan
- Semua komunikasi lintas modul wajib melalui Event Bus (`SignalBus`).
- Controller logic tidak boleh memanggil view/UI secara langsung.
- Modul utama:
  - `Autoloads`: singleton global (event bus, waktu simulasi).
  - `Scenes/Entities`: entitas gameplay (pohon, kendaraan, drone).
  - `Scenes/UI`: terminal console dan HUD.
  - `Data`: konfigurasi balancing dan schema JSON.
- Gunakan C# `event Action<...>` untuk broadcast state/simulasi:
  - tick simulasi
  - panen
  - degradasi
  - perubahan harga pasar

## Data-Driven Rules
- Semua parameter balancing disimpan di JSON (soil, growth, logistics, pricing).
- Validasi dilakukan dengan JSON Schema.
- Runtime membaca data terstruktur, bukan hard-coded magic numbers.

## Non-Goals (Phase 1)
- Visual final asset dan audio final.
- Sistem quest lengkap.
- Balancing ekonomi final.
