# DompetKu — Pencatat Keuangan Pribadi

[![CI/CD](https://github.com/mfadlikurniawann-webdev/.NET---Dompetku/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/mfadlikurniawann-webdev/.NET---Dompetku/actions/workflows/ci-cd.yml)

Aplikasi web untuk mencatat pemasukan & pengeluaran, mengatur anggaran, dan melihat tren keuangan —
dibangun dengan **.NET 10** dan **Blazor WebAssembly**. Berjalan 100% di browser (tanpa server),
data disimpan di `localStorage`.

**Live demo:** https://mfadlikurniawann-webdev.github.io/.NET---Dompetku/

![Halaman depan DompetKu](docs/landing.png)

| Mode gelap | Mode terang |
|---|---|
| ![Dasbor mode gelap](docs/dashboard-dark.png) | ![Dasbor mode terang](docs/dashboard-light.png) |

## Fitur

**Halaman depan** — landing page dengan hero, fitur, cara kerja, teknologi, FAQ (bisa di-scroll, animasi muncul saat di-scroll).

**Aplikasi** (`/dashboard`, `/transaksi`, `/anggaran`, `/laporan`):

- **Dasbor** — saldo, pemasukan & pengeluaran dengan perbandingan bulan lalu, rasio tabungan,
  grafik pengeluaran harian, komposisi kategori, peringatan anggaran, transaksi terbaru
- **Transaksi** — tambah / ubah / hapus (dengan tombol *Urungkan*), pencarian, filter jenis/kategori/bulan,
  dikelompokkan per tanggal, ekspor CSV hasil filter
- **Anggaran** — batas bulanan per kategori dengan status *Aman / Hampir habis / Melebihi*
- **Laporan** — tren pemasukan vs pengeluaran 3/6/12 bulan (grafik + tabel), kategori terbesar,
  ekspor CSV, **backup & restore** JSON, hapus semua data
- **Mode gelap & terang** — mengikuti setelan sistem atau dipilih manual, tanpa "kedipan" saat memuat
- Data contoh 6 bulan sekali klik, responsif (navigasi bawah di HP), menghormati `prefers-reduced-motion`

## Tech stack & konsep yang ditunjukkan

| Area | Yang dipakai |
|---|---|
| Bahasa / Framework | C# 14, .NET 10, Blazor WebAssembly |
| Arsitektur | Layered: `Core` (logika bisnis murni) terpisah dari `Web` (UI) |
| Desain | Repository pattern, Dependency Injection, interface, record, LINQ, pure functions |
| Testing | xUnit — 90+ unit test (validasi, analitik, anggaran, CSV, backup, format) |
| Keamanan | Validasi di satu pintu (`CreateValidated`), validasi file backup, pencegahan *CSV injection* |
| Aksesibilitas | Palet grafik divalidasi aman buta warna, status selalu ikon + label, tabel alternatif grafik, navigasi keyboard |
| UI | CSS murni dengan design token (CSS variables) untuk 2 tema, komponen Razor reusable |
| CI/CD | GitHub Actions: build → test → deploy otomatis ke GitHub Pages |

## Struktur project

```
DompetKu/
├── src/
│   ├── DompetKu.Core/                # Logika bisnis, TANPA ketergantungan UI
│   │   ├── Models/                   # Transaction, Categories, BudgetStatus, MonthlyPoint, ...
│   │   ├── Abstractions/             # ITransactionRepository, IBudgetRepository
│   │   ├── Infrastructure/           # Repository in-memory (untuk test)
│   │   └── Services/                 # TransactionService, BudgetService, TransactionAnalytics,
│   │                                 # DataTransferService (CSV/backup), SampleData, ChartMath, Formatting
│   └── DompetKu.Web/                 # Aplikasi Blazor WebAssembly
│       ├── Layout/                   # LandingLayout (halaman depan), AppLayout (sidebar aplikasi)
│       ├── Pages/                    # Landing, Dashboard, Transaksi, Anggaran, Laporan, NotFound
│       ├── Components/               # Grafik, modal, meter anggaran, toast, toggle tema, ...
│       ├── Services/                 # Repository localStorage, ToastService, BrowserInterop
│       ├── wwwroot/js/app.js         # Tema, unduh file, efek scroll & kursor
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

dotnet test                               # jalankan semua unit test
dotnet watch --project src/DompetKu.Web   # jalankan app + auto-reload saat kode diubah
```

Buka alamat yang muncul di terminal (contoh `http://localhost:5xxx`).

## Deploy

Deploy berjalan **otomatis**: setiap `git push` ke branch `main`, GitHub Actions akan
build, menjalankan test, lalu mem-publish ke GitHub Pages. Jika test gagal, deploy dibatalkan.

Pengaturan satu kali: **Settings → Pages → Build and deployment → Source: GitHub Actions**.

## Lisensi

MIT — lihat [LICENSE](LICENSE).
