namespace JC.Consulta.Api.Models
{
    public class Item
    {
        public int anioreg { get; set; }
        public string? carArea { get; set; }
        public string? carCons { get; set; }
        public string? carNivel { get; set; }
        public string? carSarea { get; set; }
        public string? curp { get; set; }
        public string desins { get; set; }
        public string? foja { get; set; }
        public string idCedula { get; set; }
        public int inscons { get; set; }
        public int insedo { get; set; }
        public string? libro { get; set; }
        public string materno { get; set; }
        public string? maternoM { get; set; }
        public string nombre { get; set; }
        public string? nombreM { get; set; }
        public string? numero { get; set; }
        public string paterno { get; set; }
        public string? paternoM { get; set; }
        public string sexo { get; set; }
        public string tipo { get; set; }
        public string titulo { get; set; }
    }

    public class Root
    {
        public List<Item> items { get; set; }
        public string? filename { get; set; }
        public string? idCedula { get; set; }
        public string? idProfesionista { get; set; }
        public string? sessionId { get; set; }
        public string? theStream { get; set; }
        public string? token { get; set; }
        public string? urlVideo { get; set; }
    }
}
