# XD11 — Analisis aturan Change Order Number

**22 Desember 2026 · Keputusan final untuk implementasi**

**Hasil review 1–5.** Satu kandidat hanya boleh digunakan dalam satu transaksi. Semua pilihan harus memiliki Part No yang sama dengan satu Supplier Plant Code. Hold berlaku per case. Tanggal dan status mengikuti DR pada masing-masing tahap. Pengguna boleh memilih beberapa customer order pengganti sekaligus.

Bagian 1–2 merekam perilaku prototipe. Bagian 3–4 menjelaskan keputusan final untuk FIFO, kuantitas case yang di-hold dan pemakaian kandidat dalam satu transaksi. Gunakan [requirement XD11](../specs/change-order-number.md) berstatus `ready` sebagai acuan implementasi. §5 mencatat perbedaan dengan kode yang tersedia saat review.

## 1. Cakupan dan data yang diperiksa

Sumber utama adalah `XD11_Simulasi_ChangeOrderNumber.xlsx` versi 21 Desember 2026. Pembandingnya adalah `DR_XD11_UISS_Screen_ChangeOrderNumber (1).xls` revisi 0.1, spesifikasi XD11 dan berkas proyek di §5. Nomor baris mengacu pada Excel. **A** berarti detail instruksi `TB_R_INSTRUCTION_D`. **B** berarti kontrol order `TB_R_H0253_ORDER_CONTROL_PRE`.

| Sheet | Isi dan batas bukti |
| --- | --- |
| Read Me 5–39 | Tujuan, legenda, keputusan D1–D4, sumber dan asumsi. Menurut penulis, hasil berasal dari prototipe web. Kuning menandai perubahan, hijau menandai baris baru. Perbandingan di bawah menggunakan nilai sel. |
| Master Data 4–50 | Empat order lama, tiga kandidat, dua PO, kemasan 2 unit per case, 16 label dan konfigurasi status. Kandidat baru masuk pada langkah 3. PO kedua dan sebagian label adalah data simulasi. |
| Flow 4–215 | Enam langkah, data sebelum dan sesudah perubahan, serta hasil percobaan ulang. |
| Error Cases 2–94 | Sepuluh kondisi gagal, urutan validasi, pesan, dan dampak pada data. |
| Scenario Checklist 4–23 | 19 skenario dengan hasil yang diharapkan. Kolom Actual dan Pass/Fail seluruhnya kosong. |

Seluruh nilai bersifat statis. Pemeriksaan ini mencocokkan data antarsheet dan membandingkan aturan dengan kode sumber. Tidak ada pengujian aplikasi atau database aktif. Berkas checklist terpisah dan kode prototipe TypeScript yang disebut di Read Me tidak ditemukan di proyek ini.

### Perjalanan data

| Langkah dan acuan Flow | Perubahan yang dicontohkan |
| --- | --- |
| 1 · 4–32 | XD09 membaca order aktif dengan `ORDER_STATUS = 7` dan `PO_MAPPED_FLAG` kosong. Urutan tanggal terbaru lalu nomor order menaik. Satu order masuk ke PO pertama yang mencukupi tanpa dipecah. PO `A7501272` menampung 12 unit part `52119BZV60` dalam 6 case. A berisi satu baris per unit. B ditandai `Y`. |
| 2 · 35–64 | Pada 23 November, XD10 memeriksa kesiapan, hold, FIFO dan label. Enam case masuk ke ASN `52383M2026001`. Semua 12 detail ditandai sudah submit, sisa PO turun dari 12 ke 0, label terpakai dan `B.PO_MAPPED_FLAG` menjadi `1`. |
| 3 · 67–116 | Pada 24 November, XD08 mencatat pembatalan O1–O4 dan menerima R1–R3. XD09 memetakan 14 unit ke PO simulasi `A7501290`. XD10 menahan 7 case kandidat. Setelah status received dan Re-Map, simulasi melepas PO serta manifest, mempertahankan hold, case dan urutan detail. Perbedaan dengan proyek dijelaskan di §5. |
| 4 · 119–134 | Search menghasilkan G1–G4. Expand menampilkan daftar R1–R3 yang sama untuk setiap baris. |
| 5 · 137–208 | G1 dipasangkan dengan R1. Grid dimuat ulang memakai kriteria yang sama, tanpa pesan sukses. |
| 6 · 211–215 | G1 dipasangkan lagi dengan R1. M02 muncul dan data tetap seperti langkah 5. |

