package edu.hcmue.edureg;


public final class KiemTraTrungLich {
    public boolean trungLich(Lich a, Lich b) {
        kiemTra(a);
        kiemTra(b);
        return a.thu() == b.thu()
            && a.batDau() <= b.ketThuc()
            && b.batDau() <= a.ketThuc();
    }

    private void kiemTra(Lich lich) {
        if (lich == null || lich.thu() < 2 || lich.thu() > 8
                || lich.batDau() < 1 || lich.ketThuc() > 12
                || lich.batDau() > lich.ketThuc()) {
            throw new IllegalArgumentException("Lịch không hợp lệ");
        }
    }
}
