using EduReg.Core;
using NUnit.Framework;

namespace EduReg.Tests;

[Category("AI")]
public class HocPhiAITests
{
    // 500.000 × tín chỉ × hệ số thực hành × tỷ lệ phải nộp.
    [TestCase(1, false, 'N', 500000)]
    [TestCase(1, true, 'N', 600000)]
    [TestCase(2, false, 'A', 0)]
    [TestCase(2, true, 'B', 600000)]
    [TestCase(2, false, 'C', 700000)]
    [TestCase(2, true, 'C', 840000)]
    public void TinhTheoR06(int tc, bool th, char dien, int mongDoi)
    {
        decimal thucTe = HocPhi.Tinh(tc, th, dien);
        Assert.That(thucTe, Is.EqualTo((decimal)mongDoi));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void TuChoiTinChiKhongDuong(int tc)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => HocPhi.Tinh(tc, false, 'N'));
    }
}
