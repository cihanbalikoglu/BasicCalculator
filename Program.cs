namespace BasicCalculator
{
    internal class Program
    {
        static int Tra_int(string dönüş)
        {
            int d;

            int.TryParse(dönüş, out d);

            return d;
        }
        static int Topla(int a, int b)
        {
            int sonuc;
            sonuc = a + b;
            return sonuc;
        }
        static int Cikar(int a, int b)
        {
            int sonuc;
            sonuc = a - b;
            return sonuc;
        }
        static int Carp(int a, int b)
        {
            int sonuc;
            sonuc = a * b;
            return sonuc;
        }
        static int Böl(int a, int b)
        {
            int sonuc;
            sonuc = a / b;
            return sonuc;
        }

        static void Main(string[] args)
        {
            int seçim;
            int sayi;
            int sayi1;
            int sonuc;
            bool kapat = true;
            
            Console.WriteLine("hoşgeldiniz");
            while (kapat){
            Console.WriteLine("toplama için 1\nçıkarma için 2\nçarpma için 3\nbölme için 4\nçıkış için 5 giriniz");
            seçim = Tra_int(Console.ReadLine());
            
            
                if (seçim == 1)
                {
                    Console.WriteLine("toplanacak sayıları giriniz");
                    sayi = Tra_int(Console.ReadLine());
                    sayi1 = Tra_int(Console.ReadLine());
                    sonuc = Topla(sayi, sayi1);
                    Console.WriteLine("toplam sonucu " + sonuc);
                }
                else if (seçim == 2)
                {
                    Console.WriteLine("çıkarılacak sayıları giriniz");
                    sayi = Tra_int(Console.ReadLine());
                    sayi1 = Tra_int(Console.ReadLine());
                    sonuc = Cikar(sayi, sayi1);
                    Console.WriteLine("toplam sonucu " + sonuc);
                }
                else if (seçim == 3)
                {
                    Console.WriteLine("çarpılıcak sayıları giriniz");
                    sayi = Tra_int(Console.ReadLine());
                    sayi1 = Tra_int(Console.ReadLine());
                    sonuc = Carp(sayi, sayi1);
                    Console.WriteLine("toplam sonucu " + sonuc);
                }
                else if (seçim == 4)
                {
                    Console.WriteLine("bölünecek sayıları giriniz");
                    sayi = Tra_int(Console.ReadLine());
                    sayi1 = Tra_int(Console.ReadLine());
                    sonuc = Böl(sayi, sayi1);
                    Console.WriteLine("toplam sonucu " + sonuc);
                }
                else if (seçim == 5)
                {

                    Console.WriteLine("program sonlandırılıyor...");
                    kapat = false;

                }
                else
                {
                    Console.WriteLine("lütfen 1, 2, 3, 4 veya 5 girişi yapın");

                }
            }

            

        }
    }
}
