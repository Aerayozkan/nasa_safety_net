using System;
using System.Runtime.InteropServices.Marshalling;
class Program
{
    enum tehtidtürü
    {
        guvenli,
        uyari,
        saldiri,
        kritik
    }
    struct sunucu
    {
        public string İPadresi;
        public tehtidtürü durum;

    }
    class guvenlikagi
    {
        public  int toplamriskskoru;
        
        private sunucu [] sunucular = new sunucu[5];
        public sunucu this[int indeks]
        {
            get
            {
                return sunucular[indeks];
            }
            set
            {
                sunucular[indeks] = value;
            }
            
        }   
        public void riskekle(params int[] riskler)
        {
            int toplamriskskoru2 = 0;
            for(int i = 0;i < riskler.Length; i++)
            {
                toplamriskskoru2 += riskler[i];
            }
            toplamriskskoru +=toplamriskskoru2 ;
        }  
        public void sistemanalizi(ref int skor,out string AcilDurumKodu)
        {
            if (skor >= 100)
            {
                AcilDurumKodu = "sistem çöktü";
                System.Console.WriteLine(AcilDurumKodu);
            }
            else
            {
                AcilDurumKodu = "durum kontrol altında";
                System.Console.WriteLine(AcilDurumKodu);
            }
            skor = 0;
        }
        public string SistemiKapat(int saniye)
        {
            System.Console.WriteLine("sistemin kapanmasına kalan süre: " + saniye);
            if (saniye == 0)
            {
                return "sistem fişi çekildi";
            }
            else
            {
                return SistemiKapat(saniye - 1);
            }
        }
        public static guvenlikagi operator +(guvenlikagi a,guvenlikagi b)
        {

            int yeniguvenlikagı = a.toplamriskskoru + b.toplamriskskoru;
            guvenlikagi yeniAg = new guvenlikagi();
            yeniAg.toplamriskskoru = yeniguvenlikagı;
            return yeniAg;
        }
        static void Main()
        {
            guvenlikagi ag1 = new guvenlikagi();
            guvenlikagi ag2 = new guvenlikagi();
            sunucu s1 = new sunucu();
            s1.İPadresi= "192.168.1.1";
            s1.durum = tehtidtürü.uyari;
            ag1[0] = s1;
            sunucu s2 = new sunucu();
            s2.İPadresi = "192.168.1.50";
            s2.durum = tehtidtürü.kritik;
            ag2[0] = s2;
            ag1.riskekle(40,50,20);
            ag2.riskekle(70,60,30);
            guvenlikagi yeniag = ag1 + ag2;
            System.Console.WriteLine("yeni ağın güvemlik skoru" + yeniag.toplamriskskoru);
            string mesaj;
            yeniag.sistemanalizi(ref yeniag.toplamriskskoru,out mesaj);
            System.Console.WriteLine("sistemin mesajı: " + mesaj);
            System.Console.WriteLine("sistemin toplam risk skoru " + yeniag.toplamriskskoru);
            System.Console.WriteLine("-----------------------------------------");           
            System.Console.WriteLine(yeniag.SistemiKapat(5));


        }

    }
}