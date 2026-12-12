using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_MainSubjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Yazdırma Komutları
            //Write -> İçindeki işlem bitince imleci sağa atar. WriteLine -> İçindeki işlem bitince imleci alt satıra alır

            //Console.WriteLine("Merhaba Dünya");
            //Console.Write("Selam");

            //Console.WriteLine("***** Yemek Kategorileri *****");
            //Console.WriteLine();
            //Console.WriteLine("1-Çorbalar");
            //Console.WriteLine("2-Ana Yemekler");
            //Console.WriteLine("3-Soğuk Başlangıçlar");
            //Console.WriteLine("4-Salatalar");
            //Console.WriteLine("5-Tatlılar");
            //Console.WriteLine("6-İçecekler");
            //Console.WriteLine();
            //Console.WriteLine("***** Yemek Kategorileri *****");
            #endregion


            #region StringDeğişkenler

            //string name;
            //name = "Murat";
            //Console.Write(name);

            //string customerName;
            //string customerSurname;
            //string customerPhone;
            //string customerEmail, customerDistrict, customerCity;

            //customerName = "Eşenur";
            //customerSurname = "Özbaş";
            //customerPhone = "+90 500 400 30 20";
            //customerEmail = "deneme@gmail.com";
            //customerDistrict = "Çubuk";
            //customerCity = "Ankara";

            //Console.WriteLine("**** Rezervasyon ****");
            //Console.WriteLine();
            //Console.WriteLine("-----------------------------------------------------");
            //Console.WriteLine("Müşteri: " + customerName + " " + customerSurname);
            //Console.WriteLine("İletişim: " + customerPhone);
            //Console.WriteLine("Email Adresi: " + customerEmail);
            //Console.WriteLine("Adres: " + customerDistrict + "/" + customerCity);
            //Console.WriteLine("-----------------------------------------------------");

            //customerName = "Efehan";
            //customerSurname = "Mert";
            //customerPhone = "+90 400 300 80 70";
            //customerEmail = "test@gmail.com";
            //customerDistrict = "Keçiören";
            //customerCity = "İstanbul";

            //Console.WriteLine();

            //Console.WriteLine("-----------------------------------------------------");
            //Console.WriteLine("Müşteri: " + customerName + " " + customerSurname);
            //Console.WriteLine("İletişim: " + customerPhone);
            //Console.WriteLine("Email Adresi: " + customerEmail);
            //Console.WriteLine("Adres: " + customerDistrict + "/" + customerCity);
            //Console.WriteLine("-----------------------------------------------------");




            #endregion

            #region IntVariable

            //int
            //int number = 35;
            //Console.WriteLine(number);

            int hamburgerPrice = 300;
            int cokePrice = 50;
            int waterPrice = 20;
            int friesPrice = 200;
            int pizzaPrices = 350;
            int lemonadePrices = 120;

            Console.WriteLine("**** Restoran Menü Fiyatı ****");
            Console.WriteLine();
            Console.WriteLine("---- Hamburger: " + hamburgerPrice + " TL");
            Console.WriteLine("---- Kola: " + cokePrice + " TL");
            Console.WriteLine("---- Su: " + waterPrice + " TL");
            Console.WriteLine("---- Kızartma Çeşitleri: " + friesPrice + " TL");
            Console.WriteLine("---- Pizza: " + pizzaPrices + " TL");
            Console.WriteLine("---- Limonata: " + lemonadePrices + " TL");
            Console.WriteLine();
            Console.WriteLine("**** Restoran Menü Fiyatı ****");

            Console.WriteLine();
            int hamburgerCount;
            int cokeCount;
            int waterCount;
            int friesCount;
            int pizzaCount;
            int lemonadeCount;

            int totalHamburgerPrices;
            int totalCokePrices;
            int totalWaterPrices;
            int totalFriesPrices;
            int totalPizzaPrices;
            int totalLemonadePrices;


            hamburgerCount = 3;
            cokeCount=3; 
            waterCount=3; 
            friesCount=1;
            pizzaCount = 0;
            lemonadeCount=0;

            totalHamburgerPrices = hamburgerCount * hamburgerPrice;
            totalCokePrices = cokeCount * cokePrice;
            totalWaterPrices = waterCount * waterPrice;
            totalFriesPrices = friesCount * friesPrice;
            totalPizzaPrices = pizzaCount * pizzaPrices;
            totalLemonadePrices = lemonadeCount * lemonadePrices;

            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Hamburger Tutarı: " + totalHamburgerPrices + " TL");
            Console.WriteLine("Kola Tutarı: " + totalCokePrices + " TL");
            Console.WriteLine("Su Tutarı: " + totalWaterPrices + " TL");
            Console.WriteLine("Kızartma Tutarı: " + totalFriesPrices + " TL");
            Console.WriteLine("Pizza Tutarı: " + totalPizzaPrices + " TL");
            Console.WriteLine("Limonata Tutarı: " + totalLemonadePrices + " TL");

            Console.WriteLine();

            int totalPrices =totalHamburgerPrices+totalCokePrices+totalWaterPrices+totalFriesPrices+totalPizzaPrices+totalLemonadePrices;

            Console.WriteLine("Toplam Ödenecek Tutar: " + totalPrices + " TL");




            #endregion


            Console.Read();
        }
    }
}
