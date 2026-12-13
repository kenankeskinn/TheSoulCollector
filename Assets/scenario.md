# The Last Collection — 1. Bölüm Senaryosu

> **Durum:** Oyunun tek güncel senaryosu bu dosyadır. `AssetPacks/Senaryo
> ve Görev Akışı.pdf` ve eski `scenario2.md` dosyasının yerine geçer. Oyun
> bu dosyaya göre kurulur.
>
> **Kapsam:** Chapter 1–13. Bölüm, kanıtların meydana bırakılması ve
> Masum Ruh'un özgür kalmasıyla biter.
>
> **İşaretler:** `(korundu)` scenario2'de olmayan, oyunda kurulu olduğu
> için önceki senaryodan kalan satır. `(düzeltildi)` akış tutarlı olsun
> diye değiştirilen satır. İşaretsiz satırlar scenario2'den ya da önceki
> senaryodan aynen alınmıştır.

------------------------------------------------------------------------

## Genel Özet

**Ana karakter:** Ölümün Elçisi (Herald of Death). Ruh formunda
duvarlardan ve kapılardan geçer, görünmezdir, fiziksel eşyalara
dokunamaz. İradesi zayıf bedenleri ele geçirebilir (Puppet).

**Kurban:** Masum Ruh (Innocent Soul). Zengin Tüccar'ın yolsuzluğunu
gördüğü için iftiraya uğrayıp idam edilen köylü. Adı temize çıkmadan
araftan ayrılamıyor.

**Asıl suçlu:** Zengin Tüccar (Rich Merchant). Yüksek iradeli, doğrudan
ele geçirilemez. Kanıtları konaktaki kilitli yatak odasında, kasasında
saklıyor.

## Karakterler ve Modeller

| Karakter | Rol | Model / prefab | İrade |
|---|---|---|---|
| Masum Ruh (Innocent Soul) | Kurban | `NPC_Soul` | Ele geçirilemez |
| Pazarcı Kadın (Market Woman) | Meydan dedikodusu | `NPC_Pazarci` | Yüksek |
| Hancı (Innkeeper) | Meydan dedikodusu, sonra meyhanede barmen | `NPC_HanSahibi` | Yüksek, Chapter 12'de düşer |
| Sarhoş Adam (Drunkard) | Tanık | `NPC_SarhosIsci` | Yüksek |
| Yan Kesici Çocuk (Pickpocket Kid) | İlk beden, anahtarı çalar | `NPC_Kid` | Zayıf |
| Genç Hizmetçi (Young Maid) | Konağın içindeki beden | `NPC_GencHizmetci` | Önce yüksek, Muhafız'ı görünce düşer |
| Uykulu Muhafız (Sleepy Guard) | Hizmetçi'nin dikkatini dağıtan beden | `NPC_UykuluMuhafiz` | Zayıf |
| Soylu Kadın (Noblewoman) | Tüccar'ın karısı | `NPC_SoyluHanim` | Yüksek |
| Zengin Tüccar (Rich Merchant) | Asıl suçlu | `NPC_ZenginTuccar` | Yüksek |
| Şifacı Kadın (Healer Woman) | Bilmeceyle iki şişe sunar | `NPC_OldHealer` | Yüksek |

Prefab adları eski isimlerle kaldı; sadece görünen isimler değişti.
Barmen ayrı bir karakter değil: içkiye ilacı Hancı'nın bedeni atar.

## Konak ve Oyun Kuralları

- **Konak:** `New_Konak` modeli. Zemin katta hol, salon, yemek odası ve
  mutfak; üst katta galeri, yatak odası (kilitli, kasa burada) ve
  hizmetçi odası var. Muhafız arka servis kapısının yanında oturur.
- **Bağ menzili:** Ele geçirilen beden, ruhun durduğu noktadan en fazla
  30 m uzaklaşabilir. Daha uzağa eşya taşımak için oyuncu bedenden
  çıkar (eşya yere düşer), ruh olarak ilerler ve aynı ya da başka bir
  bedenle eşyayı yerden alır.
- **Eşyalar:** Uyku ilacı ve anahtar elde taşınır, bedenden çıkınca yere
  düşer.

## Önceki Senaryolara Göre Değişenler

