// NAMA : ADINE VIVIA
// NIM  : 242410101083
// KELAS: REMEDI PBO/B

using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.SymbolStore;
using System.Linq.Expressions;

public interface IBarang
{
    void TambahStok(int jumlah);
    void KurangStok(int jumlah);
    string Kode { get; }
    string Nama { get; }
    int Stok { get; }
}

public abstract class Barang : IBarang
{
    private string kode;
    private string nama;
    private int stok;

    public string Kode { get { return kode; } }
    public string Nama { get { return nama; } set { nama = value; } }
    public int Stok { get { return stok; } protected set { stok = value; } }

    public Barang(string kode, string nama, int stok)
    {
        this.kode = kode;
        this.nama = nama;
        this.stok = stok;
    }

    public abstract void TambahStok(int jumlah);
    public abstract void KurangStok(int jumlah);
}

public class BarangUmum : Barang
{
    public BarangUmum(string kode, string nama, int stok) : base(kode, nama, stok) { }
    public override void TambahStok(int jumlah)
    {
        Stok += jumlah;
    }

    public override void KurangStok(int jumlah)
    {
        if (jumlah > 0 && jumlah <= Stok)
        {
            Stok -= jumlah;
        }
        else
        {
            throw new Exception("Jumlah keluar tidak valid atau stok tidak cukup");
        }
    }
}

public class BarangMudahPecah : Barang
{
    public BarangMudahPecah(string kode, string nama, int stok) : base(kode, nama, stok) { }
    public override void TambahStok(int jumlah)
    {
        Stok += jumlah;
    }

    public override void KurangStok(int jumlah)
    {
        if (jumlah > 10)
        {
            throw new Exception("Barang Mudah Pecah maskimal keluar 10 unit per transaksi");
        }

        if (jumlah > 0 && jumlah <= Stok)
        {
            Stok -= jumlah;
        }

        else
        {
            throw new Exception("Jumlah keluar tidak valid atau stok tidak cukup");
        }
    }
}

public class Werehouse
{
    private List<Barang> daftarBarang = new List<Barang>();
    private List<string> riwayatTransaksi = new List<string>();

    public void TambahBarang(IBarang barang)
    {
        daftarBarang.Add((Barang)barang);
        Console.WriteLine("Barang berhasil ditambahkan: ");
    }

    public void UbahNamaBarang(string kode, string namaBaru)
    {
        foreach (var b in daftarBarang)
        {
            if (b.Kode == kode)
            {
                b.Nama = namaBaru;
                Console.WriteLine("Nama barang berhasil diubah");
                return;
            }
        }
        Console.WriteLine("Barang tidak ditemukan");
    }

    public void LihatSemuaBarang()
    {
        Console.WriteLine("\n === DAFTAR BARANG ===");
        foreach (var b in daftarBarang)
        {
            Console.WriteLine($"Kode: {b.Kode} | Nama: {b.Nama} | Stok: {b.Stok}");
        }
        Console.WriteLine("====================");
    }

    public void BarangMasuk(string kode, int jumlah)
    {
        foreach (var b in daftarBarang)
        {
            if (b.Kode == kode)
            {
                b.TambahStok(jumlah);
                string log = $"[IN] {b.Nama} ({b.Kode}) : +{jumlah} unit ({DateTime.Now})";
                riwayatTransaksi.Add(log);
                Console.WriteLine("Barang masuk berhasil dicatat");
                return;
            }

        }
        Console.WriteLine("Barang tidak ditemukan");
    }

    public void BarangKeluar(string kode, int jumlah)
    {
        foreach (var b in daftarBarang)
        {
            if (b.Kode == kode)
            {
                b.KurangStok(jumlah);
                string log = $"[OUT] {b.Nama} ({b.Kode}) : -{jumlah} unit ({DateTime.Now})";
                riwayatTransaksi.Add(log);
                Console.WriteLine("Barang keluar berhasil dicatat");
                return;
            }
        }
        Console.WriteLine("Barang tidak ditemukan");
    }

    public void LihatRiwayat()
    {
        Console.WriteLine("\n=== RIWAYAT TRANSAKSI ===");
        foreach (var t in riwayatTransaksi)
        {
            Console.WriteLine(t);
        }
        Console.WriteLine("=========================");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Werehouse gudang = new Werehouse();
        bool jalan = true;

        while (jalan)
        {
            Console.WriteLine("\n==== MENU WEREHOUSE ====");
            Console.WriteLine("1. Tambah Barang");
            Console.WriteLine("2. Ubah Nama Barang");
            Console.WriteLine("3. Lihat Daftar Barang");
            Console.WriteLine("4. Barang Masuk [IN]");
            Console.WriteLine("5. Barang Keluar [OUT]");
            Console.WriteLine("6. Lihat Riwayat Transaksi");
            Console.WriteLine("0. Keluar");
            string pilihan = Console.ReadLine();

            try
            {
                switch (pilihan)
                {
                    case "1":
                        Console.Write("Kode Barang: ");
                        string kode = Console.ReadLine();
                        Console.Write("Nama Barang: ");
                        string nama = Console.ReadLine();
                        Console.Write("Stok Awal: ");
                        int stok = int.Parse(Console.ReadLine());
                        Console.Write("Jenis (1 = Umum, 2 = Mudah Pecah): ");
                        string jenis = Console.ReadLine();

                        IBarang barang;
                        if (jenis == "1")
                            barang = new BarangUmum(kode, nama, stok);
                        else
                            barang = new BarangMudahPecah(kode, nama, stok);

                        gudang.TambahBarang(barang);
                        break;


                    case "2":
                        Console.Write("Masukkan kode barang: ");
                        string kodeUbah = Console.ReadLine();
                        Console.WriteLine("Nama baru: ");
                        string namaBaru = Console.ReadLine();
                        gudang.UbahNamaBarang(kodeUbah, namaBaru);
                        break;

                    case "3":
                        gudang.LihatSemuaBarang();
                        break;

                    case "4":
                        Console.Write("Kode barang: ");
                        string kodeMasuk = Console.ReadLine();
                        Console.Write("Jumlah masuk: ");
                        int jmlMasuk = int.Parse(Console.ReadLine());
                        gudang.BarangMasuk(kodeMasuk, jmlMasuk);
                        break;

                    case "5":
                        Console.Write("Kode barang: ");
                        string kodeKeluar = Console.ReadLine();
                        Console.Write("Jumlah keluar: ");
                        int jmlKeluar = int.Parse(Console.ReadLine());
                        gudang.BarangKeluar(kodeKeluar, jmlKeluar);
                        break;

                    case "6":
                        gudang.LihatRiwayat();
                        break;

                    case "0":
                        jalan = false;
                        Console.WriteLine("Program selesai");
                        break;

                    default:
                        Console.WriteLine("Pilihan tidak valid");
                        break;
                }

            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }
    }
}