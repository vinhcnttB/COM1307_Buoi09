using System.Globalization;
using EduReg.Core;
using NUnit.Framework;

namespace EduReg.Tests;

public class HocPhiTests
{
    [TestCase(3, false, 'N', 1500000, TestName = "HP01_LyThuyet")]
    [TestCase(3, true,  'N', 1800000, TestName = "HP02_ThucHanh")]
    [TestCase(3, false, 'A', 0, TestName = "HP03_DienA")]
    [TestCase(3, false, 'B', 750000, TestName = "HP04_DienB")]
    [TestCase(3, true,  'C', 1260000, TestName = "HP05_ThucHanh_DienC_Giam30")]
    [TestCase(1, false, 'N', 500000, TestName = "HP06_BienDuoi")]
    [TestCase(4, true,  'A', 0, TestName = "HP07_ThucHanh_DienA")]
    [TestCase(3, false, 'b', 1500000, TestName = "HP10_MaVietThuong", Category = "CanXacNhan")]
    public void TinhHocPhi(int tinChi, bool thucHanh, char dien, int mongDoi)
    {
        Assert.That(HocPhi.Tinh(tinChi, thucHanh, dien), Is.EqualTo((decimal)mongDoi));
    }

    [TestCase(0, TestName = "HP08_KhongTinChi")]
    [TestCase(-2, TestName = "HP09_TinChiAm")]
    public void TuChoiTinChiKhongDuong(int tinChi)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => HocPhi.Tinh(tinChi, false, 'N'));
    }

    public static IEnumerable<TestCaseData> DocCsv()
    {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "hoc-phi.csv");
        foreach (string row in File.ReadLines(path).Skip(1))
        {
            string[] cot = row.Split(',');
            yield return new TestCaseData(int.Parse(cot[1], CultureInfo.InvariantCulture),
                bool.Parse(cot[2]), char.Parse(cot[3]), decimal.Parse(cot[4], CultureInfo.InvariantCulture))
                .SetName(cot[0]);
        }
    }

    [TestCaseSource(nameof(DocCsv))]
    public void TinhHocPhiTuCsv(int tinChi, bool thucHanh, char dien, decimal mongDoi)
    {
        Assert.That(HocPhi.Tinh(tinChi, thucHanh, dien), Is.EqualTo(mongDoi));
    }
}
