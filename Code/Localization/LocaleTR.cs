// <copyright file="LocaleTR.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleTR.cs
// Numbered translation entries map to LocaleEN.cs via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleTR : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (Gerçekçi İmza Binaları)", // 0

            // Tabs
            "İşlemler", // 1
            "Hakkında", // 2

            // Groups
            "İmza bina bonusları", // 3
            "İmza binaların kilidini aç", // 4
            "Yerleştirme", // 5
            "Mevcut şehir", // 6
            "Bilgi", // 7
            "Hata ayıklama / Günlük", // 8

            // Signature Bonuses
            "Şehir geneli bonusları", // 9
            "• <Yalnızca ilk kopya> **(varsayılan)** = benzersiz veya imza bina türü başına bir şehir geneli bonus kaynağı.\n• <Şehir geneli bonusları yok> = bu binaların genel şehir bonuslarını kapatır. Çekicilik ayrıdır.\n• <Vanilla birikimi> = yerleştirilen her kopya sayılır.\nNot: <yeşil bonus metni> bonus kapalıyken de görünür; bina açıklamasının parçasıdır.\nSayılar için **Durum**, gerçek şehir değiştiricileri için **Hakkında > Durum raporunu günlüğe yaz** bölümüne bakın.", // 10
            "Yalnızca ilk kopya", // 11
            "Şehir geneli bonusları yok", // 12
            "Vanilla birikimi", // 13

            // Independent city-wide Attractiveness
            "Şehir geneli çekicilik", // 14
            "Bölgesi ne olursa olsun **tüm** benzersiz ve imza binaların şehir geneli çekiciliği için tek kural.\n• <Yalnızca ilk kopya> **(varsayılan)** = uygun tür başına bir şehir geneli çekicilik bonusu.\n• <Vanilla birikimi> = her kopya şehir geneli çekicilik bonusunu ekler.\n• <Çekicilik bonusu yok> = uygun benzersiz ve imza binaların şehir geneli çekiciliği yok sayılır.\n**Çekicilik turist çeker.** Her binanın kendi çekiciliği değişmez.\nNot: <yeşil bonus metni> bonus kapalıyken de görünür; bina açıklamasının parçasıdır.", // 15
            "Şehir geneli ayarını izle", // 16
            "Yalnızca ilk kopya", // 17
            "Vanilla birikimi", // 18
            "Çekicilik bonusu yok", // 19

            // Nearby Signature effects
            "Yakın çevre etkileri", // 20
            "• <Vanilla yakın çevre etkileri> **(varsayılan)** = Uygun benzersiz veya imza binaların her kopyası yakın çevre etkilerini korur.\n• <Yalnızca ilk kopya> = tür başına bir kopya.\n• <Yakın çevre etkileri yok> = normal etkileri kapatır; terk edilmiş binaların cezaları korunur.\n**Bina çekiciliği** değişmez.", // 21
            "Vanilla yakın çevre etkileri", // 22
            "Yalnızca ilk kopya", // 23
            "Yakın çevre etkileri yok", // 24

            // Signature Unlocks
            "Tüm imza binalarını aç", // 25
            "**AÇIK** = nüfus, bölgeleme veya diğer ilerleme şartları olmadan imza binalarını açar.\n**KAPALI** (varsayılan) = normal oyun ilerlemesi.\n**Önemli:** yalnızca <imza binalarını> açar.\nPolis Merkezi ve Merkezi İstihbarat Bürosu gibi diğer benzersiz hizmet binaları hâlâ oyunun ilerleme ağacındaki <gelişim puanları> ile açılır.", // 26
            "RSB toplu açma bildirimlerini gizle", // 27
            "**AÇIK** (varsayılan) = RSB tüm imza binalarının kilidini açarken çıkan bildirimleri gizler.\n- Oyunun normal bildirimleri, örneğin daha yüksek bir kilometre taşından başlarken, yine görünebilir.\n- Genel gizleme seçeneği önceliklidir. Tercihiniz korunur.", // 28

            // Multiple Unique
            "Birden fazla kopyaya izin ver", // 29
            "**AÇIK (varsayılan)** = oyunun benzersiz olarak işaretlediği tüm binaların, imza binalar dahil, birden fazla kopyasını yerleştirebilirsiniz.\n**KAPALI** = mümkün olduğunda şehir başına tek kopya sınırını geri getirir. <Anarchy> de yerleştirmeyi etkileyebilir.", // 30
            "Yerleştirirken binaları net göster", // 31
            "**AÇIK (varsayılan)** = <net bina görünümü>: benzersiz veya imza bina yerleştirirken otomatik karartmayı, renkli haritayı ve bilgi görünümünü engeller.\n**KAPALI** = normal otomatik gösterim.\nBilgi panelini istediğiniz zaman elle açabilirsiniz. <Toggle Overlays> önceliklidir.", // 32

            // Status
            "Benzersiz bina yerleştirme kuralı", // 33
            "**Birden fazla kopyaya izin veriliyor** = Şehir başına tek bina sınırı kapalı.\n**Her türden bir tane** = Normal sınır geçerli.\n<Anarchy> bağımsız olarak birden fazla kopyaya izin verebilir.\n**Sınırsız kopyaya hâlâ izin veriliyor** = Sınır hâlâ kapalı. Başka bir mod etkiliyor olabilir, ancak neden doğrulanmadı.\nYerleştirme kuralı hangi şehir bonuslarının etkin olduğunu göstermez.", // 34
            "İmza binalar", // 35
            "**Yerleştirilen** = tüm imza binaları.\n**Türler** = farklı bina türleri.\n<Ek kopyalar> = her türün ilki dışındakiler.\nŞehir bonusu olmayan binalar da dahil.", // 36
            "İmza binalarının şehir geneli bonusları", // 37
            "**Etkin / Toplam** = grup kurallarına göre sayılan imza bina bonus kaynakları / şehirde bulunanlar.\n<engelli> = grup kurallarıyla dışlanan kaynaklar, tüm ek binalar değil.\n**Çekicilik bağımsızdır:** kuralı izin verirse engellenen kaynak da çekicilik sağlayabilir.\nYakın çevre etkileri ve binanın kendi çekiciliği ayrıdır.", // 38
            // Other Unique city-wide bonuses
            "Diğer benzersiz binaların şehir geneli bonusları", // 39
            "Belediye binası gibi imza olmayan benzersiz binaların şehir geneli bonusları.\n**Etkin / Toplam** = grup kuralına göre sayılan kaynaklar / bulunanlar.\n<engelli> = kuralla dışlanan kaynaklar. Normal, benzersiz olmayan hizmetler sayılmaz.", // 40
            // Redundant mods
            "Gereksiz modlar algılandı", // 41
            "**Yok** = aynı çoklu yerleştirme işlevine sahip bilinen bir mod algılanmadı.\n<Anarchy> uyumludur ve burada listelenmez.\nYerleştirme işlevleri çakışmasın diye diğer sınırsız benzersiz bina modlarını kaldırın.", // 42
            // Localized Status values (not translated in log reports)
            "Şehir yüklenmedi", // 43
            "Yükleniyor…", // 44
            "Durumu görmek için önce bir şehir yükleyin", // 45
            "Birden fazla kopyaya izin veriliyor", // 46
            "Anarchy birden fazla kopyaya izin veriyor", // 47
            "Sınırsız kopyaya hâlâ izin veriliyor", // 48
            "Her türden bir tane", // 49
            "Karışık yerleştirme kuralları", // 50
            "{0} yerleştirildi | {1} tür | {2} ek kopya", // 51
            "{0}/{1} etkin | {2} engelli", // 52
            "Yok", // 53

            // About
            "Mod", // 54
            "Bu modun görünen adı.", // 55
            "Sürüm", // 56
            "Yüklü mod sürümü ve derleme türü.", // 57
            "Durum raporunu günlüğe yaz", // 58
            "Mevcut İmza bina sayılarını, şehir genelindeki bonusları ve yakın çevre etkilerini günlüğe yazar.\nAyarları veya etkileri değiştirmez.\nÖnce bir şehir yükleyin.", // 59
            "Bonus modlarını günlüğe karşılaştır", // 60
            "Hata ayıklama için:\nOyun Seçenekler menüsünde duraklatılmışken tüm şehir geneli bonus ve yakın çevre etkisi modlarını geçici olarak dener.\nArdından seçtiğiniz modları yeniden uygular.\nSonuçlar mod günlüğüne yazılır.\nÖnce bir şehir yükleyin.", // 61
            "Günlüğü aç", // 62
            "Mod günlüğünü veya yoksa günlükler klasörünü açar.", // 63

            // ---- New in v0.9.0 ----
            "Durum", // 64
            "Diğer benzersiz binalar", // 65
            "Konut şehir geneli", // 66
            "**Konut** imza binalarının şehir geneli bonusları. Kuralı binanın bölgesi belirler.\n• <Yalnızca ilk kopya> **(varsayılan)** = imza bina türü başına bir şehir geneli bonus.\n• <Şehir geneli bonusları yok> = Konut imza binalarından bonus yok.\n• <Vanilla birikimi> = yerleştirilen her kopya bonusunu ekler.\nNot: <yeşil bonus metni> bonus kapalıyken de görünür; bina açıklamasının parçasıdır.", // 67
            "Ticaret şehir geneli", // 68
            "**Ticaret** imza binalarının şehir geneli bonusları. Kuralı binanın bölgesi belirler.\n• <Yalnızca ilk kopya> **(varsayılan)** = imza bina türü başına bir şehir geneli bonus.\n• <Şehir geneli bonusları yok> = Ticaret imza binalarından bonus yok.\n• <Vanilla birikimi> = yerleştirilen her kopya bonusunu ekler.\nNot: <yeşil bonus metni> bonus kapalıyken de görünür; bina açıklamasının parçasıdır.", // 69
            "Sanayi şehir geneli", // 70
            "**Sanayi** imza binalarının şehir geneli bonusları. Ofis imza binalarının aşağıda ayrı kuralı vardır.\n• <Yalnızca ilk kopya> **(varsayılan)** = imza bina türü başına bir şehir geneli bonus.\n• <Şehir geneli bonusları yok> = Sanayi imza binalarından bonus yok.\n• <Vanilla birikimi> = yerleştirilen her kopya bonusunu ekler.\nNot: <yeşil bonus metni> bonus kapalıyken de görünür; bina açıklamasının parçasıdır.", // 71
            "Ofis şehir geneli", // 72
            "**Ofis** imza binalarının şehir geneli bonusları. Kuralı binanın bölgesi belirler.\n• <Yalnızca ilk kopya> **(varsayılan)** = imza bina türü başına bir şehir geneli bonus.\n• <Şehir geneli bonusları yok> = Ofis imza binalarından bonus yok.\n• <Vanilla birikimi> = yerleştirilen her kopya bonusunu ekler.\nNot: <yeşil bonus metni> bonus kapalıyken de görünür; bina açıklamasının parçasıdır.", // 73
            "Diğer benzersiz şehir geneli", // 74
            "Bölgelere ait imza binası **olmayan** benzersiz binaların şehir geneli bonusları.\nBelediye binaları, şehir bankaları ve benzersiz yönetim binaları gibi.\n• <Yalnızca ilk kopya> **(varsayılan)** = bina türü başına bir şehir geneli bonus.\n• <Şehir geneli bonusları yok> = bu binalardan bonus yok.\n• <Vanilla birikimi> = her kopya bonusunu ekler. Ek kopyalar için <Birden fazla kopyaya izin ver> gerekir.\nBenzersiz olmayan normal hizmetler asla değiştirilmez.", // 75
            "Şehrin çekiciliği", // 76
            "• <Yalnızca ilk kopya> = uygun benzersiz veya imza bina türü başına bir şehir geneli çekicilik bonusu.\n• <Vanilla birikimi> = her kopya katkıda bulunur.\n• <Çekicilik bonusu yok> = uygun binaların katkıları kapalı.\n**Bonus sayısı değil, seçilen kural gösterilir.**\nGerçek şehir değiştiricileri için **Hakkında > Durum raporunu günlüğe yaz**. Yeşil bina açıklamaları değişmez.", // 77
            "Park bölgesi şehir bonusu", // 78
            "Park bölgelerinin şehir geneli bonusları (1.7 ile yeni). Bu mod <bunları azaltmaz>.\nBonus veren park bölgesi politikası ve o bölgede uygun park binaları gerekir:\n**Hayvanat bahçesi mezuniyeti** = hayvanat bahçeleri (yüksekokul/üniversite), **Bakım** = eğlence parkları, **Hastalık** = doğa koruma alanları, **Vergi toleransı** = şehir parkları, **Park gururu** = seviyesi yükseltilmiş park türleri.\nDeğerler oyun sınırları dahil orijinaldir.", // 79
            "Şehir bonusu kontrolü", // 80
            "Oyunun kendi şehir bonusu sonucuyla modun sonucunu karşılaştıran son otomatik kontrol.\n**PASS** = yalnızca engellenen kopyalar bonus kaybeder; park bölgesi bonusları ve diğerleri oyunla eşleşir.\n**CHECK** = fark var; günlüğü gönderin.\nŞehir yüklenince, bonus ayarı değişince ve **Hakkında > Durum raporunu günlüğe yaz** kullanıldığında kontrol edilir. Oyunu birkaç saniye duraklatmadan çalıştırın.", // 81
            "{0} park bölgesi | henüz şehir bonusu yok", // 82
            "{0} park bölgesi | Gurur {1} | Vergi toleransı {2} | Hayvanat bahçesi mezuniyeti {3}/{4} | Bakım {5} | Hastalık {6}", // 83
            "Kontrol edilmedi – oyunu birkaç saniye çalıştırın", // 84
            "PASS | {0} | {1}", // 85
            "CHECK – günlüğe bakın | {0} | {1}", // 86
            "Çekicilik ve yakın çevre etkileri", // 87
            "Tüm imza bina bildirimlerini gizle", // 88
            "İmza binalarının kilidi açıldığında çıkan tüm bildirimleri gizler (varsayılan KAPALI):\n- RSB, ana oyun, DLC ve bölge paketleri dahildir; örn. Iceflake Arena ve Birleşik Krallık paketi binaları.\n- RSB kilit açma özelliği kapalıyken de çalışır. Toplu açma bildirimlerini gizlemeyi açmanız gerekmez.\n- **Etkilenmez:** Kilometre taşı ve park seviye atlama bildirimleri, oyun seçeneklerinde açıksa görünmeye devam eder.", // 89

            // Visitor capacity diagnostics
            "Ziyaretçi kapasitesini günlüğe yaz", // 90
            "Hata ayıklama için:\nİmza binalarının eğlence tesislerindeki ziyaretçi kapasitesini ve modun değiştirebileceği kapasiteleri ölçer.\nYalnızca okur, değişiklik yapmaz. Önce şehir yükleyin.", // 91
            "Kapasiteyi saatlik kaydet", // 92
            "Hata ayıklama için:\nOyun içi her saat bir günlük satırı: mekânlar, kapasite ve mevcut ziyaretçiler; imza, normal ve karma kullanımlı binalar ayrı.\nUzun ölçümler için. Yalnızca okur; mod yeniden yüklenince kapanır.", // 93
        };

        public LocaleTR(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
