# DompetKu — Pencatat Keuangan Pribadi

[![CI/CD](https://github.com/mfadlikurniawann-webdev/.NET---Dompetku/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/mfadlikurniawann-webdev/.NET---Dompetku/actions/workflows/ci-cd.yml)

Aplikasi web untuk mencatat pemasukan & pengeluaran bulanan, dibangun dengan **.NET 10** dan **Blazor WebAssembly**.
Berjalan 100% di browser (tanpa server), data disimpan di `localStorage`.

**Live demo:** https://mfadlikurniawann-webdev.github.io/.NET---Dompetku/

![Tampilan DompetKu](docs/screenshot.png)

## Fitur

- Tambah & hapus transaksi pemasukan/pengeluaran dengan validasi form
- Ringkasan bulanan: total pemasukan, pengeluaran, dan saldo
- Grafik pengeluaran per kategori (persentase) dan grafik pengeluaran harian
- Navigasi antar bulan
- Tombol "Isi data contoh" untuk demo cepat
- UI tema gelap dengan kartu kaca (glassmorphism), kursor custom, kartu miring 3D, dan animasi halus
- Responsif (desktop & HP) dan menghormati pengaturan `prefers-reduced-motion`

## Tech stack & konsep yang ditunjukkan

| Area | Yang dipakai |
|---|---|
| Bahasa / Framework | C# 14, .NET 10, Blazor WebAssembly |
| Arsitektur | Layered: `Core` (logika bisnis) terpisah dari `Web` (UI) |
| Desain | Repository pattern, Dependency Injection, interface, record, LINQ |
| Testing | xUnit — 33 unit test untuk service, kalkulasi, dan formatting |
| UI | CSS murni (tanpa framework), komponen Razor reusable, sedikit JavaScript untuk efek kursor |
| CI/CD | GitHub Actions: build → test → deploy otomatis ke GitHub Pages |

## Struktur project

```
DompetKu/
├── src/
│   ├── DompetKu.Core/                # Logika bisnis, TANPA ketergantungan UI
│   │   ├── Models/                   # Transaction, TransactionType, Categories, laporan
│   │   ├── Abstractions/             # ITransactionRepository (kontrak penyimpanan)
│   │   ├── Infrastructure/           # InMemoryTransactionRepository (untuk test)
│   │   └── Services/                 # TransactionService, TransactionAnalytics, Formatting
│   └── DompetKu.Web/                 # Aplikasi Blazor WebAssembly
│       ├── Components/               # BalanceCard, TransactionForm, TransactionList, CategoryBreakdown, Icon
│       ├── Pages/                    # Home, NotFound
│       ├── Services/                 # LocalStorageTransactionRepository
│       └── Program.cs                # Registrasi Dependency Injection
├── tests/DompetKu.Core.Tests/        # Unit test xUnit
├── .github/workflows/ci-cd.yml       # Pipeline CI/CD
└── global.json                       # Mengunci versi .NET SDK
```

## Menjalankan di komputer sendiri

Prasyarat: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/mfadlikurniawann-webdev/.NET---Dompetku.git
cd .NET---Dompetku

dotnet test                          # jalankan semua unit test
dotnet watch --project src/DompetKu.Web   # jalankan app + auto-reload saat kode diubah
```

Buka alamat yang muncul di terminal (contoh `http://localhost:5xxx`).

## Deploy

Deploy berjalan **otomatis**: setiap `git push` ke branch `main`, GitHub Actions akan
build, menjalankan test, lalu mem-publish ke GitHub Pages. Jika test gagal, deploy dibatalkan.

Pengaturan satu kali: **Settings → Pages → Build and deployment → Source: GitHub Actions**.

## Lisensi

MIT — lihat [LICENSE](LICENSE).
