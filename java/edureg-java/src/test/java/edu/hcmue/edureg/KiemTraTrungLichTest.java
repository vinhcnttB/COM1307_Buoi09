package edu.hcmue.edureg;


import org.junit.jupiter.api.Test;
import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.CsvSource;
import static org.junit.jupiter.api.Assertions.*;

class KiemTraTrungLichTest {
    private final KiemTraTrungLich service = new KiemTraTrungLich();

    @ParameterizedTest
    @CsvSource({
        "2,1,3,3,1,3,false",
        "2,1,2,2,5,6,false",
        "2,1,3,2,4,6,false",
        "2,2,5,2,4,7,true",
        "2,1,8,2,3,5,true",
        "2,2,5,2,2,5,true",
        "2,4,7,2,2,5,true",
        "2,5,6,2,1,2,false",
        "2,1,3,2,3,6,true",
        "8,12,12,8,12,12,true",
        "2,1,1,2,1,1,true",
        "2,7,9,2,1,6,false"
    })
    void xacDinhGiaoNhau(int thuA, int dauA, int cuoiA,
                        int thuB, int dauB, int cuoiB, boolean mongDoi) {
        var a = new Lich(thuA, dauA, cuoiA);
        var b = new Lich(thuB, dauB, cuoiB);
        assertEquals(mongDoi, service.trungLich(a, b));
    }

    @ParameterizedTest
    @CsvSource({"1,1,3", "9,1,3", "2,0,3", "2,5,13", "2,5,4"})
    void tuChoiLichSai(int thu, int dau, int cuoi) {
        assertThrows(IllegalArgumentException.class,
            () -> service.trungLich(new Lich(thu, dau, cuoi), new Lich(2, 1, 2)));
    }

    @Test
    void kiemTraCaLichThuHai() {
        assertThrows(IllegalArgumentException.class,
            () -> service.trungLich(new Lich(2, 1, 2), new Lich(3, 5, 4)));
    }

    @Test
    void tuChoiLichNull() {
        assertThrows(IllegalArgumentException.class,
            () -> service.trungLich(new Lich(2, 1, 2), null));
    }
}
