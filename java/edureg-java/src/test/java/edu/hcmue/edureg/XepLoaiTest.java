package edu.hcmue.edureg;


import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.CsvFileSource;
import org.junit.jupiter.params.provider.ValueSource;
import static org.junit.jupiter.api.Assertions.*;

class XepLoaiTest {
    @ParameterizedTest
    @CsvFileSource(resources = "/diem-bva.csv", numLinesToSkip = 1)
    void quyDoiTaiCacBien(double diem, String mongDoi) {
        assertEquals(mongDoi, XepLoai.tuDiem(diem));
    }

    @ParameterizedTest
    @ValueSource(doubles = {-0.1, 10.1, -3, 12, Double.NaN})
    void diemKhongHopLe(double diem) {
        assertThrows(IllegalArgumentException.class, () -> XepLoai.tuDiem(diem));
    }
}
