namespace AkilliHavalimaniBagajYonetimSistemi;

public class OzelBagaj : Bagaj
{
    public OzelBagaj(string? yolcuNo, string? ucusNo):base(yolcuNo, ucusNo)
    {
        
    }
    public override bool GuvenlikKontrolü()
    {
        throw new NotImplementedException();
    }

    public override int UcretHesapla(int bagajAgirligi)
    {
        return 750 + bagajAgirligi * 50;
    }
}
