ImageProcessor imageProcessor = new ImageProcessor();
imageProcessor.Resize(-20);
imageProcessor.Resize(80);
imageProcessor.Resize(150);
imageProcessor.Resize(100);
imageProcessor.Resize(10, 5);
imageProcessor.Resize("A5");
class ImageProcessor
{
    public void Resize(int persentase)
    {
        if (persentase <= 0)
        {
            Console.WriteLine("Error! Persentase tidak boleh nol(0) atau negatif!");
        }
        if (persentase < 100)
        {
            Console.WriteLine($"Mengecilkan gambar menjadi {persentase}%");
        }
        else if (persentase > 1000)
        {
            Console.WriteLine($"Memperbesar gambar menjadi {persentase}%");
        }
        else
        {
            Console.WriteLine("Ukuran tetap (100%), Tidak ada perubahan");
        }
    }
    public void Resize(int panjang, int lebar)
    {
        Console.WriteLine($"Mengubah ukuran gambar menjadi 400px X 600px");
    }
    public void Resize(string ukuran_kertas)
    {
        Console.WriteLine($"Menyesuaikan ke format kertas {ukuran_kertas}");
    }
}
