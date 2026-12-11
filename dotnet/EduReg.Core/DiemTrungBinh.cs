namespace EduReg.Core;

public static class DiemTrungBinh
{
    public static double TinhDiemTB(double[] diem, int[] tinChi)
    {
        ArgumentNullException.ThrowIfNull(diem);
        ArgumentNullException.ThrowIfNull(tinChi);
        if (diem.Length != tinChi.Length)
            throw new ArgumentException("Hai mảng phải có cùng độ dài.");

        double tongDiem = 0;
        long tongTinChi = 0;
        for (int i = 0; i < diem.Length; i++)
        {
            if (tinChi[i] <= 0)
                throw new ArgumentOutOfRangeException(nameof(tinChi), "Tín chỉ phải dương.");
            tongDiem += diem[i] * tinChi[i];
            tongTinChi += tinChi[i];
        }
        return tongTinChi == 0 ? 0 : Math.Round(tongDiem / tongTinChi, 2, MidpointRounding.AwayFromZero);
    }
}