### Rekonsiliasi per order

| Ref | Customer Order | Destination | Item | Unit | Case No setelah langkah 3 | Peran |
| --- | --- | --- | --- | ---: | --- | --- |
| G1 / O1 | S1036022 | 9790110 | 0001 | 4 | 50111XDZ, 50111XEA | Batal |
| G2 / O2 | S1036023 | 9790110 | 0001 | 4 | 50111XEB, 50111XEJ | Batal |
| G3 / O3 | ID1H6144 | 9722D88 | 0006 | 1 | 50111X2N | Batal |
| G4 / O4 | ID1H6171 | 9722D88 | 0010 | 3 | 50111X2N, 50111XB9 | Batal |
| R1 | S1036097 | 9790110 | 0001 | 4 | 50111XEP, 50111XER | Kandidat |
| R2 | S1036098 | 9790110 | 0001 | 2 | 50111XES | Kandidat |
| R3 | S1036026 | 9790110 | 0001 | 8 | 50111XEK, 50111XEL, 50111XEM, 50111XEN | Kandidat |

Hasil penjumlahan cocok dengan 12 unit lama dan 14 unit kandidat. G3 dan G4 berbagi `50111X2N`, sehingga jumlah case unik order lama enam. Seluruh order lama bertanggal 11 November 2026 dan ketiga kandidat 13 November 2026. Semuanya memakai part dan supplier/plant yang sama. Hanya R2 memakai serial `5000001`. Serial lainnya `0000001`.

## 2. Aturan yang tegas dalam simulasi

- **D1 dan D3 · Hold.** XD10 menulis `A.HOLD_STS = '1'` pada detail kandidat yang belum submit. Order lama sudah submit dan tidak di-hold. XD11 mempertahankan hold, kolom order asli, PO, case dan ASN. Lihat Read Me 26, 28, 38 dan Flow 68–73, 139–162.
- **Search.** Ambil detail yang sudah submit dengan order lama berstatus `B.UPD_STATUS = '2'`. ASN lengkap, potongan `M2026` dan ASN kosong masing-masing memberikan empat baris. Kelompokkan berdasarkan ASN, PO, part dan baris order lama. Gabungkan Case No, jumlahkan `PO_QTY` untuk Case QTY dan `ORDER_STATUS_QTY` untuk Order Qty (Cancel). Urutkan tanggal order lama menaik. Lihat Flow 120–128.
- **D4 · Expand.** Syarat tertulis adalah `B.ORDER_STATUS = '6'` atau `B.UPD_STATUS = '6'`, disertai keberadaan detail A milik kandidat yang di-hold. Daftar tidak disaring menurut part, ASN, PO atau order lama yang dibuka. Nomor kandidat berasal dari `CUSTOMER_ORDER_NO`. Lihat Read Me 29 dan Flow 122, 130–134.
- **Pilihan.** Pengguna mencentang baris utama dan kandidat. Satu atau beberapa baris utama dapat menuju satu kandidat. SC-16 menerima G1 + G2 → R3 (4 + 4 = 8). SC-17 menerima G3 + G4 → R1 (1 + 3 = 4) meskipun pelanggan, destination dan item berbeda. Keduanya dimulai dari langkah 4 secara terpisah.
- **D2 · Penandaan.** Periksa dan tandai B milik order lama. Pada keberhasilan, isi enam kolom pengganti di seluruh detail A terkait, tandai A dan B lama dengan `CANCEL_MAPPED_FLAG = '1'`, lalu catat pengguna dan waktu di `CHANGED_BY` dan `CHANGED_DT`. A dan B kandidat tetap. Lihat Read Me 27 dan Flow 138–162.
- **Pemeriksaan snapshot.** Dari 26 detail A, hanya #1–#4 berubah. Dari tujuh baris B, hanya O1 berubah. G1 menjadi `Already Change`, tiga lainnya tetap `Not yet Change`. Nilai `CHANGED_BY` A sudah sama sebelum dan sesudah karena kedua aksi dilakukan Ali R. Lihat Flow 76–82, 91–116, 166–179, 183–208.

