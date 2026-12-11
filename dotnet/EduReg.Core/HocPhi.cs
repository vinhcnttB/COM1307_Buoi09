namespace EduReg.Core;

public static class HocPhi
{
    public static decimal Tinh(int soTinChi, bool thucHanh, char dien)
    {
        if (soTinChi <= 0) throw new ArgumentOutOfRangeException(nameof(soTinChi));
        decimal hocPhi = soTinChi * 500_000m;
        if (thucHanh) hocPhi *= 1.2m;
        return dien switch
        {
            'A' => 0m,
            'B' => hocPhi * 0.5m,
            'C' => hocPhi * 0.7m,
            _ => hocPhi
        };
    }
}
