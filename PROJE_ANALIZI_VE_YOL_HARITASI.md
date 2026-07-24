# 🕵️‍♂️ Dedektif Oyunu (Animasyonlu) - Detaylı Proje Analizi ve Geliştirme Yol Haritası

Bu rapor, **Dedektif-Oyunu-Animasyonlu** projesi için hazırlanmış kapsamlı bir mimari analiz, teknoloji seçimi rehberi ve adım adım geliştirme yol haritasıdır.

---

## 1. Mevcut Repo ve Başlangıç Durum Analizi

Deponuz (Repository) şu an için başlangıç seviyesindedir:
1. **`.gitignore`**: Unity oyun motoruna tamamen uyumlu ve optimize edilmiş bir şablon içeriyor. Bu da projenin **Unity** kullanılarak geliştirileceğinin kesin bir göstergesidir.
2. **`README.md`**: Yalnızca proje başlığını barındıran sade bir dosya konumundadır.

### 🚀 Sizin İçin Yaptığımız Hazırlıklar
Projeyi sıfırdan hayata geçirmenizi kolaylaştırmak için endüstri standartlarında bir **klasör yapısı** oluşturduk ve **en kritik temel C# script'lerini** yazdık. Repo içerisinde şu an şu yapıyı bulabilirsiniz:

*   **`Assets/Scripts/Core/GameManager.cs`**: Oyun durumlarını (Menü, Keşif, Sorgu, Bulmaca vb.) yöneten merkezi Singleton sınıfı.
*   **`Assets/Scripts/Clues/Clue.cs`**: İpuçlarını tanımlayan, veri odaklı (ScriptableObject) yapı.
*   **`Assets/Scripts/Clues/ClueManager.cs`**: Bulunan ipuçlarını hafızada tutan ve deftere kaydeden yönetim script'i.
*   **`Assets/Scripts/Clues/InteractiveObject.cs`**: Haritada tıklanabilir nesnelerin animasyonlarını tetikleyen ve ipucunu oyuncuya kazandıran interaktif nesne yapısı.
*   **`Assets/Scripts/Dialogue/DialogueManager.cs`**: Karakter animasyonları ile senkronize çalışan, daktilo efektli (Typewriter) gelişmiş diyalog sistemi.

---

## 2. Oyun Türü ve Konsept Tasarımı (Concept Design)

"Animasyonlu Dedektif Oyunu", görsel zenginliği yüksek, oyuncunun ipuçlarını arayıp şüphelileri sorguladığı ve gizemleri çözdüğü bir **2D Point-and-Click Macera** veya **İnteraktif Hikaye (Visual Novel)** tarzında kurgulanabilir.

### Temel Oynanış Döngüsü (Core Game Loop)
1.  **Olay Yeri İnceleme (Exploration Mode):** Oyuncu animasyonlu sahnelerde dolaşır, parlayan ya da gizlenmiş nesnelere tıklar (örn. `InteractiveObject.cs`).
2.  **Kanıt Toplama ve İnceleme (Evidence & Notebook):** Bulunan her ipucu oyuncunun defterine (`ClueManager.cs`) eklenir. Oyuncu ipuçlarını büyüteçle inceleyebilir.
3.  **Şüpheli Sorgulama (Interrogation Mode):** Şüphelilerle konuşulur. Doğru kanıtı doğru şüpheliye sunarak (Evidence Presenting) yalanları ortaya çıkarılır.
4.  **Dava Çözümü (Case Resolution):** Toplanan tüm deliller mantık tahtasında birleştirilir ve suçlu suçüstü yakalanır!

---

## 3. Önerilen Teknoloji Yığını (Recommended Tech Stack)

Unity içerisinde projenizin "Animasyonlu" yönünü güçlendirmek için şu araçları ve paketleri entegre etmeniz önerilir:

| Kategori | Önerilen Araç / Paket | Açıklama |
| :--- | :--- | :--- |
| **Diyalog Sistemi** | **Ink (by Inkle)** veya **Yarn Spinner** | Dallanan hikayeler, seçimler ve değişken takipleri için mükemmel, kod yazmadan diyalog yazmayı sağlayan araçlar. |
| **Kamera & Sinematik** | **Cinemachine & Timeline** | Sahne geçişleri, ipuçlarına odaklanan dinamik kameralar ve ara sahneler (cutscenes) için olmazsa olmaz. |
| **2D Animasyon** | **Spine 2D** veya **Unity 2D Animation** | Karakterlerin nefes alma, konuşma, şüphelenme, terleme gibi animasyonlarını kemik tabanlı (skeletal) yaparak dosya boyutunu küçük, akıcılığı maksimum tutar. |
| **Arayüz (UI)** | **UI Toolkit** / **TextMeshPro** | Net, okunaklı metinler ve daktilo efektleri için TextMeshPro; modern, ölçeklenebilir UI tasarımları için UI Toolkit. |
| **Ses & Atmosfer** | **FMOD Studio** veya Unity Audio | Gerilim dozunu artıran dinamik müzik geçişleri (Sorgu kızıştıkça müziğin hızlanması vb.). |

---

## 4. Teknik Altyapı ve Kod Mimarisi Analizi

Oluşturduğumuz temel kodlar, projenizin belkemiğini oluşturur. İşte bu kodların birbiriyle olan ilişkisi:

```
                  ┌──────────────────────┐
                  │     GameManager      │ (Oyunun durumunu yönetir: Keşif / Sorgu)
                  └──────────┬───────────┘
                             │
            ┌────────────────┴────────────────┐
            ▼                                 ▼
   ┌─────────────────┐               ┌─────────────────┐
   │   ClueManager   │               │ DialogueManager │
   └────────┬────────┘               └────────┬────────┘
            │ (İpucu Takibi)                  │ (Karakter Reaksiyonu & Konuşma)
            ▼                                 ▼
   ┌─────────────────┐               ┌─────────────────┐
   │      Clue       │               │  DialogueLine   │
   │ (ScriptableObj) │               │    (Struct)     │
   └─────────────────┘               └─────────────────┘
```

### Kodlarımızın Avantajları:
*   **ScriptableObject Kullanımı (`Clue.cs`):** Kod yazmadan doğrudan Unity editörü içinden yeni ipuçları (resim, açıklama, kritiklik derecesi) oluşturabilirsiniz.
*   **Event-Driven Yapı:** GameManager ve ClueManager event-driven (olay güdümlü) çalıştığı için, yeni bir ipucu bulunduğunda UI otomatik olarak güncellenir; kodlar arasında sıkı bağlar (tight coupling) bulunmaz.
*   **Esnek Diyalog Yönetimi (`DialogueManager.cs`):** Şüphelinin her bir konuşma satırında farklı bir duygu durumuna (animasyona) geçmesini sağlar. Örneğin, şüpheli yalan söylerken gözlerini kaçırma animasyonunu tetikleyebilirsiniz.

---

## 5. Aşama Aşama Geliştirme Yol Haritası (Daily/Weekly Roadmap)

Projeyi hayata geçirmek için önerdiğimiz 6 aşamalı geliştirme planı:

### 📅 Aşama 1: Konsept ve Prototip (Pre-Production) - 1. Gün / Hafta
*   **Hikaye Akışı:** Gizemin ne olduğunu, kurbanı, katili ve 3 şüpheliyi belirleyin.
*   **Sahne Tasarımı:** Olay yeri haritasını kâğıt üzerinde çizin.
*   **Unity Kurulumu:** Hazırladığımız klasör yapısını ve script'leri Unity projenize import edin. TextMeshPro paketini kurun.

### 📅 Aşama 2: Temel Mekaniklerin Entegrasyonu - 2. Gün / Hafta
*   Olay yerindeki tıklanabilir nesneleri belirlemek için `InteractiveObject` bileşenlerini sahnedeki nesnelere atayın.
*   İpucu veritabanını (`Clue` ScriptableObject'leri) oluşturun ve bunları nesnelere bağlayın.
*   Tıklanan nesnelerin parlamasını (hover) ve tıklanınca envantere/deftere eklenmesini test edin.

### 📅 Aşama 3: Diyalog ve Sorgu Sistemi - 3. Gün / Hafta
*   Diyalog panelini ve UI arayüzünü (TextMeshPro ile) tasarlayın.
*   `DialogueManager` ile şüphelilerin konuşmalarını test edin. Daktilo efektinin hızını ayarlayın.
*   Karakterlerin diyalog esnasındaki avatar/görsel değişimlerini yapılandırın.

### 📅 Aşama 4: Animasyon ve Sinematiklerin Eklenmesi (Görsel Zenginlik) - 4. Gün / Hafta
*   **Cinemachine Entegrasyonu:** Oyuncu bir ipucuna tıkladığında kameranın yumuşakça o nesneye yaklaşmasını (Zoom-in) sağlayın.
*   Karakterlerin boşta durma (Idle), konuşma (Talking), gergin (Nervous) ve şaşırmış (Surprised) animasyon durumlarını Animator Controller'a ekleyin.
*   `DialogueLine` içindeki `animationStateName` parametrelerini kullanarak diyalogla animasyonu senkronize edin.

### 📅 Aşama 5: Arayüz (UI/UX) ve Defter Sistemi - 5. Gün / Hafta
*   Dedektif Defteri (Notebook) arayüzünü tasarlayın. Burada bulunan ipuçlarının listesi ve açıklamaları yer alacaktır.
*   İpuçlarının detaylı inceleme ekranını kodlayın (İpucunun 3D döndürülmesi ya da 2D yüksek çözünürlüklü görselinin açılması).
*   Ambiyans seslerini ve diyalog daktilo ses efektlerini (bip-bip sesleri) ekleyin.

### 📅 Aşama 6: Cila (Polish), Test ve Çıkış - 6. Gün / Hafta
*   Hata testleri (Bug tracking): Tüm ipuçları toplanmadan sorgunun tamamlanamaması gibi senaryoları doğrulayın.
*   Görsel efektler (VFX), parıltılar, toz partikülleri ve ışıklandırmaları (Unity 2D Lights) ekleyin.
*   Web/Windows/Mobil için build (çıktı) alın.

---

## 6. Projeyi Hemen Başlatmak İçin Sonraki Adımımız Ne Olmalı?

Tüm altyapıyı hazır hale getirdik! Projenize can vermek adına bir sonraki adımda neyi geliştirmemizi istersiniz?

1.  **Diyalog Dosyası Entegrasyonu:** Hikayenize özel bir diyalog akışı tasarlayabilir ve bunu `Ink` veya JSON formatında Unity'e entegre edecek bir okuyucu yazabiliriz.
2.  **Dedektif Defteri UI Script'i:** Bulunan ipuçlarını listeleyen, filtreleyen ve detaylarını gösteren `NotebookUI.cs` sınıfını kodlayabiliriz.
3.  **Bulmaca (Puzzle) Mekaniği:** Şifreli bir kasayı açma veya yırtık bir mektubu birleştirme gibi bir mini bulmaca sistemi oluşturabiliriz.

*Lütfen hangi adımla devam etmek istediğinizi belirtin, kodlamaya ve tasarıma hemen başlayalım!* 🚀