### Urutan validasi dan hubungan dengan spesifikasi

Kode M01–M05 di bawah mengikuti simulasi. Nomor lokal dalam spesifikasi berbeda. Jika satu pemeriksaan gagal, **sistem tidak menyimpan perubahan pada baris mana pun dalam pilihan tersebut**. EC-06 menunjukkan G2 tetap utuh saat G1 gagal.

| Urutan | Pemicu dan isi pesan | Error Cases | Scenario Checklist | Padanan spesifikasi |
| --- | --- | --- | --- | --- |
| 1 · M01 | Baris utama atau kandidat belum dipilih. `Please select at least 1 record data!` | EC-01, EC-02 | SC-09, SC-10 | M1 |
| 2 · M02 | A lama sudah ditandai. `Data Already Replacement with Order No {0} and Destination {1}` menyebut **pengganti yang telah tersimpan**, misalnya S1036097 / 9790110, termasuk saat pilihan baru berbeda. | EC-05–07 | SC-08, SC-14, SC-15 | M3 |
| 3 · M03 | B lama sudah ditandai meski A belum. `Data Already Use Replacement for Order No {0} and Destination {1}` menyebut **order lama**, misalnya S1036023 / 9790110. | EC-08 | SC-13 | M5 untuk kontrol order lama. Larangan penggunaan ulang kandidat diperiksa terpisah. |
| 4 · M04 | Total kuantitas pembatalan berbeda dari kuantitas kandidat. `Cancellation quantity does not match the replacement quantity` | EC-03, EC-04 | SC-11, SC-12 | M6 |
| Search / Expand · M05 | Tidak ada hasil atau kandidat. `MNSPSTD006E : No Data Found` | EC-09, EC-10 | SC-18, SC-19 | M0 |

SC-01–03 mencakup persiapan, SC-04–06 mencakup pencarian dan kandidat, SC-07 mencakup perubahan pertama, SC-16–17 mencakup penggabungan order. Dua pesan spesifikasi untuk order yang belum batal (M2) dan pengganti yang tidak lagi valid (M4) tidak muncul di urutan validasi simulasi.

## 3. Keputusan review dan skenario uji

### 1. Kandidat hanya boleh digunakan dalam satu transaksi

Setelah G1 → R1 berhasil, G2 → R1 harus ditolak meski kuantitasnya sama. Beberapa order lama boleh berbagi satu kandidat dalam transaksi yang sama seperti SC-16. Jika dua pengguna mencoba memakai R1 bersamaan, hanya satu transaksi boleh berhasil.

Pada Flow 167, 174, 177, 187–190 dan 195–198, flag G2 dan O2 masih kosong, R1 masih di-hold dan berstatus 6. SC-08 hanya mengulang G1. Karena itu pemeriksaan order lama pada prototipe belum cukup untuk mencegah G2 menggunakan R1. Keputusan final menambahkan `B.REPLACEMENT_USED_FLAG` untuk kandidat, terpisah dari `B.CANCEL_MAPPED_FLAG` pada order lama.

Expand menyembunyikan kandidat terpakai. Change Order No memeriksa kembali pemakaian kandidat serta status dan detail hold sebelum menulis. Semua pemeriksaan, pembaruan detail, audit dan penandaan berada dalam satu transaksi. Jika transaksi lain sudah memakai kandidat, tolak seluruh pilihan dengan M7. Jika penyimpanan gagal, semua perubahan dari transaksi itu dibatalkan. Lihat AC19 dan AC26–AC28.

### 2. Part No sama dan satu Supplier Plant Code

Semua order yang dipasangkan harus memiliki Part No yang sama. Satu Part No mengacu pada satu Supplier Plant Code. D4 menjelaskan daftar kandidat prototipe. Aturan kecocokan part tetap berlaku saat memproses pilihan. Uji kandidat dengan kuantitas sama tetapi part berbeda (AC20).

