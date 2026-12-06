namespace AkilliHavalimaniBagajYonetimSistemi;

public class StandartBagaj : Bagaj
{
    public StandartBagaj(string? yolcuNumarasi, string? ucusNo) : base(yolcuNumarasi, ucusNo)
    {
    }

    public override bool GuvenlikKontrolü()
    {
        throw new NotImplementedException();
    }

    public override int UcretHesapla(int bagajAgirligi)
    {
        if (bagajAgirligi > 23)
            return (bagajAgirligi - 23) * 150;
        return 0;
    }
}
