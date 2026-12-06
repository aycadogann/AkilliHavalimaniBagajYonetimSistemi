namespace AkilliHavalimaniBagajYonetimSistemi;

public class KabinBagaji : Bagaj
{
    public KabinBagaji(string? yolcuNo, string? ucusNo):base(yolcuNo,ucusNo)
    {
        
    }
    public override bool GuvenlikKontrolü()
    {
        throw new NotImplementedException();
    }

    public override int UcretHesapla(int bagajAgirligi)
    {
        if (bagajAgirligi > 8)
            return (bagajAgirligi - 8) * 200;
        return 0;
    }
}
