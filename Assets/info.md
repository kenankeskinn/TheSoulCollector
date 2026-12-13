# The Soul Collector

## Game Jam -- Oyun Tasarım Dokümanı

> **Temel fikir:** Oyuncu, ölümün bürokratik düzeninde çalışan bir ruh
> tahsildarıdır. Dünyaya tutunmaya devam eden ruhların tamamlanmamış
> meselelerini çözerek bu dünyayla bağlarını koparmalarına yardımcı
> olur.

**Doküman durumu:** Taslak v0.4. Birçok şey değişime açık. Görevler
yeniden yazılacak; bu sürüm yalnızca mekanikleri tanımlar. v0.4 ile
doküman, oyunda şu an çalışan sistemlere göre güncellendi (bkz.
Bölüm 4.3 ve 9). Uygulama durumu Bölüm 12'dedir.
**Oyun Motoru:** Unity 6.7 LTS
**Boyut:** 3D
**Genre:** Puzzle / Adventure
**Jam kapsamı:** 48-72 saat, 3+ kişilik ekip

------------------------------------------------------------------------

## Önemli

Sonra karar verilecek açık konular.

**İsmi bilinmeyen NPC'ler:** Crosshair bir NPC'nin üzerine gelince ismi
başının üstünde görünür. İsimler "Senaryo ve Görev Akışı" dokümanından
alındı. İsmi senaryoda geçmeyenlerin ismi boş bırakıldı; ismi boş olan
NPC'nin üzerinde etiket çıkmaz. İsim, NPC prefab'ındaki `NpcName`
bileşeninin `Display Name` alanına yazılır.

  Prefab              Durum
  ------------------- --------------------------------------------------
  `NPC_OldHealer`     Şifacı Kadın (Ch11).

**Güncel senaryo:** Tek kaynak `scenario.md` (Chapter 1–12). PDF'in ve
eski `scenario2.md`'nin yerine geçer. Karakter isimleri değişti: Hancı,
Sarhoş Adam, Yan Kesici Çocuk, Soylu Kadın, Şifacı Kadın. Barmen ayrı bir
karakter değil, içkiye ilacı Hancı atar. Oyundaki isim etiketleri,
Chapter 1–12 diyalogları ve pop-up metinleri bu dosyaya göre güncel.

**Yeni NPC prefab'ları:** Hancı (`NPC_HanSahibi`) ve Pazarcı Kadın
(`NPC_Pazarci`) prefab'ları `AssetPacks/Npc T Pose` içindeki modellerden
üretildi; ikisi de meydanda, ilan panosunun önünde durur.

**1. Bölüm kurulumu:** Chapter 1–13 `MainGameScene` içinde kuruldu.
Akış `Managers/Story` altındaki `StoryStep` nesneleriyle ilerler; göreve
bağlı nesneleri `QuestActivator` açıp kapatır. Kulak misafiri sahnelerinin
kameraları `Mission/Triggers/*/ShotCamera` altındadır. Pencere ve ön kapı
`DoorToggle` ile açılır; Muhafız için `Muhafız Walking.fbx` yürüme klibi
eklendi.

**Yeni konak:** `Level/Buildings/New_Konak` (model `New_Konak.blend`,
dokular `Art/Models/Town/Textures/New_Konak`, materyaller
`Art/Materials/New_Konak`). Eski `Konak_Kasali`, `DUVAR` ve
`Tugla_Duvar_Kapili` silinmedi, sahnede pasif duruyor. Modelde tek
değişiklik: salonun ön penceresinin kanadı `SALON_Pencere_Kanat` olarak
ayrıldı. Ön kapı kanatları açık duruyor; yatak odası kapısı kilitli.

