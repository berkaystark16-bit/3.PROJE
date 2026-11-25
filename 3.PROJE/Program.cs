using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.PROJE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region If Else

            //Console.Write("Lütfen şifreyi giriniz: ");
            //string password;
            //password=Console.ReadLine();
            //if (password == "abcd")
            //{
            //    Console.WriteLine("Şifre Doğru");
            //}
            //else
            //{
            //    Console.WriteLine("Şifre Yanlış");
            //}


            //Console.Read();

            //string capital, country;

            //Console.WriteLine("Başkenti giriniz: ");
            //capital = Console.ReadLine();

            //Console.WriteLine("Ülkeyi giriniz: ");
            //country = Console.ReadLine();   

            //if(capital=="Ankara" && country=="Türkiye")
            //{
            //    Console.WriteLine("Doğru");
            //}
            //else
            //{
            //    Console.WriteLine("Yanlış");
            //}

            //int number;

            //Console.WriteLine("Lütfen sayi giriniz: ");
            //number=int.Parse(Console.ReadLine());

            //if (number==5)


            //{
            //    Console.WriteLine("Sayı doğru ");
            //}

            //else
            //{
            //    Console.WriteLine("Sayı yanlış");
            //}


            //int exam1, exam2, exam3 , average;
            //string result = "";


            //Console.WriteLine("Lütfen 1. sınav notunu giriniz: ");
            //exam1 = int.Parse(Console.ReadLine());

            //Console.WriteLine("Lütfen 2. sınav notunu giriniz: ");
            //exam2 = int.Parse(Console.ReadLine());

            //Console.WriteLine("Lütfen 3. sınav notunu giriniz: ");
            //exam3 = int.Parse(Console.ReadLine());

            //average = (exam1 + exam2 + exam3) / 3;
            //Console.WriteLine("Ortalamanız: " + average);

            //if(average>0 && average < 50)
            //{
            //    result = "Kaldınız";
            //}
            // if (average >= 50 && average < 70)
            //{
            //    result = "Orta";
            //}
            // if (average >= 70 && average < 90)
            //{
            //    result = "İyi";
            //}
            // if (average >= 90 && average <= 100)
            //{
            //    result = "Çok iyi";
            //}
            //Console.WriteLine(result);

            //string city;

            //Console.WriteLine("Lütfen bir şehir giriniz: ");
            //city = Console.ReadLine();

            //if (city == "İstanbul" || city == "Ankara" || city == "İzmir")
            //{
            //    Console.WriteLine("Girdiğiniz şehir mevcuttur.");
            //}
            //else
            //{
            //    Console.WriteLine("Girdiğiniz şehir mevcut değildir.");
            //}


            //Console.WriteLine("Lütfen kullanınıcı adınızı giriniz: ");
            //string username = Console.ReadLine();

            //if (username != "admin")
            //{
            //    Console.WriteLine("Kullanıcı adı yanlış");
            //}
            //else

            //    Console.WriteLine("Hoş geldiniz admin");


            #endregion

            #region Modd İşlemleri

            //int number;
            //number = 26;
            //int result = number % 5;
            //Console.WriteLine(result);


            //Console.WriteLine("Lütfen 1. sayıyı giriniz: ");
            //int number1 = int.Parse(Console.ReadLine());

            //Console.WriteLine("Lütfen 2. sayıyı giriniz: ");
            //int number2 = int.Parse(Console.ReadLine());

            //int result = number1 % number2;
            //Console.WriteLine("1. Sayının 2. Sayıya bölümünden kalan: " + result);

            #endregion

            #region Char Değişkenler ile Karar
            //Console.WriteLine("Lütfen sayı giriniz: ");
            //int number=int.Parse(Console.ReadLine());

            //if (number % 2 == 0)
            //{
            //    Console.WriteLine("Girdiğiniz sayı çifttir.");
            //}
            //else
            //{
            //    Console.WriteLine("Girdiğiniz sayı tektir.");
            //}

            //char team;
            //Console.Write("Lütfen takım sembolünüzü giriniz: ");
            //team = char.Parse(Console.ReadLine());

            //if (team == 'F' || team == 'f')
            //{
            //    Console.WriteLine("Fenerbahçe");
            //}
            //if (team == 'G' || team == 'g')
            //{
            //    Console.WriteLine("Galatasaray");
            //}
            //if (team == 'B' || team == 'b')
            //{
            //    Console.WriteLine("Beşiktaş");
            //}
            //else
            //{
            //    Console.WriteLine("Lütfen geçerli bir takım sembolü giriniz.");
            //}

            #endregion

            #region Örnek Proje Uygulaması

            //Console.WriteLine("****** C# E ğitim KampI Restoran******");
            //Console.WriteLine();
            //Console.WriteLine("-------------------");
            //Console.WriteLine("1-Ana Yemekler");
            //Console.WriteLine("2-Çorbalar");
            //Console.WriteLine("3-Pizzalar");
            //Console.WriteLine("4-İçecekler");
            //Console.WriteLine("5-Tatlılar");
            //Console.WriteLine("-------------------");
            //Console.WriteLine();

            //string menuItem;

            //Console.WriteLine("Detayını görmek istediğiniz menü seçimi: ");
            //menuItem = Console.ReadLine();

            //if (menuItem == "1")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("----------Ana Yemekler----------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Köri Soslu Tavuk");
            //    Console.WriteLine("2-Kızartma Tabağı");
            //    Console.WriteLine("3-Fasulye Pilavı");
            //    Console.WriteLine("4-Fırında Somon");
            //    Console.WriteLine("5-Patlıcan Musakka");
            //    Console.WriteLine("-------------------");
            //    Console.WriteLine();
            //}

            //if (menuItem == "2")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("----------Çorbalar----------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Mercimek Çorbası");
            //    Console.WriteLine("2-Ezogelin Çobrası");

            //    Console.WriteLine("--------------------");
            //    Console.WriteLine();
            //}

            //if (menuItem == "3")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("----------Pizzalar----------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Akdeniz Pizza");
            //    Console.WriteLine("2-Margaritha");
            //    Console.WriteLine("3-Tavuklu Pizza");

            //    Console.WriteLine("----------Pizzalar----------");
            //    Console.WriteLine();
            //}


            //if (menuItem == "4")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("----------İçecekler----------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Kola");
            //    Console.WriteLine("2-Ayran");
            //    Console.WriteLine("3-Su");
            //    Console.WriteLine("----------İçecekler----------");
            //    Console.WriteLine();
            //}

            //if (menuItem == "5")
            //{
            //    Console.WriteLine();
            //    Console.WriteLine("----------Tatlılar----------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Trileçe");
            //    Console.WriteLine("2-Kazandibi");
            //    Console.WriteLine("3-Sütlaç");
            //    Console.WriteLine("----------Tatlılar----------");
            //    Console.WriteLine();
            //}


            #endregion

            #region Switch Case

            //Console.Write("Lütfen Ay Girişi Yapınız");
            //int monthNumber = int.Parse(Console.ReadLine());

            //switch (monthNumber)
            //{
            //    case 1: Console.WriteLine("Ocak"); break;
            //    case 2: Console.WriteLine("Şubat"); break;
            //    case 3: Console.WriteLine("Mart"); break;
            //    case 4: Console.WriteLine("Nisan"); break;
            //    case 5: Console.WriteLine("Mayıs"); break;
            //    case 6: Console.WriteLine("Haziran"); break;
            //    case 7: Console.WriteLine("Temmuz"); break;
            //    case 8: Console.WriteLine("Ağustos"); break;
            //    case 9: Console.WriteLine("Eylül"); break;
            //    case 10: Console.WriteLine("Ekim"); break;
            //    case 11: Console.WriteLine("Kasım"); break;
            //    case 12: Console.WriteLine("Aralık"); break;
            //    default: Console.WriteLine("Hatalı Veri Girişi"); break;


            //}



            #endregion

            #region Switch Case Hesap Makinesi

            //int number1, number2,result;
            //char symbol;

            //Console.WriteLine("1.Sayıyı Giriniz: ");
            //number1=int.Parse(Console.ReadLine());

            //Console.WriteLine("2.Sayıyı Giriniz: ");
            //number2 = int.Parse(Console.ReadLine());

            //Console.WriteLine("Lütfen yapmak istediğiniz işlemi giriniz: ");
            //symbol = char.Parse(Console.ReadLine());

            //switch (symbol)
            //{
            //    case '+':
            //        result = number1 + number2;
            //        Console.WriteLine("Toplam: " + result);
            //        break;

            //    case '-':
            //        result=number1-number2;
            //        Console.WriteLine("Fark: " + result);
            //        break;

            //    case '*':
            //        result = number1 * number2;
            //        Console.WriteLine("Çarpım: " + result);
            //        break;

            //    case '/':
            //        result = number1 / number2;
            //        Console.WriteLine("Bölüm: " + result);
            //        break;
            //}

            #endregion
        }
    }
}
