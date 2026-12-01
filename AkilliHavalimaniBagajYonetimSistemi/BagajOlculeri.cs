namespace AkilliHavalimaniBagajYonetimSistemi;

public struct BagajOlculeri
{
    public int BagajEn;
    public int BagajBoy;
    public int BagajYukseklik;

    public int BagajHacimHesapla () => BagajEn * BagajBoy * BagajYukseklik;
}