**Chapter 8–12 sistemleri:** Beden ya da eşya şartlı etkileşimler
`StoryInteractable` ile kurulur (büfe, kilitli kapı, bardak, anahtarı
çalma, Şifacı'dan ilaç isteme). Uyku ilacı ve anahtar `Prefabs/Items`
altında; bedenden çıkınca yere düşer. Bağ menzili 30 m
(`PlayerPuppet.tetherRange`). Oyuncu bir bedendeyken diğer NPC'ler o
bedenin içinden geçer, itmez. Tüccar'ın uyuma süresi
`Managers/Story/S19_DrinkSpiked` üzerindeki `DelayedEvent` (8 sn).

**Şifacı seçimi ve son:** Şifacı'dan ilaç istenince bilmece diyaloğu
oynar, `Mission/Items/HealerTable` üstünde `Potion_Red` ve `Potion_Blue`
belirir; kırmızı uyutur, mavi öldürür (`S19b`/`S20b` → `LevelFail`).
Seçimden önceki checkpoint `S17b_PotionChoice`; `S18` artık checkpoint
kaydetmez. Tüccar'ın oturma/uyuma pozu `NpcPose` ile checkpoint'e
kaydediliyor. Final `Managers/Story/ChapterEnd`: kanıt (`Evidence`)
`Evidence_Drop`'a bırakılınca kasabalılar `Mission/EndPaths` yollarıyla
panoya yürür, ruh serbest bırakılır, Masum Ruh gözyaşını silip idle'da
yükselir, ekran kararır ve `Ch1_12_HadesEnd` diyaloğu oynar.
`DialoguePanel` bu yüzden HUD'da `ScreenFade`'in üstünde durmalı.

**Açık konular (Chapter 8–13):** Kasanın içinde görünen kanıt modelleri
(hançer, defter) yok. Anahtar modeli basit bir yer tutucu
(`Objeler/Esyalar/Anahtar.blend`). İlaç katma, anahtar çalma ve
Hizmetçi'nin pencereden bakması için animasyon yok.

**Soul Sight bağları:** Q'ya basınca tek bir zincir çizilir: oyuncu →
şu anki görevin yeri → sonraki 2 görev yeri (toplam 3 hedef, zincirdeki
`maxVisibleNodes`; 0 verilirse bölüm sonuna kadar hepsi).
Biten görevin halkası düşer. Zincir `Mission/SoulBonds/Chain_Chapter1`,
görev sırası `Managers/QuestSoulBonds` üzerinde; büyüme hızı
`SoulSight.bondGrowSpeed` (60 m/sn).

------------------------------------------------------------------------

## 1. Oyun Konsepti

Bazı canlılar öldükten sonra bile dünyadan ayrılamaz. Bunun nedeni pişmanlık, yarım kalmış bir söz, haksızlığa uğramış olmak veya geride bıraktıkları kişilerle kurdukları bağ olabilir.

Oyuncu, bir **Ruh Tahsildarıdır (Soul Collector)**. Görevi ruhları zorla götürmek değil; onların dünyaya bağlı kalmalarına neden olan meseleyi çözmelerine yardımcı olmaktır.

Oyunun temel anlatı fikri:

**Biz ruhları kovmuyoruz. Onların gitmeye hazır hale gelmelerini
sağlıyoruz.**

## 2. Tasarım Kararları (Değişebilir)

  Kategori        Karar
  --------------- --------------------------------------
  Kamera          Third Person
  Hikâye tonu     Serious / ciddi ve duygusal
  Görev yapısı    Hub sistemi
  Tür             Narrative Adventure / Puzzle
  Oynanış odağı   Keşif, araştırma, diyalog ve bulmaca
  Ana yapı        Merkez ofis ve üç ayrı görev alanı

## 3. Hikâye Tonu ve Temalar

Oyun ciddi, melankolik ve duygusal bir anlatıma sahip olacak. Kara mizah
ve absürt komedi ana tasarımın parçası olmayacak.

İşlenebilecek temel temalar: - Pişmanlık - Adaletsizlik - Kayıp -
Özlem - Affetmek - Kabullenmek - Vedalaşmak

Oyuncu yalnızca ruhların problemlerini çözmemeli;
onların hikâyelerini anlamalı ve yaşadıklarıyla duygusal bağ kurmalı.

Ruhların söyledikleriyle gerçekten ihtiyaç duydukları şey aynı olmak
zorunda değildir. Bir karakter bir şey istediğini söyleyebilir, ancak
hikâyesinin sonunda asıl ihtiyacının başka bir şey olduğu anlaşılabilir.
Bu ayrım her görevin dramatik omurgasıdır.

## 4. Dünya Kuralları

### 4.1. Ruh formu

Tahsildar ruhsal alemdedir; fiziksel dünyanın bir parçası değildir.

-   Yaşayanlara **görünmez**. Onlarla konuşamaz, onlara dokunamaz.
-   **Ayakları yoktur; yürümez, süzülür.** Adım sesi çıkarmaz.
    Space ile en fazla 10 metre yükselir, Ctrl ile alçalır; tuşa
    basılmazken yavaşça yere doğru iner.
-   **Hiçbir şeye çarpmaz.** İnsanların, eşyaların, kapıların ve
    duvarların içinden geçer. Oyun alanının sınırlarını yalnızca
    görünmez bölge sınırları (`PlayArea`) belirler.
-   Fiziksel dünyayla **hiçbir etkileşime giremez**: kapı açamaz, eşya
    taşıyamaz, düğmeye basamaz.
-   Ruh formunda yapabildikleri:
    -   Görevin ruhuyla **konuşmak**.
    -   Yaşayanların konuşmalarına **kulak misafiri olmak**. Yaşayan
        NPC'ler belirli noktalarda kendi aralarında konuşur; Tahsildar
        ruh formunda yaklaşınca bu konuşmalar tetiklenir. **Puppet
        sırasında kulak misafiri olunamaz:** ele geçirilen beden
        konuşma alanına girse bile konuşma başlamaz.
    -   Nesneleri **incelemek** (dokunmadan bakıp kısa bir açıklama
        okumak).
    -   **Soul Sight** kullanmak.
    -   Bir NPC'nin bedenine **girmeyi denemek** (Puppet).

### 4.2. Fiziksel dünyaya müdahale

Fiziksel dünyaya müdahale etmenin tek yolu **Puppet** yeteneğidir
(bkz. Bölüm 9.6). Tahsildar bir NPC'nin bedenine girer ve onun
elleriyle iş yapar. Taş ve maytap gibi eşyalar da yalnızca bu fiziksel
durumda alınabilir ve kullanılabilir (bkz. Bölüm 9.7).

Her NPC'nin bir **iradesi** vardır. Tahsildar her NPC'ye girmeyi
deneyebilir, ancak yalnızca iradesi zayıf olanlara girebilir. İradesi
güçlü bir NPC'ye girmeye çalışınca ruh ışını NPC'ye ulaşır, geri teper
ve ekranda "İRADESİ ÇOK GÜÇLÜ" yazısı belirir. Kulak misafiri olunan
NPC'ler de birer NPC'dir; onlara da girmeyi denemek mümkündür ama
iradeleri güçlü olduğu için girilemez.

### 4.3. İki hal: Ruhsal (Tahsildar) ve Fiziksel (Puppet)

Oyun iki hal arasında gidip gelir. **Araştırma ruhsal halde, eylem
fiziksel halde yapılır.** İki halin birbirini tamamlaması için
yetenekler bilerek ayrılmıştır: ruhsal halde her yeri görür ama hiçbir
şeye dokunamazsın; fiziksel halde dokunabilirsin ama kısıtlı bir bedene
ve menzile bağlısın.

  ---------------------------------------------------------------------------
  Konu              Ruhsal hal (Tahsildar)          Fiziksel hal (Puppet)
  ----------------- ------------------------------- -------------------------
  Kontrol edilen    Tahsildarın kendisi             Ele geçirilen NPC

  Hareket           Süzülür, 6,5 m/sn; Space/Ctrl   Yürür, 3,5 m/sn; yerde
                    ile 5 metreye kadar yükselir    kalır

  Çarpışma          Hiçbir şeye çarpmaz, duvar ve   Duvarlara, eşyalara ve
                    kapıların içinden geçer         kapılara çarpar

  Sınır             Görünmez oyun alanı sınırı      Tahsildarın bıraktığı
                                                    yerden 18 m (ruh bağı)

  Yaşayanlar için   Görünmez                        Görünür (bir yaşayanın
                                                    bedenidir)

  Etkileşim (F)     İncele, Konuş                   Kullan, Al

  Kulak misafiri    Evet                            Hayır

  Soul Sight (Q)    Evet                            Hayır (bedene girince
                                                    kapanır)

  Envanter / atış   Hayır                           3 slot, nişan al, fırlat

  Puppet (E)        Bakılan NPC'ye girmeyi dener    Bedenden çıkar

  Ruh nesneleri     Görünür                         Gizlenir

  Kamera            Tahsildarı takip eder           NPC'yi takip eder, biraz
                                                    geri çekilir
  ---------------------------------------------------------------------------

**Geçişte ne olur?**
-   **Ruhsal → Fiziksel:** Ruh ışını NPC'ye uzanır; kamera ışının ucunu
    takip eder. Işın ulaşınca bir patlama efektiyle bedene girilir,
    kamera kısa bir sarsıntıyla NPC'ye geçer. Tahsildarın bedeni
    bırakıldığı yerde soluklaşarak bekler; ikisini koyu bir ruh bağı
    birbirine bağlar. Tahsildarın etrafında yerde menzil çizgisi
    belirir. NPC'nin günlük rutini durur.
-   **Fiziksel → Ruhsal:** E'ye basınca veya menzil aşılınca bedenden
    çıkılır. Eldeki eşyalar NPC'nin önüne düşer, kamera Tahsildara
    döner, NPC 2 saniye sonra rutinine devam eder.

### 4.4. Ruhlar

-   Her görev dünyasında **yalnızca tek bir ruh** bulunur: o görevin
    ruhu.
-   Ruh, kendisini bağlayan yerden uzaklaşamaz.

> **Neden:** Yaşayan NPC'ler için diyalog ağacı yazılmaz; yalnızca kısa,
> lineer "kulak misafiri" konuşmaları yazılır. Ruh formunun her şeyin
> içinden geçmesi, keşfi serbest bırakırken bütün fiziksel bulmacaları
> tek bir mekaniğe (Puppet) toplar.

## 5. Karakterler

### 5.1. Tahsildar (Oyuncu)

Ölümün bürokratik düzeninde çalışan doğaüstü bir görevli. Adı yoktur;
belgelerde yalnızca bir mühür numarasıyla geçer. Az konuşur, sakin ve
nazik bir tavrı vardır.

Olası görsel özellikler: - Ayakları yoktur; cübbenin eteği aşağıda incelip dumana / sise karışarak biter ve hafifçe dalgalanır. Yerden biraz yüksekte süzülür. - Uzun, koyu renkli palto veya cübbe. - Yüzü kısmen gizleyen bir tasarım (başlık, gölge). - Belinde bir ruh defteri ve elinde bir mühür. - Soul Sight kullanırken beliren hafif doğaüstü efektler.

### 5.2. Amir

Ofisin kâtibi ve oyuncunun amiri. Hiç masasından kalkmaz; her zaman bir
şey yazar, damgalar veya dosyalar. Konuşması resmi, kısa ve bürokratiktir;
ama arada bir, kuralların ardındaki şefkati belli eden cümleler kurar.

Anlatıdaki rolü: - Görev dosyalarını teslim eder. - Her görev dönüşünde
dosyayı kapatır ve görevle ilgili kısa bir yorum yapar. - Ana hikâyenin
ipuçlarını taşıyan cümleleri söyler (bkz. Bölüm 6.2).

### 5.3. Görev ruhları

Görevler yeniden yazılacak. Her görevde tek bir ruh bulunur (bkz.
Bölüm 11).

## 6. Ana Hikâye ve Final

### 6.1. Anlatı iskeleti

1.  **Intro:** Oyuncu ofise gelir. Amir işi kısaca anlatır ve ilk dosyayı
    verir. Kontroller burada değil, ilk görevde öğretilir.
2.  **Her görev dönüşü:** Oyuncu dosyayı amire teslim eder → amir dosyayı
    damgalar ve kısa bir yorum yapar → dosya Arşiv'e kalkar → ofiste bir
    şey değişir → bir sonraki dosya verilir.
3.  **Ending:** Üç dosya kapandıktan sonra amir dördüncü ve son dosyayı
    verir veya ofiste beklenmedik bir şey olur. Final, twist kararına
    göre şekillenir.

### 6.2. Twist -- AÇIK KARAR

Twist henüz seçilmedi. Görevler yazılırken seçilen twist'e bağlanacak
küçük ipuçları eklenmeli.

  -----------------------------------------------------------------------
  Seçenek            Fikir                   Görevlere / ofise etkisi
  ------------------ ----------------------- ----------------------------
  **A. Son dosya:    Tahsildar da gidemeyen  Her görevde Soul Sight ile
  Tahsildar**        bir ruhtur. Finalde     onun geçmişine ait gizli bir
                     amirin masasında kendi  iz bulunur. Amirin yorumları
                     dosyası belirir ve o    çift anlamlıdır.
                     da gider.

  **B. Amir son      Amir yüzyıllardır       Amirin masasında hiç
  ruh**              ofisten ayrılamayan     kapanmayan eski bir dosya
                     bir ruhtur. Son         durur. Finalde oyuncu
                     tahsilat amirin         amirin yerine geçer.
                     kendisidir.

  **C. Üç ruh tek    Üç ruh, aynı gece       Her görevde aynı olaya ait
  bir olay**         yaşanan tek bir         küçük bir detay görülür.
                     olayın parçalarıdır.    Finalde Arşiv'de üç dosya
                                             yan yana konunca olay
                                             tamamlanır.
  -----------------------------------------------------------------------

## 7. Ana Oynanış Döngüsü

### 7.1. Görevi alma -- Underworld Office

-   Oyuncu ofisine gelir.
-   Amirden bir ruhun dosyasını alır.
-   Dosyada ruhun adı, ölüm nedeni ve dünyaya bağlı kalma sebebi
    hakkında ilk bilgiler bulunur. Bu bilgiler eksik veya yanıltıcıdır.

### 7.2. Dünyaya inme -- Investigation (ruh formu)

-   Oyuncu Geçiş Alanı'ndan ruhun bulunduğu bölgeye gider.
-   Ruh formunda serbestçe dolaşır; duvarların içinden geçerek her yere
    bakabilir.
-   Nesneleri inceler, yaşayanlara kulak misafiri olur ve ruhla konuşur.
-   Soul Sight ile görünmeyen izleri ve ele geçirilebilir NPC'leri bulur.
-   Ruhun geçmişini, asıl problemini ve fiziksel olarak ne yapılması
    gerektiğini öğrenir.

### 7.3. Bağı çözme -- Resolution (Puppet)

-   Oyuncu doğru NPC'nin bedenine girer ve ruh bağının menzili içinde
    gereken fiziksel işi yapar.
-   Her görev, Puppet'ı kendine özgü bir bulmaca içinde kullanır.
-   Ruhla vedalaşılır ve oyuncu ofisine döner.

## 8. Hub -- Office

Oyuncu her göreve merkez ofisten başlar ve görevini tamamladıktan sonra
tekrar buraya döner. Hub küçük tutulur: tek oda veya bir oda ile bir
koridor.

### 8.1. Alanlar

  Alan           İşlev
  -------------- -------------------------------------------------
  Amirin masası  Dosya alma ve teslim etme, amir diyalogları
  Arşiv          Kapanan dosyaların raflara kalktığı yer
  Geçiş Alanı    Dünyaya gitmek için kullanılan kapı / portal

Görev Panosu ayrı bir alan olarak yapılmaz.

### 8.2. Hub akışı

1.  Ofise gir.
2.  Amirin masasına git, dosyayı al (kısa diyalog).
3.  Geçiş Alanı'na git → görev sahnesi yüklenir.
4.  Görevi bitir → ofise dön.
5.  Dosyayı amire teslim et → amir yorumu → dosya Arşiv'e kalkar.
6.  Ofiste bir değişiklik olur, bir sonraki dosya verilir.

### 8.3. Görev sonrası değişiklikler

Her görev dönüşünde yalnızca birkaç somut ve ucuz değişiklik yapılır:
-   Arşiv rafına kapanan dosya eklenir.
-   Görevin ruhuna ait küçük bir hatıra nesnesi ofiste belirir.
-   Ofisin ışığı veya atmosferi bir adım değişir; son görevden sonra
    final için belirgin şekilde dönüşür.

## 9. Ortak Oynanış Sistemleri

### 9.1. Kontroller

Tüm girdiler `.inputactions` dosyası üzerinden tanımlanır.

  Eylem              Tuş           Not
  ------------------ ------------- ------------------------------------------
  Hareket            WASD          Ruhsal halde Tahsildar, Puppet'ta NPC
  Kamera             Mouse
  Yüksel / Alçal     Space / Ctrl  Yalnızca ruhsal halde
  Etkileşim          F             Ruhsal halde İncele / Konuş, Puppet'ta Kullan / Al
  Soul Sight         Q             Yalnızca ruhsal halde
  Puppet             E             Bakılan NPC'ye girmeyi dener / bedenden çıkar
  Envanter slotu     1 / 2 / 3     Yalnızca Puppet'ta, eldeki eşyayı seçer
  Nişan al           Sağ tık       Basılı tutulur, yalnızca Puppet'ta ve elde eşya varken
  Fırlat / İlerle    Sol tık       Nişandayken fırlatır, diyalogda ilerletir
  Tekrar dene        Herhangi tuş  Yalnızca Level Failed ekranında
  Duraklat / Menü    Esc           Tanımlı, henüz işlevi yok

### 9.2. Etkileşim

-   Tek tuşla (F) çalışır.
-   Oyuncu etkileşimli bir şeye 2,5 metre içinde ve önü dönükken
    yaklaştığında hedef parlar ve ekranın altında kısa bir ipucu
    gösterilir ("[F] İncele", "[F] Konuş", "[F] Kullan", "[F] Taşı al").
-   Her etkileşimli nesne ya ruhsal ya fiziksel hale aittir; diğer
    halde vurgulanmaz ve kullanılamaz.
-   **Ruhsal halde:**
    -   **İncele:** Nesneye dokunmadan bakılır, kısa bir metin
        gösterilir. F ile kapanır; açıkken Tahsildar hareket etmez.
    -   **Konuş:** Görevin ruhuyla diyalog.
-   **Puppet sırasında:**
    -   **Kullan:** Fiziksel etkileşim (kapı açmak, düğmeye basmak, ışık
        yakmak vb.).
    -   **Al:** Eşyayı envantere almak (envanter doluysa görünmez).
-   Fiziksel nesneler ruh formunda vurgulanmaz; oyuncu onlarla ancak
    Puppet sırasında etkileşebileceğini bu sayede anlar.

### 9.3. Diyalog

-   Diyaloglar lineerdir; bir diyalogda en fazla 1-2 seçim olur.
    Seçimler yalnızca tonu etkiler, hikâyeyi dallandırmaz.
-   Diyalog açıkken oyuncu hareket edemez. Satırlar harf harf yazılır;
    sol tık yazıyı tamamlar veya sonraki satıra geçer.
-   **Kulak misafiri olma:** Yaşayanların konuşmaları otomatik oynar,
    oyuncu girdisi gerektirmez. Konuşma alanına **yalnızca ruhsal
    haldeki Tahsildar** girince tetiklenir; ele geçirilmiş beden veya
    Puppet sırasındaki Tahsildar tetiklemez. Konuşma süresince kamera
    konuşanlara dönen kısa bir sinematik çekime geçer. Her konuşma
    varsayılan olarak bir kez oynar.

### 9.4. Yönlendirme

Ayrı bir defter veya ipucu menüsü yoktur. Oyuncu ne yapacağını ruhla
konuşmalardan, kulak misafiri olduğu konuşmalardan, incelediği
nesnelerin metinlerinden ve Soul Sight izlerinden anlar. Tek istisna,
sol üstteki kısa **görev göstergesidir** (bkz. Bölüm 9.8).

### 9.5. Soul Sight (Tuş: Q)

Oyuncunun bütün görevlerde kullanabileceği ortak doğaüstü yetenek.

**Kurallar:**
-   Q ile açılır, en fazla **8 saniye** açık kalır. Q ile erken
    kapatılabilir.
-   Kapandıktan sonra (süre dolunca, Q ile veya bedene girince)
    **5 saniye** cooldown başlar; bu sürede tekrar açılamaz.
-   Açıkken ekran soğuk ve soluk bir post-process efektine geçer, zaman
    0,6 hıza yavaşlar ve Tahsildarın bedeni hafifçe parlar.
-   Yalnızca Soul Sight açıkken görünen nesneler ayrı bir katmanda
    durur: izler, geçmişin yankıları, ruhsal bağlantılar.
-   **Ruh bağları:** Soul Sight açılınca en yakın ruh bağı zinciri
    Tahsildardan başlayarak düğüm düğüm uzar ve kamera hafifçe zincirin
    ucunu takip eder.
-   **Ele geçirilebilir NPC'ler** Soul Sight açıkken belirgin bir
    şekilde parlar.
-   Yalnızca ruhsal halde kullanılır; bedene girilince kapanır.

### 9.6. Puppet (Tuş: E)

Tahsildarın fiziksel dünyaya müdahale edebildiği tek yetenek.

**Hedef seçme:**
-   Tahsildar kamerayla bir NPC'ye bakar. NPC 12 metre içindeyse ve
    arada engel yoksa NPC'nin etrafında bir aura belirir.
-   Aura varken E'ye basınca Tahsildardan NPC'ye bir ruh ışını uzanır.
    Kamera ışının ucunu takip eder; ışın uzaklığa göre yarım saniye
    veya daha uzun sürer.

**İrade:**
-   Her NPC'nin bir irade değeri, Tahsildarın da girebileceği en
    yüksek irade sınırı vardır (şu an NPC'lerde 1 veya 3, Tahsildarda
    1).
-   Işın NPC'ye ulaştığında:
    -   **İrade zayıfsa:** bedene girilir.
    -   **İrade güçlüyse:** ışın geri teper, bir patlama efekti
        oynar, kamera Tahsildara döner ve ekranın ortasında "İradesi
        çok güçlü" yazısı 2,5 saniye görünür.
-   Kulak misafiri olunan NPC'ler de dahil her NPC'ye girmek
    denenebilir; hangisine girilebileceğini irade belirler.

**Bedendeyken:**
-   Kamera ve kontrol NPC'ye geçer, kamera biraz geri çekilir.
-   NPC normal fizik kurallarına uyar: duvarlara ve nesnelere çarpar,
    kapıların içinden geçemez.
-   Fiziksel etkileşim (Kullan / Al) ve envanter açılır.
-   Soul Sight kapanır; bedendeyken Q çalışmaz. Kulak misafiri
    olunamaz. Araştırma ruh formunda, eylem Puppet'ta yapılır.
-   NPC'nin günlük rutini durur.

**Menzil (ruh bağı):**
-   Tahsildarın bedeni, bedene girildiği yerde soluklaşarak bekler.
    NPC, bu noktadan en fazla **18 metre** uzaklaşabilir.
-   Tahsildarın etrafında yerde menzil çizgisi görünür; iki beden
    arasında koyu bir ruh bağı uzanır ve sınıra yaklaştıkça gerilir.
-   NPC menzilin %70'ini geçince, menzil çizgisinden **mor-siyah, saydam
    bir duvar** yükselmeye başlar. Duvar yalnızca NPC'nin yakınında
    görünür ve sınıra yaklaştıkça yükselir. Ekranda metre sayacı yoktur.
-   Duvar yalnızca bir uyarıdır, NPC'yi durdurmaz. Sınır aşılırsa ruh
    bağı kopar ve Tahsildar bedenden otomatik olarak çıkar.

**Bedenden çıkma:**
-   E'ye tekrar basarak veya menzili aşarak çıkılır. NPC zarar görmez.
-   Eldeki tüm eşyalar NPC'nin önüne düşer.
-   NPC 2 saniye sonra rutinine devam eder.
-   Sağ alttaki Puppet kutusu bedendeyken kalan menzili dolumla
    gösterir.

**Uygulanmamış eski tasarım (açık karar):** v0.3'teki 60 saniyelik
sayaç, süre dolunca NPC'nin ölmesi ve 15 saniyelik cooldown şu an
oyunda yoktur; sınırı süre yerine menzil belirler. NPC ölümünün
altyapısı (ölü görünüm) hazırdır, ama bunu tetikleyen bir kural yoktur.
Bu kuralların geri gelip gelmeyeceği açık bir karardır.

**Açık kararlar:**
-   Puppet bedeli: süre ve NPC ölümü geri gelecek mi?
-   Aynı NPC'ye birden fazla kez girilebilir mi? (Şu an girilebilir.)
-   Puppet sırasında yaşayanlarla konuşulabilir mi?
-   Tahsildarın irade sınırı oyun içinde yükselecek mi?

### 9.7. Envanter ve fırlatılabilir eşyalar

Puppet ile ele geçirilen beden, yerden veya masadan eşya alıp
fırlatabilir.

**Envanter:**
-   3 slot; 1 / 2 / 3 ile seçilir. Seçili eşya NPC'nin elinde görünür.
-   Eşyalar yalnızca Puppet'tayken F ("Al") ile alınır. Envanter
    doluyken yeni eşya alınamaz.
-   Envanter kutuları sol altta yalnızca Puppet sırasında görünür.
-   Bedenden çıkıldığında (E ile veya menzil aşılınca) eldeki tüm
    eşyalar NPC'nin önüne düşer ve başka bir bedenle tekrar alınabilir.

**Nişan ve fırlatma:**
-   Sağ tık basılıyken kamera omuza yaklaşır, karakter sola kayar,
    ekranın ortasında nişangâh ve eşyanın izleyeceği yörünge çizgisi
    çıkar. Eşya nişangâhın gösterdiği noktaya düşecek açıyla atılır.
-   Sol tık seçili eşyayı fırlatır.

**Taş:**
-   Yeterince sert çarptığı yerde **ses** çıkarır (6 metre). Yakındaki
    yaşayanlar sese doğru döner (dikkat dağıtma); görevler bu olayı
    dinleyebilir.
-   **Vurulabilir nesneleri** (şişe, cam vb.) kırar veya tetikler.
-   Düştükten sonra tekrar alınabilir.

**Maytap:**
-   Fırlatılınca fitili yanar, yaklaşık 2 saniye sonra kıvılcım ve ışık
    patlamasıyla patlar.
-   Taştan çok daha geniş bir alanda ses çıkarır (15 metre). Tek
    kullanımlıktır.

### 9.8. Görev göstergesi

-   Sol üstte küçük bir panel aktif görevi gösterir: üstte görevin
    adı, altında kısa açıklaması.
-   Aktif görev yoksa panel görünmez.
-   Aynı anda tek bir görev gösterilir. Görevler tasarımcı tarafından
    olaylara bağlanarak verilir ve kaldırılır (bkz. Bölüm 13).

### 9.9. Kontrol noktası (Checkpoint)

-   Kontrol noktaları **olay tabanlıdır**: belirli bir olaydan sonra
    (bir kapı açılınca, bir konuşma bitince, bir nesne kırılınca vb.)
    alınır. Sahne başında otomatik olarak bir başlangıç kontrol noktası
    alınır.
-   Kontrol noktası dünyanın o anki **tam durumunu** kaydeder: Tahsildar
    ve ele geçirilmiş beden, NPC'lerin konumu ve rutini, NPC
    ölü / canlı durumu, kapılar, kırılan nesneler, eşyaların yeri ve
    envanter, oynanmış konuşmalar, aktif görev ve Soul Sight bekleme
    süresi.
-   Geri dönüldüğünde sahne yeniden yüklenmez; her şey kaydedildiği
    anki durumuna döner. O anda bir bedendeyse Tahsildar tekrar o
    bedene girer.
-   Tek bir kontrol noktası tutulur; yenisi eskisinin üzerine yazılır.

### 9.10. Başarısızlık ekranı (Level Failed)

-   Görev başarısız olunca oyun durur ve ekran 2,5 saniyede yavaşça
    kararır.
-   Kararma bitince ortada kırmızı, parıltılı **"TAHSİLAT BAŞARISIZ"**
    başlığı (Cinzel) iki ince kırmızı çizginin arasında büyüyerek
    belirir. Üstünde başarısızlığın **nedeni** (ör. "Muhafız seni fark
    etti."), altında yavaşça yanıp sönen "Tekrar denemek için bir tuşa
    bas" yazısı vardır; bu ikisi IM Fell English fontundadır.
-   Herhangi bir tuşa veya sol tıka basılınca oyun son kontrol
    noktasından devam eder.
-   Başarısızlık koşulları göreve göre tasarımcı tarafından olaylara
    bağlanır (bkz. Bölüm 13); şu an otomatik bir başarısızlık koşulu
    yoktur.

## 10. Görsel Sanat Yönetimi

Önerilen sanat yönü: **Melancholic Dark Fantasy**

Oyun tamamen karanlık ve korku odaklı olmamalı. Melankoli, gizem ve
duygusal atmosfer ön planda olmalı.

## 11. Görevler

Görevler yeniden yazılacak. Oyunda üç görev bulunur; zorluk ve duygusal
ağırlık sırayla artar. İlk görev aynı zamanda tutorial'dır.

Her görev yazılırken şu başlıklar doldurulur:
-   **Ruh:** Kim, nasıl öldü, nereye bağlı?
-   **İstediği vs. gerçekte ihtiyacı olan.**
-   **Mekân:** Tek ve kompakt bir sahne.
-   **Araştırma (ruh formu):** Hangi konuşmalar dinlenir, hangi nesneler
    incelenir?
-   **Soul Sight:** Bu görevde neyi gösterir?
-   **Puppet:** Hangi NPC'ler ele geçirilebilir (irade), menzil içinde
    ne yapılmalı?
-   **Kontrol noktaları ve başarısızlık:** Hangi olaylarda kontrol
    noktası alınır, görev hangi durumda başarısız olur?
-   **Veda sahnesi** ve **ofise dönüş etkisi.**
-   **Twist ipucu:** Seçilen twist'e bağlanan küçük bir detay.

## 12. Jam Kapsamı

**MVP (olmazsa olmaz):**
-   [ ] Hub: tek oda, amir, Arşiv rafı, geçiş kapısı.
-   [x] Ruh formu hareketi (çarpışmasız, yükselme / alçalma), third
    person kamera, inceleme, Soul Sight.
-   [x] Puppet sistemi: hedef seçme, ruh ışını, bedene girme / çıkma,
    irade, menzil ve menzil duvarı, fiziksel etkileşim.
-   [ ] Puppet bedeli (süre / NPC ölümü): açık karar, bkz. Bölüm 9.6.
-   [x] 3 slotluk envanter, taş ve maytap fırlatma, ses ve dikkat
    dağıtma.
-   [x] Basit diyalog sistemi, ruhla konuşma, kulak misafiri olma.
-   [x] Görev göstergesi, olay tabanlı kontrol noktası, başarısızlık
    ekranı.
-   [ ] Üç görev, her biri tek kompakt sahne. (Mekanikler `Sandbox`
    sahnesinde denenebilir.)
-   [ ] Kısa bir final sahnesi.

**Zaman kalırsa:**
-   Diyaloglarda seçimler.
-   Hub'da görev sonrası ek atmosfer değişiklikleri.
-   Seslendirme yerine ses efektli metin ("mırıltı" sesleri).
-   Görevler arası kısa geçiş animasyonları.
-   Puppet giriş / çıkış için özel görsel efektler.

**Kesilirse ilk gidecekler:** Diyalog seçimleri, hub atmosfer
değişiklikleri.

## 13. Görev Kurulumu (Tasarımcı İçin)

Görev olayları kod yazmadan, Inspector'da UnityEvent alanlarına
bağlanır. Olay kaynağı olarak şunlar kullanılabilir: `UseInteractable`
(On Use), `ImpactTarget` (On Hit), `NoiseListener` (On Heard),
`NpcRoutine` adımları (On Arrived / On Departed).

  -----------------------------------------------------------------------
  Ne yapılacak            Nasıl
  ----------------------- -----------------------------------------------
  Kontrol noktası almak   Olaya `Managers/CheckpointManager` →
                          `CheckpointManager.Save` bağlanır.

  Görevi başarısız        Olaya `Managers/LevelFail` →
  saymak                  `LevelFail.Fail` bağlanır, metin alanına neden
                          yazılır (ör. "Fark edildin").

  Görev vermek /          `Create > The Soul Collector > Quest` ile görev
  kaldırmak               dosyası oluşturulur (başlık + açıklama). Olaya
                          `Managers/QuestTracker` →
                          `QuestTracker.SetQuest` (görev dosyasıyla) veya
                          `QuestTracker.ClearQuest` bağlanır.

  Bir NPC'nin iradesini   NPC'nin `PuppetTarget` bileşeninde `Willpower`.
  ayarlamak               Tahsildarın sınırı `PlayerPuppet` →
                          `Max Willpower`. NPC'nin iradesi sınırdan
                          büyükse girilemez.

  Açılıp kapanan          Olay bir nesneyi `SetActive` ile açıp
  nesneleri kontrol       kapatıyorsa, o nesne bir `CheckpointActive`
  noktasına dahil etmek   bileşeninin listesine eklenir. Kapı, kırılan
                          nesne, eşya, NPC ve görev gibi sistemler
                          kendiliğinden kaydedilir.

  Kulak misafiri          `EavesdropTrigger`: tetikleyici kutu, diyalog
  konuşması eklemek       dosyası, `DialogueRunner`, sinematik
                          (`PlayableDirector`) ve `PlayerPuppet`
                          referansı atanır. Konuşan NPC'ler
                          `LivingNPC` prefab'ından konursa onlara da
                          girmek denenebilir (irade 3, girilemez).

  Menzil duvarının        `PlayerPuppet` → `Wall Start Fraction`
  başlama noktası         (varsayılan 0,7) ve `Tether Range`
                          (varsayılan 18 m). Duvarın rengi ve
                          saydamlığı `M_PuppetRangeWall` malzemesinde.
  -----------------------------------------------------------------------

**Prefab'lar:**
-   `PuppetNPC`: iradesi zayıf (1), ele geçirilebilir, Soul Sight'ta
    parlar.
-   `LivingNPC`: iradesi güçlü (3), girilemez; kulak misafiri
    konuşmaları ve sese dönme için kullanılır.

## Tasarım Özeti

**The Soul Collector**, ölümden sonra dünyaya tutunmaya devam eden
ruhların tamamlanmamış meselelerini çözmeye çalışan bir ruh tahsildarını
konu alan, üçüncü şahıs kameralı, ciddi ve duygusal bir puzzle-adventure
oyunudur.

Tahsildar ruhsal alemde dolaşır: hiçbir şeye çarpmaz, her yeri görür
ve yaşayanlara kulak misafiri olur, ama fiziksel dünyaya dokunamaz.
Dünyayı değiştirmesinin tek yolu, iradesi zayıf bir yaşayanın bedenine
girip onu kendi bedeninden uzaklaşamayacağı kısa bir menzil içinde
yönetmektir.

Oyuncu, merkez ofisinden üç ayrı göreve çıkar. Her görev farklı bir ruhun hikâyesini ve farklı bir puzzle'ı işler. Görevler tamamlandığında oyuncu ofise döner ve hikâye adım adım ilerler.

Oyunun ana duygusal hedefi, oyuncuya ruhları yalnızca birer görev olarak
değil, anlaşılmayı ve vedalaşmayı bekleyen karakterler olarak
hissettirmektir.
