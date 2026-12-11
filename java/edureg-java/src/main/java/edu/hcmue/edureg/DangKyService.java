package edu.hcmue.edureg;


public final class DangKyService {
    private static final int TIN_CHI_TOI_DA = 25;
    private final HocPhanRepository repo;

    public DangKyService(HocPhanRepository repo) { this.repo = repo; }

    public boolean coTheDangKy(String mssv, String maHocPhan) {
        return repo.tongTinChiDaDangKy(mssv) + repo.soTinChi(maHocPhan) <= TIN_CHI_TOI_DA;
    }
}
