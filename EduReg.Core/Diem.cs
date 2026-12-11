
using System;

namespace EduReg.Core
{
    public static class Diem
    {
        public static double TinhDiemTB(
            double[] diem, int[] tinChi)
        {
            if (diem == null || tinChi == null)
                throw new ArgumentNullException();

            if (diem.Length != tinChi.Length)
                throw new ArgumentException(
                    "Hai mảng phải cùng độ dài");

            if (diem.Length == 0)
                return 0;

            double tong = 0;
            int tc = 0;

            for (int i = 0; i < diem.Length; i++)
            {
                tong += diem[i] * tinChi[i];
                tc += tinChi[i];
            }

            return tc == 0 ? 0 :
                Math.Round(
                    tong / tc,
                    2,
                    MidpointRounding.AwayFromZero
                );
        }
    }
}