SC-17 memasangkan G3 dan G4 dengan R1 meskipun pelanggan serta destination berbeda. Part tetap `52119BZV60`, supplier `5011` dan plant `1`. Kesamaan nomor PO tidak menjadi syarat tambahan. Untuk transaksi lintas PO, pertahankan identitas tiap PO. [Submit ASN XD10](../../../../Database/EA021_DB/dbo/Stored%20Procedures/SP_XD10_SUBMIT_ASN.sql) sudah mengurangi sisa kuantitas PO. XD11 tidak menguranginya lagi (AC30).

### 3. Tanggal dan status mengikuti DR

Saat Expand, periksa hold pada case milik kandidat dan salah satu syarat status pada **Operation Desc** 40–41. Saat Change Order No, gunakan syarat pada baris 50–70. Nama `UPDATE_STS` dan `UPD_STS` pada DR dipadankan dengan `UPD_STATUS` di tabel B.

| Kondisi kandidat yang di-hold | Expand menurut Flow 122 | Syarat status saat simpan menurut DR Operation Desc 67–68 |
| --- | --- | --- |
| `ORDER_STATUS = 7`, `UPD_STATUS = 6` | Muncul | Memenuhi |
| `ORDER_STATUS = 6`, `UPD_STATUS` kosong | Muncul | Tidak memenuhi |
| `ORDER_STATUS = 7`, `UPD_STATUS` kosong | Tidak muncul | Memenuhi syarat status saja |

Saat menyimpan, setiap order lama harus tetap memiliki `UPD_STATUS = '2'` (M2 jika gagal). Setiap pengganti harus memenuhi syarat status saat simpan dan memiliki `ORDER_DT` lebih baru dari tanggal order lama yang digantikannya (M4 jika gagal). Tanggal yang sama ditolak. Untuk pilihan ganda, kegagalan satu pasangan membatalkan seluruh perubahan. Lihat AC11–AC14 dan AC18.

### 4. Hold berlaku per case

Jumlahkan `A.ORDER_STATUS_QTY` dari detail milik kandidat pada case yang di-hold (`HOLD_STS = '1'`). Abaikan unit order lain dalam case yang sama. Jika tidak ada unit yang memenuhi syarat, kandidat tidak tampil. `PO_QTY` bisa bernilai nol setelah Re-Map. Lihat AC23–AC25.

| Case R1 | Unit yang dapat dipakai | Hasil |
| --- | ---: | --- |
| Tidak ada yang di-hold | 0 | R1 tidak muncul. |
| Hanya 50111XEP atau 50111XER | 2 | Dapat menggantikan 2 unit. Untuk pembatalan 4 unit tanpa kandidat tambahan, tampil M6. |
| Keduanya di-hold | 4 | Dapat menggantikan 4 unit. |

Penanda sekali pakai berlaku pada baris order kandidat. Setelah transaksi berhasil memakai R1 sebanyak 2 unit, menahan case R1 yang lain tidak membuat R1 tersedia kembali. Jika cakupan hold berubah setelah Expand dan sebelum penyimpanan, batalkan transaksi dengan M4.

### 5. Beberapa order pengganti boleh dicentang sekaligus

Satu atau beberapa order lama dapat diproses dengan satu atau beberapa kandidat. Bandingkan total unit di kedua sisi dan hitung setiap kandidat satu kali. Gunakan urutan FIFO untuk setiap sisi, terlepas dari urutan centang. Urutkan `ORDER_DT`, lalu `CUSTOMER_ORDER_NO`, lalu `SEQ_NO` secara menaik. Gunakan bagian kunci lain untuk memecahkan urutan yang sama. Pasangkan unit berdasarkan posisi. Validasi tanggal pada setiap pasangan. Lihat AC21, AC22 dan AC29.

| Pilihan order lama | Pilihan pengganti | Hasil yang diharapkan jika syarat lain terpenuhi |
| --- | --- | --- |
| 4 | 2 + 2 dari dua kandidat berbeda | Berhasil (AC15, contoh tambahan). |
| 4 | 2 + 3 | Tolak seluruh perubahan dengan M6 (AC17). |
| 4 + 4 | 8 | Berhasil (SC-16). |
| 4 + 4 + 1 + 3 | 8 + 4 | Total 12 unit di kedua sisi. Satu transaksi memakai R3 dan R1 sesuai urutan FIFO. |

