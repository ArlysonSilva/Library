using Exemplo_Heranca_Polimorfismo.Modelo;

namespace Exemplo_Heranca_Polimorfismo
{
    public class Program
    {
        static void Main(string[] args)
        {

            List<Material> materiais = new List<Material>();

            //Instanciando uma classe Material
            //Material m = new Material("Heranca Maligna", "Prof. Marcilio", DateTime.Now);
            //m.ExibirInformacao();

            //materiais.Add(m);

            //Instanciando uma classe Livro
            Material l = new Livro("Heranca Maligna 2", "Prof. Marcilio", DateTime.Now, "123");
            //l.ExibirInformacao();

            materiais.Add(l);

            Material ml = new Livro("Heranca Maligna 3", "Prof. M", DateTime.Now, "1234");
            //ml.ExibirInformacao();

            materiais.Add(ml);

            //Instancia uma classe Ebook
            Material e = new Ebook("Heranca Maligna 4", "Prof. M", DateTime.Now, 8.9f);
            //e.ExibirInformacao();

            materiais.Add(e);

            //loop
            foreach (Material mat in materiais)
            {
                mat.ExibirInformacao();
                Console.WriteLine("Deseja emprestar um livro");
                int opc = int.Parse(Console.ReadLine());

                if (opc == 1 && mat.GetType() == typeof(Livro))
                {
                    //forçando a variavel mat ser um livro para acessar os métodos isso é chamado de 
                    // cast
                    ((Livro)mat).Emprestar();
                }


            }


        }
    }
}