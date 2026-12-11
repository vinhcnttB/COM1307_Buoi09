package edu.hcmue.edureg;


import org.junit.jupiter.api.extension.ExtendWith;
import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.CsvSource;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class DangKyServiceTest {
    @Mock HocPhanRepository repo;

    @ParameterizedTest
    @CsvSource({"21,3,true", "22,3,true", "23,3,false"})
    void bien25(int daCo, int them, boolean mongDoi) {
        when(repo.tongTinChiDaDangKy("SV01")).thenReturn(daCo);
        when(repo.soTinChi("HP01")).thenReturn(them);
        var service = new DangKyService(repo);

        boolean thucTe = service.coTheDangKy("SV01", "HP01");

        assertEquals(mongDoi, thucTe);
        verify(repo).tongTinChiDaDangKy("SV01");
        verify(repo).soTinChi("HP01");
    }
}
