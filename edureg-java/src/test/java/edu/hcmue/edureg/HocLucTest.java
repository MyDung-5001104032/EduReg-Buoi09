package edu.hcmue.edureg;


import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.CsvSource;


import static org.junit.jupiter.api.Assertions.assertEquals;


class HocLucTest {


   @ParameterizedTest(name = "diemTB4 = {0} -> {1}")
   @CsvSource({
           // Không hợp lệ: ngoài [0; 4]
           "-1.0,  Không hợp lệ",
           "-0.01, Không hợp lệ",
           "4.01,  Không hợp lệ",
           "5.0,   Không hợp lệ",
           // Biên 0 và 4
           "0.0,   Yếu",
           "4.0,   Xuất sắc",
           // Biên 2,0
           "1.99,  Yếu",
           "2.0,   Trung bình",
           "2.01,  Trung bình",
           // Biên 2,5
           "2.49,  Trung bình",
           "2.5,   Khá",
           "2.51,  Khá",
           // Biên 3,2
           "3.19,  Khá",
           "3.2,   Giỏi",
           "3.21,  Giỏi",
           // Biên 3,6
           "3.59,  Giỏi",
           "3.6,   Xuất sắc",
           "3.61,  Xuất sắc"
   })
   void xepLoaiHocLuc_theoGiaTriBien(double diem, String mongDoi) {
       // Act
       String thucTe = HocLuc.xepLoaiHocLuc(diem);
       // Assert
       assertEquals(mongDoi, thucTe);
   }
}

