using EduReg;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using NUnit.Framework;

namespace EduReg.Tests;

[TestFixture]
public class HocPhiTests
{
    // HP01: Hoc phi co ban
    [Test]
    public void HP01_HocPhiCoBan()
    {
        decimal actual = HocPhi.TinhHocPhi(3, false, 'X');
        Assert.That(actual, Is.EqualTo(1500000m));
    }

    // HP02: Co thuc hanh, khong thuoc dien uu tien
    [Test]
    public void HP02_CoThucHanh()
    {
        decimal actual = HocPhi.TinhHocPhi(3, true, 'X');
        Assert.That(actual, Is.EqualTo(1800000m));
    }

    // HP03: Dien A duoc mien hoc phi
    [Test]
    public void HP03_DienA_MienHocPhi()
    {
        decimal actual = HocPhi.TinhHocPhi(3, false, 'A');
        Assert.That(actual, Is.EqualTo(0m));
    }

    // HP04: Dien B dong 50%
    [Test]
    public void HP04_DienB_Giam50PhanTram()
    {
        decimal actual = HocPhi.TinhHocPhi(3, false, 'B');
        Assert.That(actual, Is.EqualTo(750000m));
    }

    // HP05: Dien C dong 70% - phat hien loi 0.7m thanh 0.3m
    [Test]
    public void HP05_DienC_Dong70PhanTram()
    {
        decimal actual = HocPhi.TinhHocPhi(3, false, 'C');
        Assert.That(actual, Is.EqualTo(1050000m));
    }

    // HP06: Dien A co thuc hanh
    [Test]
    public void HP06_DienA_CoThucHanh()
    {
        decimal actual = HocPhi.TinhHocPhi(3, true, 'A');
        Assert.That(actual, Is.EqualTo(0m));
    }

    // HP07: Dien B co thuc hanh
    [Test]
    public void HP07_DienB_CoThucHanh()
    {
        decimal actual = HocPhi.TinhHocPhi(3, true, 'B');
        Assert.That(actual, Is.EqualTo(900000m));
    }

    // HP08: Dien C co thuc hanh
    [Test]
    public void HP08_DienC_CoThucHanh()
    {
        decimal actual = HocPhi.TinhHocPhi(3, true, 'C');
        Assert.That(actual, Is.EqualTo(1260000m));
    }

    // HP09: So tin chi bang 0
    [Test]
    public void HP09_SoTinChiBangKhong()
    {
        Assert.Throws<ArgumentException>(
            () => HocPhi.TinhHocPhi(0, false, 'X'));
    }

    // HP10: So tin chi am
    [Test]
    public void HP10_SoTinChiAm()
    {
        Assert.Throws<ArgumentException>(
            () => HocPhi.TinhHocPhi(-1, false, 'X'));
    }

    // Doc 20 bo du lieu tu file hoc-phi.csv
    public static IEnumerable<TestCaseData> DuLieuCsv()
    {
        string path = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "hoc-phi.csv");

        foreach (string line in File.ReadLines(path))
        {
            if (string.IsNullOrWhiteSpace(line) ||
                line.StartsWith("soTinChi"))
            {
                continue;
            }

            string[] parts = line.Split(',');

            int soTinChi = int.Parse(parts[0]);
            bool thucHanh = bool.Parse(parts[1]);
            char dien = char.Parse(parts[2]);
            decimal mongDoi = decimal.Parse(
                parts[3],
                CultureInfo.InvariantCulture);

            yield return new TestCaseData(
                soTinChi, thucHanh, dien, mongDoi);
        }
    }

    [TestCaseSource(nameof(DuLieuCsv))]
    public void KiemThuDuLieuTuCsv(
        int soTinChi,
        bool thucHanh,
        char dien,
        decimal mongDoi)
    {
        decimal thucTe = HocPhi.TinhHocPhi(
            soTinChi, thucHanh, dien);

        Assert.That(thucTe, Is.EqualTo(mongDoi));
    }
}
