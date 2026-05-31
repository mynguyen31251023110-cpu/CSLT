

namespace CSLT.EX8
{
    internal class bai5
    {
        static int DemSoTu(string str)
        {
            return str.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        }

        static void Main()
        {
            string str = "xin chao moi nguoi";
            int ketQua = DemSoTu(str);

            Console.WriteLine(ketQua);
        }

    }
}
