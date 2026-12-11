package edu.hcmue.edureg;

import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.CsvSource;
import static org.junit.jupiter.api.Assertions.assertEquals;

class HocLucTest {
    @ParameterizedTest(name = "diem {0} -> {1}")
    @CsvSource({
            "-0.1, Không hợp lệ",
            "0,    Yếu",
            "1.99, Yếu",
            "2.0,  Trung bình",
            "2.49, Trung bình",
            "2.5,  Khá",
            "3.19, Khá",
            "3.2,  Giỏi",
            "3.59, Giỏi",
            "3.6,  Xuất sắc",
            "4.0,  Xuất sắc",
            "4.01, Không hợp lệ"
    })
    void xepLoaiHocLuc_theoGiaTriBien(double diem, String mongDoi) {
        assertEquals(mongDoi, HocLuc.xepLoaiHocLuc(diem));
    }
}