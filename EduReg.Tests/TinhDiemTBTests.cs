
using System;
using NUnit.Framework;
using EduReg.Core;

namespace EduReg.Tests
{
    [TestFixture]
    public class TinhDiemTBTests
    {
        // TC01: Mảng rỗng
        [Test]
        public void MangRong_Tra0()
        {
            Assert.That(
                Diem.TinhDiemTB(
                    new double[0], new int[0]),
                Is.EqualTo(0));
        }

        // TC02: Một phần tử
        [Test]
        public void MotPhanTu()
        {
            Assert.That(
                Diem.TinhDiemTB(
                    new[] { 8.0 }, new[] { 3 }),
                Is.EqualTo(8.0).Within(1e-9));
        }

        // TC03: Hai phần tử
        [Test]
        public void HaiPhanTu()
        {
            // (8*3 + 6*2) / 5 = 7.2
            Assert.That(
                Diem.TinhDiemTB(
                    new[] { 8.0, 6.0 },
                    new[] { 3, 2 }),
                Is.EqualTo(7.6).Within(1e-9));
        }

        // TC04: Nhiều phần tử
        [Test]
        public void NhieuPhanTu_LamTron2ChuSo()
        {
            // 92 / 12 = 7.6667 -> 7.67
            Assert.That(
                Diem.TinhDiemTB(
                    new[] { 8.0, 7.0, 9.0, 6.0 },
                    new[] { 3, 2, 4, 3 }),
                Is.EqualTo(7.67).Within(1e-9));
        }

        // TC05: Hai mảng khác độ dài
        [Test]
        public void KhacDoDai_NemArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                Diem.TinhDiemTB(
                    new[] { 8.0, 7.0 },
                    new[] { 3 }));
        }
    }
}