**Contoh FIFO dari data langkah 4.** Pada contoh 12 unit, tanggal di masing-masing sisi sama. Di sisi lama, urutan Customer Order adalah G3, G4, G1, G2. Di sisi pengganti, `S1036026` (R3) mendahului `S1036097` (R1). R3 mengisi G3 (1), G4 (3) dan G1 (4). R1 mengisi G2 (4). Hasilnya berbeda dari menjalankan SC-16 lalu SC-17 sebagai dua transaksi terpisah. Keduanya tetap mencakup 12 unit.

Jika satu order lama terbagi ke beberapa pengganti seperti pada DR **Simulasi** 34–37, setiap `SEQ_NO` menerima satu pengganti. Contoh AC22 menunjukkan perpindahan kandidat di tengah satu order lama.

Sebagai pembanding, berikut enam kombinasi yang cocok jika hanya satu kandidat dipilih dari data langkah 4.

| Kandidat | Kombinasi yang cocok secara aritmetika | Cakupan hasil sukses |
| --- | --- | --- |
| R1 · 4 | G1, G2, G3 + G4 | G1 tercantum di SC-07, G3 + G4 di SC-17. G2 sendiri belum dicontohkan sukses. |
| R2 · 2 | Tidak ada kombinasi baris utuh | Hanya menjadi contoh gagal. |
| R3 · 8 | G1 + G2, G1 + G3 + G4, G2 + G3 + G4 | Hanya G1 + G2 di SC-16. |

### Keputusan 6–10 · Pencarian, pelaporan dan konsistensi data

| Area | Keputusan untuk implementasi | Alasan |
| --- | --- | --- |
| 6. Cakupan Search | Tampilkan semua order yang sudah masuk ASN sesuai filter, termasuk Receive. Hanya order Cancel dapat diganti. | DR **DS** 38–43 menampilkan kedua status. Pada data simulasi, empat order lama memang sudah batal. |
| 7. Filter dan grid | ASN mendukung pencarian sebagian. Created Date mengacu ke tanggal pembuatan detail dan kedua batas wajib. Gunakan Status Original dan Status Replacement. Tidak ada kolom Case QTY tersendiri. | DR **DS** 8, 14, 97 dan **Operation Desc** 13–30. Gunakan nilai awal tanggal dari konfigurasi. Batas yang belum dikonfigurasi diisi pengguna. |
| 8. Quantity pengganti | Tampilkan satu rincian per pasangan. Hitung total pengganti per identitas kandidat yang berbeda. Hitung kontribusi per order dari unit detail lama yang dialokasikan. | Di Flow Z183:Z186, nilai 4 tersimpan empat kali, tetapi grid R166 menampilkan 4. SC-16 memakai satu kandidat 8 unit untuk dua order. |
| 9. Data tidak seragam | Jika salah satu detail sudah diganti, tolak seluruh pilihan dengan M3. Jika identitas kontrol tidak unik, hentikan dengan M10. | Pemeriksaan terpisah mencegah detail lama tertimpa atau dihitung ganda. |
| 10. Clear dan Download | Clear aktif hanya ketika ada hasil. Clear mengembalikan filter awal dan menghapus semua pilihan. Ekspor centang grid utama lintas halaman atau semua hasil jika tidak ada centang utama. | Ikuti **Gen Desc** 27–29 serta **Operation Desc** 93–94. |

## 4. Ringkasan keputusan dan cakupan uji

