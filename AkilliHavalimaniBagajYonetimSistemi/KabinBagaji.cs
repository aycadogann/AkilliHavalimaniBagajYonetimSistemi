namespace AkilliHavalimaniBagajYonetimSistemi;

public class KabinBagaji : Bagaj
{
    public override bool GuvenlikKontrolü()
    {
        throw new NotImplementedException();
    }

    public override int UcretHesapla()
    {
        if (BagajAgirligi > 8)
            return (BagajAgirligi - 8) * 200;
        return 0;
    }
}
