using EduReg.Core;
using NUnit.Framework;

namespace EduReg.Tests;

public class DiemTrungBinhTests
{
    [TestCase(new double[] {}, new int[] {}, 0, TestName = "KhongPhanTu")]
    [TestCase(new double[] { 7.256 }, new int[] { 3 }, 7.26, TestName = "MotPhanTu")]
    [TestCase(new double[] { 8, 6 }, new int[] { 3, 1 }, 7.5, TestName = "HaiPhanTu")]
    [TestCase(new double[] { 8, 7, 9, 6 }, new int[] { 3, 2, 4, 1 }, 8, TestName = "NhieuPhanTu")]
    [TestCase(new double[] { 7, 8 }, new int[] { 1, 2 }, 7.67, TestName = "LamTronHaiChuSo")]
    public void TinhDiem(double[] diem, int[] tinChi, double mongDoi)
    {
        double thucTe = DiemTrungBinh.TinhDiemTB(diem, tinChi);
        Assert.That(thucTe, Is.EqualTo(mongDoi).Within(1e-9));
    }

    [Test]
    public void KhacDoDai_NemArgumentException()
    {
        double[] diem = { 8, 7 };
        int[] tinChi = { 3 };
        Assert.Throws<ArgumentException>(() => DiemTrungBinh.TinhDiemTB(diem, tinChi));
    }
}