| Konu | Önce | Şimdi |
|---|---|---|
| Sarhoş'un yeri | Meyhanenin dışı (PDF) | Meyhanenin içi, taburede bira içiyor |
| Çocuk'un yeri | Meydanda (PDF) | Sarhoş'un yanında ayakta, onunla şakalaşıyor |
| Puppet'ın açılması | Chapter 4 | Chapter 3'ün sonunda, pop-up ile |
| Sarhoş'un ipucu | Kanlı çuval, arka kapı (PDF) | Konağın etrafında kan izleri ve oradan çıkan Hizmetçi |
| Hizmetçi'nin yeri (Ch5) | Konağın ön bahçesi | Konağın mutfağı |
| Ch5 görevi | Konakta kanıt ara | Konağı aramak için Hizmetçi'yi ele geçir |
| İrade kırma | Muhafız Hizmetçi'nin yanına gider (PDF) | Muhafız taşı salonun ön penceresine atar, pencere açılır |
| Bağ kopması sahnesi, Demirci ipucu | Var (PDF) | Çıkarıldı |
| Aranan oda (Ch8) | Soylu Kadın'ın odası | Yemek odası |
| Kilitli oda ve kanıtlar | Çalışma odası, kasa ve şifre (PDF) | Kilitli yatak odası, Tüccar'ın cebindeki anahtar, uyku ilacı planı; kanıtlar odadaki kasada, kadran hissedilerek açılır (Ch9–12) |
| Barmen | Ayrı karakter | Hancı |

------------------------------------------------------------------------

## Chapter 1: Ruhla Konuşma

### Giriş — Hades'in Emri

**Mekân:** Ayrı sahne (`IntroScene`). Siyah ekran, sadece Hades'in sesi.
İleride sinematik eklenecek.
**Tetikleyici:** Oyun başladığında kendiliğinden oynar.

