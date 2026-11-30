namespace AkilliHavalimaniBagajYonetimSistemi;

public class OzelBagaj : Bagaj
{
    public override bool GuvenlikKontrolü()
    {
        throw new NotImplementedException();
    }

    public override int UcretHesapla()
    {
        return 750 + BagajAgirligi * 50;
    }
}
