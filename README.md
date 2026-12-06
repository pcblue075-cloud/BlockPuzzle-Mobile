# Renk Patlaması — Unity Android

30 seviyeli, mobil için hazırlanmış basit Match-3 renk eşleştirme prototipi.

## Gereksinimler
- Unity 2022.3.50f1 (2022.3 LTS)
- Android Build Support, Android SDK & NDK Tools ve OpenJDK (Android derlemesi için)

## Projeyi açma
1. Bu depoyu ZIP olarak indirin veya klonlayın.
2. Unity Hub'da **Add > Add project from disk** ile depo klasörünü seçin.
3. Unity projeyi açıp paketleri yükledikten sonra `Assets/Scenes/Main.unity` sahnesi Editor kurulum betiği tarafından oluşturulur.
4. Main sahnesini açıp **Play** düğmesine basın.

## Oynanış
- 7 sütun × 8 satır oyun tahtası
- Yan yana iki taşı seçerek yer değiştirin
- Aynı renkten en az 3 taşı eşleştirin
- 30 seviye, puan hedefi, hamle sayısı, yeniden deneme ve sonraki seviye

## Android derlemesi
Unity Hub'dan Android Build Support bileşenlerini kurun. Unity'de **File > Build Settings > Android > Switch Platform** yolunu izleyin. Test için **Build** ile APK, mağaza yüklemesi için **Build App Bundle** ile AAB oluşturabilirsiniz.

> Durum: Kaynak proje GitHub'a yüklendi. Bu ortamda Unity Editor bulunmadığından proje henüz Unity içinde çalıştırılarak doğrulanmadı ve APK/AAB üretilmedi.
