using System;

namespace OrnekUygulama
{
    class Program
    {
        static void Main(string[] args)
        {
            // ---------------- INT 4 İŞLEM ----------------
            int a = 10;
            int b = 5;

            int toplam = a + b;
            int cikarma = a - b;
            int carpma = a * b;
            int bolme = a / b;

            Console.WriteLine("----- INT DEĞİŞKENLERLE 4 İŞLEM -----");
            Console.WriteLine("Sayı 1 = " + a);
            Console.WriteLine("Sayı 2 = " + b);
            Console.WriteLine("Toplam = " + toplam);
            Console.WriteLine("Çıkarma = " + cikarma);
            Console.WriteLine("Çarpma = " + carpma);
            Console.WriteLine("Bölme = " + bolme);

            Console.WriteLine(); // boş satır

            // ---------------- DOUBLE 4 İŞLEM ----------------
            double x = 10.5;
            double y = 2.5;

            double toplam1 = x + y;
            double fark = x - y;
            double carpim = x * y;
            double bolum = x / y;

            Console.WriteLine("----- DOUBLE DEĞİŞKENLERLE 4 İŞLEM -----");
            Console.WriteLine("Sayı 1 = " + x);
            Console.WriteLine("Sayı 2 = " + y);
            Console.WriteLine("Toplam = " + toplam1);
            Console.WriteLine("Fark = " + fark);
            Console.WriteLine("Çarpım = " + carpim);
            Console.WriteLine("Bölüm = " + bolum);

            Console.WriteLine(); // boş satır

            // ---------------- KİŞİSEL BİLGİLER (STRING) ----------------
            string ad = "Zehra";
            string soyad = "Yıldız";
            string cinsiyet = "Kadın";
            string medeniDurum = "Bekar";
            string sehir = "Antalya";
            string meslek = "Ev Kadını";
            string evTipi = "2+1 daire";
            string mahalle = "Konyaaltı";
            string uyanmaSaati = "07:30";
            string uykuSaati = "23:45";
            string kahvaltiMenusu = "peynir, zeytin, bal, yumurta ve çay";
            string temizlikIsleri = "süpürge yapmak, toz almak ve yerleri silmek";
            string ogleYemegi = "zeytinyağlı sebze yemeği ve yoğurt";
            string aksamYemegi = "çorba, makarna ve salata";
            string hobiler = "kitap okumak, yürüyüş yapmak ve dizi izlemek";

            // ---------------- SAYISAL DEĞİŞKENLER (INT / DOUBLE) ----------------
            int yas = 36;
            int gunlukAdim = 7500;
            int haftalikTemizlikSuresi = 12; // saat
            int aylikMarketZiyareti = 8;
            int kediYasi = 4;
            int kediOgunu = 3;

            double aylikMarketHarcamasi = 6200.75;
            double kediMamaTutari = 950.50;
            double bakimMasrafi = 1800.00;
            double gunlukSuTuketimi = 2.5;

            // ---------------- EVCİL HAYVAN ----------------
            string kediAdi = "Mırmır";
            string kediCinsi = "Tekir";
            string kediAliskanligi = "sabahları cam kenarında uyumak";
            string kediBakimi = "tüy tarama ve mama kabını temizleme";

            // ---------------- KOMPOZİSYON ----------------
            string kompozisyon =
                "Benim adım " + ad + " " + soyad + ". " +
                yas + " yaşında, " + medeniDurum + " bir " + meslek + "yım. " +
                sehir + " şehrinin " + mahalle + " semtinde bulunan " +
                evTipi + " bir evde yaşıyorum. \n\n" +

                "Güne her sabah saat " + uyanmaSaati + " civarında uyanarak başlarım. " +
                "Kahvaltıda genellikle " + kahvaltiMenusu + " tüketirim. " +
                "Kahvaltıdan sonra evin düzeniyle ilgilenirim. Bu sırada " +
                temizlikIsleri + " gibi işleri yaparım. Haftada yaklaşık " +
                haftalikTemizlikSuresi + " saatimi ev temizliğine ayırırım. \n\n" +

                "Evde benimle birlikte yaşayan " + kediCinsi +
                " cinsi kedim " + kediAdi + " de günlük rutinimin önemli bir parçasıdır. " +
                kediAdi + " " + kediYasi + " yaşındadır ve günde " +
                kediOgunu + " öğün mama yer. " +
                "Onun bakımı kapsamında " + kediBakimi +
                " ve en sevdiği alışkanlığı olan " + kediAliskanligi +
                " ile ilgilenirim. Aylık mama masrafı ortalama " +
                kediMamaTutari + " TL’dir. \n\n" +

                "Öğle saatlerinde kendime " + ogleYemegi +
                " hazırlarım. Günlük ortalama " + gunlukAdim +
                " adım yürüyüş yaparak sağlığıma dikkat ederim ve " +
                "günde yaklaşık " + gunlukSuTuketimi +
                " litre su tüketirim. \n\n" +

                "Market alışverişimi ayda ortalama " +
                aylikMarketZiyareti + " kez yaparım ve bu alışverişlerin " +
                "aylık toplam tutarı yaklaşık " + aylikMarketHarcamasi +
                " TL’yi bulur. Ayrıca kişisel bakımım için ayda ortalama " +
                bakimMasrafi + " TL harcarım. \n\n" +

                "Akşam saatlerinde " + aksamYemegi +
                " hazırlayarak günü tamamlarım. Boş zamanlarımda " +
                hobiler +
                ". Günün sonunda kedim " + kediAdi +
                " ile vakit geçirir ve saat " + uykuSaati +
                " civarında uyumaya geçerim.";

            Console.WriteLine("----- DETAYLI GÜNDELİK HAYAT KOMPOZİSYONU -----\n");
            Console.WriteLine(kompozisyon);
        }
    }
}
