namespace Exemplo_Heranca_Polimorfismo.Modelo
{
    public class Ebook : Material
    {
        //props
        public float TamanhoMb { get; set; }

        //ctor
        public Ebook(string titulo, string autor, DateTime dateTime, float tamanho)
            : base(titulo, autor, dateTime)
        {
            TamanhoMb = tamanho;
        }

        //Exibir
        public override void ExibirInformacao()
        {
            base.ExibirInformacao();
            Console.WriteLine($"Tamanho: {TamanhoMb}");
        }

    }
}