| Ref | Aturan final | Kriteria penerimaan |
| --- | --- | --- |
| K1 | ASN sebagian atau kosong, rentang Created Date inklusif. | AC02, AC33 |
| K2 | Dua kolom status dan Customer Order dari nomor order. | AC03–AC04 |
| K3 | FIFO pada kedua sisi, cek tanggal per pasangan, batalkan seluruh transaksi jika satu syarat gagal. | AC11–AC18, AC21–AC22, AC27, AC29, AC34 |
| K4 | Hanya case yang di-hold menambah kuantitas. Part dan supplier/plant sama. Saldo PO tetap. | AC20, AC23–AC25, AC28, AC30 |
| K5 | Penanda kandidat terpisah, satu kali penggunaan dan perlindungan terhadap penyimpanan bersamaan. | AC06, AC19, AC26–AC27 |
| K6 | Clear dan Download mengikuti grid utama. | AC09–AC10 |
| K7 | Pengaitan harus unik. Catat audit dan cegah penghitungan ganda. | AC08, AC31–AC32 |

## 5. Perbedaan dengan proyek dan data uji

- **Kolom flag.** Definisi [A](../../../../Database/EA021_DB/dbo/Tables/TB_R_INSTRUCTION_D.sql) memuat enam kolom pengganti dan `REPLACEMENT_STS`. Gunakan `REPLACEMENT_STS` untuk menandai detail lama. Pada [B](../../../../Database/EA021_DB/dbo/Tables/TB_R_H0253_ORDER_CONTROL_PRE.sql) dibutuhkan `CANCEL_MAPPED_FLAG` untuk order lama dan `REPLACEMENT_USED_FLAG` untuk kandidat. Keduanya belum tersedia di definisi proyek. Ini menjelaskan perbedaan dari contoh prototipe yang membiarkan B kandidat tetap utuh.
- **Identitas order.** Kunci B juga mencakup `CUSTOMER_CD` dan `ORDER_TIME` yang tidak disimpan di A. A membedakan supplier, plant dan `SEQ_NO`. Dua order B dapat memiliki enam atribut tampilan yang sama. Pengaitan yang tidak unik berisiko menggandakan kuantitas atau menandai lebih dari satu order.
- **Re-Map.** [Hold Case XD10](../../../../Database/EA021_DB/dbo/Stored%20Procedures/SP_XD10_HOLD_CASE.sql) hanya menahan detail yang belum submit. [ReMap dari XD10](../../SQL/ASN/AsnCrossDockCreation/ReMap.sql) memanggil [XD09](../../../../Database/EA021_DB/dbo/Stored%20Procedures/SP_XD09_MAPPING_CUSTOMER_ORDER_PO.sql). Prosedur itu membaca order aktif dengan `PO_MAPPED_FLAG` kosong, mempertahankan detail hold dan memperhitungkan PO yang sudah dipakai. Flow 70–72 dan 80–82 mengharapkan PO dilepas dari 14 detail dan `B.PO_MAPPED_FLAG` kembali kosong. Langkah pelepasan tersebut belum terlihat pada jalur ini. Pemeriksaan PO pada [Create ASN](../../../../Database/EA021_DB/dbo/Stored%20Procedures/SP_XD10_CREATE_ASN_CHECK.sql) baris 17–30 juga mensyaratkan detail sudah submit, sedangkan kandidat di simulasi belum submit. Pastikan prasyarat SC-03 sebelum memakai hasilnya untuk menguji XD11.
- **Nomor ASN dan case.** Read Me 35–37 menyatakan ASN `52383M2026001` dipertahankan dari DR. Contoh hasil generator prototipe adalah `5011123B26001`. [Submit ASN](../../../../Database/EA021_DB/dbo/Stored%20Procedures/SP_XD10_SUBMIT_ASN.sql) membentuk nomor berdasarkan pemilik, tanggal, konfigurasi bulan dan urutan. Gunakan nomor hasil submit saat uji menyeluruh. Pembagian case versi simulasi memang berbeda dari DS.
- **Tanggal dan kelengkapan contoh.** Flow G87 mencantumkan tanggal pengiriman header kandidat 23 November, sedangkan Master Data M18 mencantumkan 26 November untuk PO kedua. Asal tanggal header setelah PO dilepas perlu dijelaskan bila dipakai sebagai kriteria uji. Di Error Cases, aksi EC-09 kosong pada B79. ASN uji tersedia di B80.

**Status verifikasi.** Spesifikasi siap diimplementasikan. AC01–AC34 merupakan kriteria penerimaan. Hasil pengujian aplikasi dan perubahan skema berada di tahap implementasi.
