namespace Exemplo_Heranca_Polimorfismo.Modelo
{
    //se a classe é abstrata os metodos de acesso do pai devem ser virtual
    public abstract class Material
    {
        //Props
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public DateTime DtPublicacao { get; set; }

        //Ctor
        public Material(string titulo, string autor, DateTime dtPublicaco)
        {
            Titulo = titulo;
            Autor = autor;
            DtPublicacao = dtPublicaco;
        }

        //Metodos
        public virtual void ExibirInformacao()
        {
            Console.WriteLine($"Titulo: {Titulo}\nAutor:{Autor}\nPublicacao:{DtPublicacao}\n");
        }
    }
}