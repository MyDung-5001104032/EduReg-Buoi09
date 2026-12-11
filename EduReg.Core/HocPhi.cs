
namespace EduReg;

public class HocPhi
{
    public const decimal DON_GIA = 500000m;

    public static decimal TinhHocPhi(
        int soTinChi,
        bool thucHanh,
        char dien)
    {
        if (soTinChi <= 0)
        {
            throw new ArgumentException("So tin chi phai duong");
        }

        decimal hocPhi = soTinChi * DON_GIA;

        if (thucHanh)
        {
            hocPhi *= 1.2m;
        }

        if (dien == 'A')
        {
            hocPhi = 0m;
        }
        else if (dien == 'B')
        {
            hocPhi *= 0.5m;
        }
        else if (dien == 'C')
        {
            hocPhi *= 0.7m;
        }

        return hocPhi;
    }
}
