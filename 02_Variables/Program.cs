using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Double Variables
            Console.OutputEncoding = System.Text.Encoding.Unicode;
            //double number;
            //number = 14.56;

            ////Console.WriteLine(number);

            //Console.WriteLine("***** Fiyat Listesi *****");
            //Console.WriteLine();

            //double applePrice, orangePrice, strawberryPrice, potatoPrice, tomatoPrice;

            //applePrice = 10.25;
            //orangePrice = 40.14;
            //strawberryPrice = 20.69;
            //potatoPrice = 25.85;
            //tomatoPrice = 30.75;

            //Console.WriteLine("---- Elma Kilo Fiyatı: " +  applePrice + " ₺");
            //Console.WriteLine("---- Portakal Kilo Fiyatı: " + orangePrice + " ₺");
            //Console.WriteLine("---- Çilek Kilo Fiyatı: " + strawberryPrice + " ₺");
            //Console.WriteLine("---- Patates Kilo Fiyatı: " + potatoPrice + " ₺");
            //Console.WriteLine("---- Domates Kilo Fiyatı: " + tomatoPrice + " ₺");

            //Console.WriteLine() ;
            //Console.WriteLine();

            //double appleGram, orangeGram, strawberyyGram,potatoGram, tomatoGram;

            //appleGram = 1.245;
            //orangeGram = 2.650;
            //strawberyyGram = 0.750;
            //potatoGram = 5.850;
            //tomatoGram = 8.025;

            //double appleTotalPrice = appleGram * applePrice;
            //double orangeTotalPrice = orangeGram * orangePrice;
            //double strawberryTotalPrice=strawberyyGram * strawberryPrice;
            //double potatoTotalPrice=potatoGram * potatoPrice;
            //double tomatoTotalPrice = tomatoGram * tomatoPrice;

            //Console.WriteLine("Alınan Ürün: Elma - " + "Birim Fiyat: " + applePrice + " ₺" + " - Gramaj: " + appleGram + " - Toplam Tutar: " + appleTotalPrice + " ₺");
            //Console.WriteLine("Alınan Ürün: Portakal - " + "Birim Fiyat: " + orangePrice + " ₺" + " - Gramaj: " + orangeGram + " - Toplam Tutar: " + orangeTotalPrice + " ₺");
            //Console.WriteLine("Alınan Ürün: Çilek - " + "Birim Fiyat: " + strawberryPrice + " ₺" + " - Gramaj: " + strawberyyGram + " - Toplam Tutar: " + strawberryTotalPrice + " ₺");
            //Console.WriteLine("Alınan Ürün: Patates - " + "Birim Fiyat: " + potatoPrice + " ₺" + " - Gramaj: " + potatoGram + " - Toplam Tutar: " + potatoTotalPrice + " ₺");
            //Console.WriteLine("Alınan Ürün: Domates - " + "Birim Fiyat: " + tomatoPrice + " ₺" + " - Gramaj: " + tomatoGram + " - Toplam Tutar: " + tomatoTotalPrice + " ₺");


            //double shoppingTotalPrice = appleTotalPrice + orangeTotalPrice + strawberryTotalPrice + potatoTotalPrice + tomatoTotalPrice;

            //Console.WriteLine() ;
            //Console.WriteLine() ;

            //Console.WriteLine("Ödenecek Toplam Tutar " + shoppingTotalPrice + " ₺");

            #endregion

            #region Char Variables

            //ABCDEFGH
            //DEF...
            //TOPLANTI SAAT 20:00'DE
            // "" ''
            //Console.WriteLine();

            //char symbol;
            //symbol = 'a';
            //Console.WriteLine(symbol);

            #endregion

            #region Klavyeden Veri Girişleri (String Değişkenler)

            //Console.WriteLine("**** CSharp Hava Yolları Yolcu Bilgsi ****");
            //Console.WriteLine();

            //string passengerName, passengerSurname, passengerGender, passengerAge, passengerDistrict, passengerCity, passengerIdentityNumber;

            //Console.Write("Yolcu Adı: ");
            //passengerName = Console.ReadLine();

            //Console.Write("Yolcu Soyadı: ");
            //passengerSurname = Console.ReadLine();

            //Console.Write("Şehir Bilgisi: ");
            //passengerCity = Console.ReadLine();

            //Console.Write("İlçe Bilgisi: ");
            //passengerDistrict = Console.ReadLine();

            //Console.Write("Yaş Bilgisi: ");
            //passengerAge = Console.ReadLine();

            //Console.Write("Cinsiyet Bilgisi: ");
            //passengerGender = Console.ReadLine();

            //Console.Write("Yolcu Kimlik Numarası: ");
            //passengerIdentityNumber = Console.ReadLine();

            //Console.WriteLine();

            //Console.WriteLine("------------------------------");
            //Console.WriteLine("Yolcu TC Kimlik No: "+ passengerIdentityNumber + " - Yolcu Bilgileri: " + passengerName + " " + passengerSurname + " " + passengerDistrict + " " +
            //    "/" + " " + passengerCity + " " + passengerAge + " " + passengerGender);
            //Console.WriteLine() ;



            #endregion

            #region Klavyeden Veri Girişleri (Tam Sayı Veri Girişleri ve Dönüşümler)

            //int shoesPrice, computerPrice, chairPrice, tvPrice;

            //shoesPrice = 1000;
            //computerPrice = 20000;
            //chairPrice = 5000;
            //tvPrice = 15000;

            //int shoesCount, computerCount, chairCount, tvCount;

            //Console.Write("Lütfen Aldığınız Ayakkabı Sayısını Giriniz: ");
            //shoesCount = int.Parse( Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Bilgiisayar Sayısını Giriniz: ");
            //computerCount = int.Parse( Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Sandalye Sayısını Giriniz: ");
            //chairCount = int.Parse( Console.ReadLine());

            //Console.Write("Lütfen aLdığınız TV Sayısını Giriniz: ");
            //tvCount = int.Parse( Console.ReadLine());

            //int totalPrice = (shoesPrice * shoesCount) + (computerPrice * computerCount) + (chairPrice * chairCount) + (tvPrice * tvCount);

            //Console.WriteLine();
            //Console.WriteLine("Toplam Ödemeniz Gereken Tutard: " + totalPrice);

            #endregion

            #region Klavyeden Veri Girişleri (Ondalıklı Sayı İşlemleri)

            //double exam1, exam2, exam3, average;

            //Console.Write("Lütfen 1.Notunuzu Girin: ");
            //exam1 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 2.Notunuzu Girin: ");
            //exam2 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 3.Notunuzu Girin: ");
            //exam3 = double.Parse(Console.ReadLine());

            //average = (exam1 + exam2 + exam3) / 3;
            //Console.WriteLine();
            //Console.WriteLine("Ortalamanız: " + average);

            #endregion

            #region Klavyeden Veri Girişleri (Karakter Girişleri)

            //char gender;

            //Console.Write("Lütfen Cinsiyetinizi Seçiniz (E/K): ");

            //gender=char.Parse(Console.ReadLine());

            //Console.WriteLine("Seçtiğiniz Cinsiyet:" + gender);

            #endregion

            Console.Read();
        }
    }
}
