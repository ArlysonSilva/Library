namespace Exemplo_Heranca_Polimorfismo.Modelo
{
    //Classe herdada de Material
    public class Livro : Material
    {
        //Props
        public string Isbn { get; set; }

        public bool Emprestado { get; set; }
        //ctor
        public Livro(string titulo, string autor, DateTime dtPublicacao, string isbn)
            : base(titulo, autor, dtPublicacao)
        {
            //preencho a informação apenas do livro
            this.Isbn = isbn;
        }

        //Métodos filhos de uma classe abstrata pra ser executados precisam sobreescrever
        public override void ExibirInformacao()
        {
            base.ExibirInformacao();
            Console.WriteLine($"Isbn:{Isbn}");
        }
        public virtual void Emprestar()
        {
            Emprestado = true;
            Console.WriteLine("Material Emprestado\n");
        }

        public virtual void Devolver()
        {
            Emprestado = false;
            Console.WriteLine("Material devolvido");
        }

    }
}