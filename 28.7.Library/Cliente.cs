namespace _28._7.Library;

public class Cliente
{
    public string Nome { get; set; }
    public string Cognome { get; set; }
    public string CodiceFiscale { get; set; }
    public string Citta { get; set; }
    public string Provincia { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }

    public Cliente()
    {
    }
    public Cliente(string nome, string cognome, string codiceFiscale, string citta, string provincia, string email, string telefono)
    {
        Nome = nome;
        Cognome = cognome;
        CodiceFiscale = codiceFiscale;
        Citta = citta;
        Provincia = provincia;
        Email = email;
        Telefono = telefono;
    }

    public override string ToString()
    {
        return $"nome: {Nome}, cognome: {Cognome}, codice fiscale: {CodiceFiscale}";
    }

}