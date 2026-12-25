# XD10 — ASN Cross Dock Creation

Kajian ini membandingkan `DR_XD10_UISS_Screen_ASNCrossDockCreation.xls` dengan implementasi MVC5 dan keputusan di `XD10_Dev_Brief_NET48_MVC5.md`. Nomor Figure merujuk ke sheet **Screen Layout**.

## Perubahan layar

| Acuan DR | Temuan dan perbaikan |
| --- | --- |
| Figure 1–2, Gen Desc baris 13–18 dan 47–52, Operation Desc baris 123 | Sebelumnya menu dan Clear menjalankan Search. Sekarang keduanya menampilkan header, pesan MNSPSTD006E dan pager 0 baris. Clear membatalkan Search yang masih berjalan dan mengembalikan filter ke nilai awal. Navigasi nonaktif saat kosong. |
| Figure 3, Item Desc baris 18–31 | Tombol pencarian di kanan, Hold dan Un-Hold part untuk TMMIN di atas grid dan Create ASN di bawah pager. Tanggal tampil dalam format yyyy-MM-dd. Angka rata kanan. |
| Figure 4, Item Desc baris 33–44, Operation Desc baris 60–88 | Panah Action membuka detail tepat di bawah baris yang dipilih. TMMIN melihat kode dan nama Destination, Customer Order No, Order QTY, PO dan Hold Status per detail. Tombol Hold detail memperbarui pasangan CASE_NO dan CUSTOMER_ORDER_NO. Setelah berhasil, detail tetap terbuka. |
| Figure 5, Item Desc baris 47–53 | Supplier hanya menerima pilihan case, Case No, QTY, Remaining QTY, PO No dan PO Status. SP menghitung status dari PO_STS. Detail tanpa PO atau manifest dan detail yang di-hold disaring. Hold part tetap terlihat pada header dan mencegah Create maupun Submit. |
| Figure 6, Item Desc baris 55–88 | Form dua kolom, satu tombol Generate Case Label, dan panah untuk membuka rincian PO dan manifest per case dan part. Download Case Label tetap tersedia sesuai Gen Desc baris 30. Back tetap tersedia untuk kembali ke daftar. |

## Selisih yang masih perlu diperhatikan

| Area | Dampak |
| --- | --- |
| Route dan Rit | Contoh query di Item Desc dekat baris 61 memakai TB_R_DRIVER_DATA berdasarkan tanggal, dock, pemilik dan prioritas TL_TYPE D/M. SP_XD10_CREATE_ASN_CHECK memeriksa route dan RUNSEQ lalu memakai nilai header sebagai cadangan. GetRouteRits.sql dan validasi Submit memakai TB_R_ORDER_ASSIGNMENT. Bila data kedua sumber berbeda, daftar pilihan dapat berbeda dari DR. |
| Urutan validasi Submit | Operation Desc baris 97–108 meminta pemeriksaan label terpakai sebelum konfirmasi. Saat ini dialog muncul lebih dulu. SP_XD10_SUBMIT_ASN memeriksa ulang label dalam transaksi sebelum menyimpan dan dapat mengembalikan M07. |
| Lebih dari satu PO | SP_XD10_EXPAND menampilkan MIN(PO_NO) per kelompok. Jika satu kelompok memuat beberapa PO, QTY mencakup semuanya tetapi hanya satu nomor yang terlihat. Item Desc mengacu pada PO berbeda, sedangkan brief §2.4.3 menghendaki satu baris per case dan baris customer order untuk TMMIN, atau per case untuk supplier. |
| PDF | Figure 7 menunjukkan label horizontal dengan dock besar di kanan barcode. Generator PDF saat ini mengikuti brief A16, A6 potret dengan dock di bawah barcode. |

## Keputusan saat acuan berbeda

- Pencarian hanya memakai Part No (teks sebagian) dan Submit ASN Status (pilihan jamak). Keduanya opsional. Advanced Search dinonaktifkan. Search mencakup semua tanggal pengiriman, sedangkan Delivery Date, Route dan Rit tetap digunakan saat Create ASN.
- Status header berasal dari TB_R_INSTRUCTION_H. Status detail berasal dari TB_R_INSTRUCTION_D. Sesuai brief D1 dan XD09, nilai 1 tampil sebagai **1 - Yes** dan NULL sebagai **2 - No**. Untuk Submit ASN Status, sheet TB_M_SYSTEM memakai **0 - Not Yet Ready**, meskipun gambar menunjukkan **3 - Not Ready**.
- Baris tanpa case tetap terlihat bagi TMMIN. Pemilihan hanya tersedia jika CASE_NO ada. QTY mengikuti SUM(PO_QTY) sesuai Item Desc dan brief A2. Tanpa PO, QTY bernilai 0 dan sisa ada di Remaining QTY.
- XD10 memakai TB_R_CASE_LABEL_POOL untuk label. SP ASN02 tetap terpisah.

## Cara mengecek di database uji

Gunakan [panduan simulasi XD10 dan XD09](../../../../Database/EA021_DB/TestData/README.md). Cari part **XD10SIM001** tanpa mengisi tanggal, lalu buka Action. Cek akun 1000 dan 5238 secara terpisah. Jika hanya kode Destination yang terlihat, cek ketersediaan nama di TB_M_H0125_DESTINATION untuk kode yang sama.
