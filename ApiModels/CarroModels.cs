namespace MinhaApi.ApiModels;

public class CarroModels
{
    
    public CarroModels( int km, int ano, int anoFabricaçao, string modelo, string versao)
    {
        Modelo = modelo;
        id = Guid.NewGuid().ToString("N").Substring(0, 8);
        Km = km;
        Ano = ano;
        AnoFabricaçao = anoFabricaçao;
        Versao = versao;
        

    }

    public string  id { get; init; }
    public string Modelo { get; private set; }
    public int Km { get; set; }
    public int Ano { get; set; }
    public int AnoFabricaçao { get; set; }
    public string Versao { get; set; }
    
    public void ChangeName(string modelo, string versao, int km )
    {
        Modelo = modelo;
        Versao = versao;
        Km = km;
        
        
    }
    
    public void SetInactive()
    {
        Modelo = "desativado";
        Km = 0;
        Ano = 0;
        AnoFabricaçao = 0;
        Versao = "desativado";
    }
    
    
    

}