**Hades:** "Another soul has lost its way. He waits in the town square
where he was executed, bound by his own sorrow. Go to that town, find a
weak-willed vessel, and bring him to me. Do not return until your work
is done."
*("Bir ruh daha yolunu kaybetti. İdam edildiği kasaba meydanında, kendi
kederine hapsolmuş halde bekliyor. O kasabaya git, iradesi zayıf bir
beden bul ve onu bana getir. İşini bitirmeden dönme.")*

> **POP-UP 1**
> EN: Find the lingering soul in the town square.
> TR: Kasaba meydanında arafta kalmış ruhu bul.

### Araftaki Ruh

**Mekân:** Kasaba meydanı, darağacının önü.
**Sahne:** Masum Ruh darağacının önünde havada asılıdır, bağdaş kurmuş
ağlar. Göğsünden çıkan ruh zinciri darağacı kirişinin ucuna dolanır.
**Tetikleyici:** Oyuncu ruh formunda Masum Ruh'a nişangâhla bakıp
konuşur. Ruh gözyaşlarını siler ve oyuncuya döner.

**Innocent Soul:** *(Fısıldayarak, titrek bir sesle)* "I didn't do it...
I swear, I never hurt anyone. My hands were clean... My wife, my
children... I left them alone with this shame. I can't leave until my
name is cleared. Please God... don't leave me in the cold..."
*("Ben yapmadım... Yemin ederim, hiç kimseye zarar vermedim. Ellerim
temizdi... Karım, çocuklarım... Onları bu utançla yapayalnız bıraktım.
Adım temize çıkmadan gidemem. Lütfen Tanrım... beni bu soğukta
bırakma...")*

> **POP-UP 2**
> EN: You cannot force him to leave. Find the real killer's proof and
> clear his name.
> TR: Onu gitmeye zorlayamazsın. Gerçek katilin kanıtlarını bul ve adını
> temize çıkar.

------------------------------------------------------------------------

## Chapter 2: Meydan Dedikoduları

**Mekân:** Kasaba meydanı, pazar tezgâhlarının önü.
**Karakterler:** Pazarcı Kadın, Hancı.
**Sistem:** Kulak misafiri.
**Tetikleyici:** Oyuncu ruh formunda yanlarına yaklaşır.

**Market Woman:** "Did you see the poor man's face at the gallows?
Swearing up and down he was innocent... Still, everyone says it's over
and done with now."
*("Darağacında zavallı adamın yüzünü gördün mü? Masum olduğuna yeminler
edip duruyordu... Yine de herkes bu işin artık kapandığını söylüyor.")*

**Innkeeper:** *(Sesini alçaltıp etrafa göz gezdirerek)* "Over? I
wouldn't be so sure. That **Drunkard** who's always parked at my bar
wouldn't shut up last night. Kept muttering about seeing something
strange on the night of the murder."
*("Kapandı mı? O kadar emin olmazdım. Benim barda hep takılan şu
**Sarhoş** dün gece hiç susmadı. Cinayet gecesi garip bir şey gördüğünü
mırıldanıp durdu.")*

**Market Woman:** *(Elini sallayarak)* "Oh, come on! He's half-blind
from cheap ale. Nobody takes a word he says seriously."
*("Yok artık! Ucuz biradan gözleri yarı kör olmuş onun. Söylediği tek
bir kelimeyi kimse ciddiye almıyor.")*

**Innkeeper:** "Maybe... Either way, he's probably already back on his
stool at the tavern, drinking himself silly."
*("Belki... Her halükârda muhtemelen çoktan meyhanedeki taburesine
geçmiş, kör kütük sarhoş oluyordur.")*

**Herald of Death (Player):** *(İç ses)* "A drunkard who saw something
on the night of the murder... Living eyes miss what they don't want to
see, but I won't. I should head to the tavern."
*("Cinayet gecesi bir şey gören bir sarhoş... Yaşayanların gözleri
görmek istemediklerini kaçırır, ama ben kaçırmam. Meyhaneye
gitmeliyim.")*

> **POP-UP 3**
> EN: Go to the tavern and find the Drunkard.
> TR: Meyhaneye git ve Sarhoş Adam'ı bul.

------------------------------------------------------------------------

## Chapter 3: Bar'ı İncele

**Mekân:** Meyhanenin içi.
**Karakterler:** Sarhoş Adam, Yan Kesici Çocuk.
**Sahne:** Sarhoş taburede birasını içiyor. Çocuk yanında ayakta durur,
ona bakar ve onunla şakalaşır.
**Sistem:** Kulak misafiri.
**Tetikleyici:** Oyuncu ruh formunda meyhaneye girip Sarhoş'a yaklaşır.

**Herald of Death (Player):** *(İç ses)* "There he is... just like the
innkeeper said. Drinking himself silly on that stool. Let's get closer."
*("İşte orada... tıpkı hancının dediği gibi. O taburede kör kütük
sarhoş oluyor. Biraz daha yaklaşalım.")*

**Pickpocket Kid:** *(Gülerek adamın omzuna hafifçe vurur)* "Still
trying to drown your sorrows in cheap ale, old man? Careful, you're
gonna fall off that stool before midnight."
*("Hâlâ dertlerini ucuz birada boğmaya mı çalışıyorsun ihtiyar? Dikkat
et, gece yarısı olmadan o tabureden düşeceksin.")*

**Drunkard:** *(Gülerek kupasını kaldırır, dili hafifçe dolanarak)*
"Hah! Mind your own business, you little rat. At least I'm honest about
my sins... unlike half this rotten town."
*("Hah! Kendi işine bak seni küçük fare. En azından ben günahlarım
konusunda dürüstüm... bu kokuşmuş kasabanın yarısının aksine.")*

**Pickpocket Kid:** *(Alaycı bir gülümsemeyle)* "Sure, sure. Keep
talking like that and I might actually start believing you."
*("Tabii, tabii. Böyle konuşmaya devam edersen sana gerçekten inanmaya
başlayacağım.")*

**Herald of Death (Player):** *(İç ses)* "They're comfortable with each
other... The drunk won't open up to a stranger. But this kid's mind is
wide open. If I take control of him, I can get the drunk to talk."
*("Birbirleriyle samimiler... Sarhoş bir yabancıya açılmaz. Ama bu
çocuğun zihni tamamen savunmasız. Kontrolü ele alırsam sarhoşu
konuşturabilirim.")*

> **POP-UP 4** (Puppet özelliği burada açılır)
> EN: Puppet ability unlocked. Possess the Pickpocket Kid and talk to the
> Drunkard.
> TR: Puppet özelliği açıldı. Yan Kesici Çocuk'u ele geçir ve Sarhoş
> Adam ile konuş.

------------------------------------------------------------------------

## Chapter 4: Sarhoş Adam'dan Bilgi Al (İlk Puppet ve Sorgu)

**Mekân:** Meyhanenin içi, bar tezgâhı.
**Karakterler:** Yan Kesici Çocuk (oyuncu), Sarhoş Adam.
**Sistem:** Puppet.
**Tetikleyici:** Oyuncu Çocuk'u ele geçirir ve Sarhoş'la konuşur.

**Pickpocket Kid (Player):** "Alright, alright, keep drinking, old man.
Hey... speaking of this rotten town, what do you make of that guy they
hanged in the square? Think he really did it?"
*("Tamam, tamam, içmene bak ihtiyar. Hey... bu kokuşmuş kasabadan
bahsetmişken, meydanda astıkları şu adam hakkında ne diyorsun? Sence
gerçekten o mu yaptı?")*

**Drunkard:** *(Bir yudum alır, sesini alçaltıp etrafa göz gezdirir)*
"*Hic*... Don't make me laugh, kid. That poor bastard couldn't hurt a
fly. If you ask me, they hanged the wrong man."
*("Hık... Güldürme beni evlat. O zavallı bir sineği bile incitemezdi.
Bana sorarsan yanlış adamı astılar.")*

**Pickpocket Kid (Player):** "Big words for a guy three mugs deep. Why?
Did you see something that night?"
*("Üç kupa devirmiş biri için büyük laflar. Neden? O gece bir şey mi
gördün?")*

**Drunkard:** "Maybe I did... *Hic*... The night of the murder, I was
stumbling home past the **Merchant's manor**. Right there on the ground
near the manor... I swear I saw **blood trails**. Fresh ones."
*("Belki de gördüm... Hık... Cinayet gecesi, **Tüccar'ın konağının**
etrafından sendeleye sendeleye eve dönüyordum. Tam orada, konağın
yakınında yerde... yemin ederim **kan izleri** gibi bir şey gördüm. Taze
izlerdi.")*

**Pickpocket Kid (Player):** "Blood trails? Did you see who came out of
there?"
*("Kan izleri mi? Oradan kimin çıktığını gördün mü?")*

**Drunkard:** "Just before I ducked into the shadows, the **Young Maid**
rushed right out of there, looking pale as a ghost. She didn't see me...
*Hic*... Now shut up and let me finish my beer before we both end up on
the gallows."
*("Tam gölgelere sinmeden hemen önce, **Genç Hizmetçi** yüzü hayalet gibi
bembeyaz, aceleyle oradan çıktı. Beni görmedi... Hık... Şimdi çeneni
kapa da biramı bitireyim, yoksa ikimiz de darağacını boylayacağız.")*

**Herald of Death (Player):** *(İç ses)* "Blood trails around the
manor... and the Young Maid rushing out of there. She knows what
happened that night. Time to head to the manor."
*("Konağın etrafında kan izleri... ve oradan aceleyle çıkan Genç
Hizmetçi. O gece ne olduğunu biliyor. Konağa gitme vakti.")*

> **POP-UP 5**
> EN: Head to the Merchant's manor and find the Young Maid.
> TR: Tüccar'ın konağına git ve Genç Hizmetçi'yi bul.

------------------------------------------------------------------------

## Chapter 5: Hizmetçiyi İncele

**Mekân:** Tüccar'ın konağı, mutfak.
**Karakter:** Genç Hizmetçi. İşine odaklı olduğu için iradesi yüksektir.
**Sistem:** Kulak misafiri.
**Tetikleyici:** Oyuncu ruh formunda mutfağa girer. Hizmetçi tezgâhın
başında kendi kendine, sesli konuşmaktadır.

**Young Maid:** "Focus... If the Merchant catches me slacking, I'm
finished. Ugh, I wonder if the **Sleepy Guard** is still at the back
gate... Every time he smiles at me, I completely lose my head."
*("Odaklan... Tüccar kaytardığımı yakalarsa bittim. Off, acaba **Uykulu
Muhafız** hâlâ arka kapıda mı... Bana her gülümsediğinde aklım tamamen
başımdan gidiyor.")*

> **POP-UP 6**
> EN: Possess the Young Maid to search the manor.
> TR: Konağı aramak için Genç Hizmetçi'yi ele geçir.

------------------------------------------------------------------------

## Chapter 6: Konağı İncele

**Mekân:** Tüccar'ın konağının içi.
**Karakter:** Genç Hizmetçi.
**Sistem:** Başarısız Puppet denemesi. Ruh formunda eşyalarla etkileşim
yok.

**Tetikleyici (isteğe bağlı):** `(korundu)` Oyuncu ruh formunda yemek
odasındaki büfenin çekmecesine bakar.

**Herald of Death (Player):** `(korundu)` "I cannot touch anything in
this form. I need hands... hers."
*("Bu formda hiçbir şeye dokunamam. Ellere ihtiyacım var...
onunkilere.")*

**Tetikleyici:** Oyuncu Hizmetçi'yi ele geçirmeyi dener. Yüksek irade
yüzünden deneme başarısız olur ve şu satır altyazı olarak geçer.
Hizmetçi mutfaktan çıkıp salona, ön pencerenin başına geçer.

**Herald of Death (Player):** *(İç ses / Altyazı)* "Her mind is too
guarded right now... I can't force my way in. Unless I give her a reason
to lose focus."
*("Zihni şu an fazla tetikte... Zorla giremem. Tabii odağını kaybetmesi
için ona bir sebep vermezsem.")*

> **POP-UP 7** `(düzeltildi)`
> EN: Possess the Sleepy Guard outside and draw the Young Maid's
> attention.
> TR: Dışarıdaki Uykulu Muhafız'ı ele geçir ve Genç Hizmetçi'nin
> dikkatini çek.

------------------------------------------------------------------------

## Chapter 7: İrade Kırma

**Mekân:** Konağın ön bahçesi, salon penceresinin dışı.
**Karakterler:** Uykulu Muhafız (oyuncu), Genç Hizmetçi.
**Sistem:** Puppet, eşya alma ve atma, irade düşmesi.
**Sahne:** Muhafız konağın arkasında, servis kapısının yanındaki
sandalyesinde oturur. Hizmetçi salondadır.
**Tetikleyici 1:** Oyuncu Muhafız'ı ele geçirir.

**Herald of Death (Player):** `(düzeltildi)` "She went into the parlor.
I need to draw her to the window."
*("Salona geçmiş. Onu pencereye çekmem lazım.")*

> **POP-UP 8** `(korundu)`
> EN: Pick up a stone and throw it at the window.
> TR: Yerden bir taş al ve pencereye at.

**Tetikleyici 2:** Oyuncu ön bahçeden taş alıp salonun ön penceresine
atar. Cam kırılmaz. Pencere açılır ve Hizmetçi dışarı bakar.

**Young Maid:** `(korundu)` "Who's there?! ... Oh. It's you."
*("Kim var orada?! ... Ah. Sensin.")*

**Sleepy Guard (Player):** "Hey... Just wanted to check if you were
doing alright in here. You've been working too hard."
*("Hey... İçeride iyi misin diye bakmak istedim. Çok fazla
çalışıyorsun.")*

**Young Maid:** *(Kızararak, elindeki bezi düşürür — irade kırılır)*
"Oh! Y-you came all the way here just to ask that? I... I'm fine,
really! My heart is racing..."
*("Ah! S-sadece bunu sormak için mi buraya kadar geldin? Ben... iyiyim,
gerçekten! Kalbim yerinden çıkacak...")*

**Herald of Death (Player):** *(İç ses)* "There it is. Her mind is wide
open. Time to switch vessels."
*("İşte bu. Zihni tamamen savunmasız. Beden değiştirme vakti.")*

> **POP-UP 9**
> EN: Leave the guard's body and possess the distracted Young Maid.
> TR: Muhafız'ın bedeninden çık ve dikkati dağılan Genç Hizmetçi'yi ele
> geçir.

------------------------------------------------------------------------

## Chapter 8: Yemek Odasını Araştırma

**Mekân:** Tüccar'ın konağı, yemek odası (zemin kat).
**Karakter:** Genç Hizmetçi (oyuncu).
**Sistem:** Puppet bedeniyle eşya arama. İki arama noktası: büfe, sonra
şömine rafı.

> **POP-UP 10** `(yeni)`
> EN: Search the drawers in the dining room.
> TR: Yemek odasındaki çekmeceleri ara.

**Herald of Death (Player):** *(Büfeyi arar — İç ses)* `(düzeltildi)`
"Silverware, porcelain, napkins... Nothing out of the ordinary here."
*("Gümüş takımlar, porselenler, peçeteler... Burada sıradışı hiçbir şey
yok.")*

**Herald of Death (Player):** *(Şömine rafına baktıktan sonra — İç ses)*
`(düzeltildi)` "Nothing... Just plates and trinkets. If she's hiding
something, it's not in this room. I need to look elsewhere in the
manor."
*("Hiçbir şey... Sadece tabaklar ve ıvır zıvır. Bir şey saklıyorsa bu
odada değil. Konağın başka bir yerine bakmalıyım.")*

> **POP-UP 11**
> EN: Nothing useful found here. Search the rest of the manor.
> TR: Burada işe yarar bir şey bulunamadı. Konağın geri kalanını
> araştır.

------------------------------------------------------------------------

## Chapter 9: Kilitli Yatak Odası

**Mekân:** Tüccar'ın konağı, üst kat, yatak odasının kapısının önü.
**Karakterler:** Genç Hizmetçi (oyuncu), Soylu Kadın, Zengin Tüccar
(kapının arkasında).
**Sistem:** Kilitli kapı. Konuşma kapının arkasından duyulur, oyuncu
satırları kendi ilerletir.
**Tetikleyici:** Oyuncu kapıyı açmayı dener.

**Herald of Death (Player):** *(Kapı kolunu dener — İç ses)* "Locked.
And there are voices inside... Let's listen."
*("Kilitli. İçeriden de sesler geliyor... Dinleyelim.")*

**Noblewoman:** "Are you still working on those trade ledgers? Dinner is
almost ready, and the roast is going to get cold."
*("Hâlâ şu ticaret defterleriyle mi uğraşıyorsun? Akşam yemeği neredeyse
hazır, rosto soğuyacak.")*

**Rich Merchant:** "Just finishing up, dear. The silk shipment from the
port finally arrived, so I had to double-check the numbers."
*("Bitirmek üzereyim hayatım. Limandan ipek sevkiyatı sonunda geldi,
rakamları tekrar kontrol etmem gerekti.")*

**Noblewoman:** `(düzeltildi)` "You spend way too much time in this
room. At least let the maid in tomorrow to dust the shelves."
*("Bu odada çok fazla vakit geçiriyorsun. En azından yarın hizmetçiyi
içeri al da rafların tozunu alsın.")*

**Rich Merchant:** "I'd rather not have anyone moving my papers around.
I'll just lock it up and keep the **key** in my pocket as usual. I'm
heading to the tavern for a drink before bed—go ahead and eat without
me."
*("Kimsenin kâğıtlarımı karıştırmasını istemem. Her zamanki gibi
kilitleyip **anahtarı** cebimde tutacağım. Ben bara gidiyorum, uyumadan
önce bir şeyler içeceğim, sen bensiz ye.")*

**Herald of Death (Player):** *(İç ses)* "Just everyday talk... Still,
if the maid hid something in this manor, I need to check every room."
*("Sadece gündelik konuşmalar... Yine de hizmetçi bu konakta bir şey
sakladıysa her odaya bakmam gerek.")*

**Sonrası:** Tüccar odadan çıkar, merdivenlerden inip meyhaneye yürür.
Soylu Kadın arkasından çıkar, kapı kapanır ve kilitli kalır; Soylu Kadın
yemek odasına iner.

> **POP-UP 12**
> EN: The door is locked. Follow the Rich Merchant to the tavern to get
> the key.
> TR: Kapı kilitli. Anahtarı almak için Zengin Tüccar'ı bara takip et.

------------------------------------------------------------------------

## Chapter 10: Zengin Tüccar'ı Bul (Ruh Modu)

*Diyalogsuz, oynanış akışı.*

**Akış:** Tüccar meyhanede tezgâhın önündeki tabureye oturur ve içmeye
başlar. Oyuncu ruh modunda meyhaneye girip onu görür.

> **POP-UP 13**
> EN: Find a nearby NPC to possess and go to the Healer Woman for a
> sleeping potion.
> TR: Yakındaki bir NPC'yi ele geçir ve uyku ilacı almak için Şifacı
> Kadın'a git.

------------------------------------------------------------------------

## Chapter 11: Şifacı Kadına Git

**Mekân:** Şifacı Kadın'ın evinin önü. Evin yanında küçük bir masa, üstünde
iki şişe: kırmızı ve açık mavi.
**Sistem:** İki seçenekli karar. Oyuncu iradesi zayıf herhangi bir bedenle
Şifacı'dan ilaç ister; Şifacı bilmeceyi söyler ve iki şişe masada belirir.
Oyuncu birini alır. Şişeler belirmeden hemen önce checkpoint alınır.

**Healer Woman:** `(yeni)` "Trouble sleeping? There are two bottles on my
table, I brewed them both."
*("Uykusuzluk mu? Masamda iki şişe var, ikisini de ben yaptım.")*

**Healer Woman:** `(yeni)` "But which is which, that's for you to tell:
the colour of roses lulls to sleep, the rest dries up."
*("Ama hangisi hangisi, onu sen bil: Güllerin rengi uyutur, gerisi
kurutur.")*

**Healer Woman:** `(yeni)` "Take one. Take the wrong one, and the sleeper
never wakes."
*("Birini al. Yanlışını alırsan, uyuyan bir daha uyanmaz.")*

- **Kırmızı ilaç:** uyutur, oyun devam eder.
- **Açık mavi ilaç:** öldürür. Chapter 12'de bardağa katılırsa Tüccar
  yığılır ve Level Failed olur; oyun şişe seçiminden önceki checkpoint'e
  döner.

> **POP-UP 14**
> EN: Return to the tavern with the sleeping potion.
> TR: Uyku ilacıyla meyhaneye geri dön.

------------------------------------------------------------------------

## Chapter 12: Zengin Tüccar'ı Uyut ve Kasayı Aç

**Akış:**
1. İlaç meyhaneye getirilir. Hancı'nın bedenine girilir, ilaç yerden
   alınır ve Tüccar'ın önündeki bira bardağına katılır. Kısa bir süre
   sonra (oyunda yaklaşık 8 saniye; "birkaç dakika" kısaltıldı) Tüccar
   tezgâha yığılıp uyuyakalır.
2. Yan Kesici Çocuk'a girilip uyuyan Tüccar'ın belindeki anahtar
   çalınır. Çocuk'un bedeninden çıkılınca anahtar yere düşer.
3. Genç Hizmetçi'ye girilip anahtar alınır, konağın üst katındaki
   kilitli yatak odası açılır.
4. Kanıtlar odadaki kasadadır. Kasanın kadranı çevrilerek şifre
   hissedilir (doğru sayıya yaklaşınca kadran titrer), kasa açılır ve
   kanıt çuvalı ortaya çıkar.

**Yanlış ilaç:** Bardağa açık mavi ilaç katılırsa Tüccar aynı şekilde
yığılır, ama uyanmaz.

**Herald of Death (Player):** *(Altyazı)* `(yeni)` "His breath... stopped.
That was no sleep."
*("Nefesi... kesildi. Bu uyku değildi.")*

> **LEVEL FAILED** `(yeni)`
> TR: Zengin Tüccar zehirlendi. Güllerin rengi uyutur, gerisi kurutur.

> **POP-UP 15** `(düzeltildi)`
> EN: Possess the Innkeeper to drug the Merchant's drink, steal the key
> as the Pickpocket Kid, and unlock the room as the Young Maid.
> TR: Hancı'yı ele geçirip Tüccar'ın içkisine ilaç at, Yan Kesici Çocuk
> ile anahtarı çal ve Genç Hizmetçi ile odayı aç.

**Herald of Death (Player):** *(Tüccar uyuyunca — Altyazı)* `(yeni)`
"He's out. Now I need quick fingers to take the key from his belt."
*("Uyudu. Şimdi belindeki anahtarı almak için hızlı parmaklara ihtiyacım
var.")*

**Herald of Death (Player):** *(Anahtar çalınınca — Altyazı)* `(yeni)`
"I have the key. I should leave it by the tavern exit and pick it up
with the Maid."
*("Anahtar bende. Onu meyhanenin çıkışına bırakıp Hizmetçi'yle
almalıyım.")*

**Herald of Death (Player):** *(Kapı açılınca — Altyazı)* `(yeni)`
"Unlocked. Let's see what the Merchant is hiding here."
*("Kilit açıldı. Bakalım Tüccar burada ne saklıyor.")*

> **POP-UP 16**
> EN: Turn the dial slowly. It trembles near the right number.
> TR: Kadranı yavaşça çevir. Doğru sayıya yaklaşınca titrer.

**Herald of Death (Player):** *(Kasa açılınca — İç ses)* `(yeni)` "A
bloodied dagger... and forged ledgers. So the proof was here all along,
in the Merchant's own safe. An innocent man was hanged for this. Now I
can clear his name."
*("Kanlı bir hançer... ve sahte hesap defterleri. Demek kanıt hep
buradaydı, Tüccar'ın kendi kasasında. Masum bir adam bunun için asıldı.
Artık adını temize çıkarabilirim.")*

------------------------------------------------------------------------

## Chapter 13: Kanıtlar ve Özgürlük

**Mekân:** Konak, sonra kasaba meydanı (ilan panosunun önü).
**Karakter:** Genç Hizmetçi (oyuncu), sonra Ölümün Elçisi.
**Sistem:** Eşya taşıma, otomatik final sahnesi.

> **POP-UP 17** `(yeni)`
> EN: Take the evidence and leave it at the notice board in the square.
> TR: Kanıtları al ve meydandaki ilan panosuna bırak.

**Akış:**
1. Hizmetçi kasadaki kanıt çuvalını alır ve meydandaki ilan panosunun
   önüne bırakır.
2. Kasabalılar (Pazarcı Kadın, Yaşlı İhtiyar, Demirci Ustası, Şifacı
   Kadın, Hancı, Yan Kesici Çocuk, Soylu Kadın) panonun önüne toplanır.
3. Elçi kendiliğinden Hizmetçi'nin bedeninden çıkar ve darağacındaki
   Masum Ruh'a doğru ilerler. Oyuncunun kontrolü yoktur.
4. Ruh'un zinciri kopar; Ruh ağlamayı bırakır, gözyaşlarını siler ve
   sakin bir duruşla yükselerek kaybolur.
5. Ekran kararır ve siyah ekranda Hades ile Elçi konuşur:

**Hades:** `(yeni)` "You have saved another innocent soul."
*("Masum bir ruhu daha kurtardın.")*

**Herald of Death (Player):** `(yeni)` "The bonds were truly strong this
time."
*("Bu sefer bağlar gerçekten kuvvetliydi.")*

**Hades:** `(yeni)` "Some bonds are nearly impossible to break. Do not
tire yet, we have much more work to do..."
*("İşte bazı bağların kopması imkansıza yakındır. Şimdiden yorulma, daha
çok işimiz var...")*

**Bölüm sonu.**

------------------------------------------------------------------------

## Bölümlere Göre Varlık ve Oyun Durumu

Chapter 1–13 oyunda (`MainGameScene`) bu dosyadaki metinlerle kuruludur.

| Chapter | Oyunda olan | Eksik |
|---|---|---|
| 1 | Tamamen kurulu | — |
| 2 | Meydan kulak misafiri, Hancı sonra hana yürüyüp tezgâhın arkasına geçiyor | — |
| 3 | Meyhane kulak misafiri, Sarhoş taburede, Çocuk yanında; puppet sahne sonunda açılıyor | — |
| 4 | Çocuk bedeniyle sorgu | — |
| 5 | Hizmetçi yeni konağın mutfağında, sabit çekimle kulak misafiri | — |
| 6 | Büfe ipucu, başarısız ele geçirme altyazısı; Hizmetçi salona yürüyor | — |
| 7 | Muhafız arka kapıda; ön bahçede 3 taş; salon penceresinin kanadı açılıyor; pencere diyaloğu; irade düşüyor | Hizmetçi'nin pencereden bakma animasyonu |
| 8 | Yemek odasında büfe ve şömine rafı araması | — |
| 9 | Kilitli yatak odası kapısı, kapı diyaloğu, Tüccar ve Soylu Kadın'ın odadan çıkıp yürümesi | Kapı arkası için ayrı kamera çekimi |
| 10 | Tüccar tabureye oturup içiyor (`ZenginTuccar_SitDrink`), tetikleyici | — |
| 11 | Bilmece diyaloğu, masada kırmızı ve açık mavi şişe, seçimden önce checkpoint | Şifacı için konuşma animasyonu |
| 12 | İlacı katma, Tüccar'ın uyuması (`ZenginTuccar_Sleep`), mavi ilaçta Level Failed, anahtarı çalma, kilidi açma, kasa mini oyunu, kapanış diyaloğu | Kanıt çuval modeliyle temsil ediliyor (hançer, defter yok); ilaç katma ve çalma animasyonları |
| 13 | Kanıt çuvalı, panoya bırakma, 7 kasabalının toplanması, Ruh'un gözyaşını silip idle'da yükselmesi, kararma ve Hades diyaloğu | Ruh için ayrı bir özgürleşme efekti yok, sadece yükselip küçülüyor; diyalogdan sonra oyun bekliyor, menüye dönüş yok |
