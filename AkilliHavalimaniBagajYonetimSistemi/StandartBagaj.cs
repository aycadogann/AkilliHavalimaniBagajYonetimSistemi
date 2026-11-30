namespace AkilliHavalimaniBagajYonetimSistemi;

public class StandartBagaj : Bagaj
{

    public override bool GuvenlikKontrolü()
    {
        throw new NotImplementedException();
    }

    public override int UcretHesapla()
    {
        if (BagajAgirligi > 23)
            return (BagajAgirligi - 23) * 150;
        return 0;
    }
}
