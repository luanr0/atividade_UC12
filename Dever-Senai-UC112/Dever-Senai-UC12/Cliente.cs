namespace SistemaControleClientes
{
    // Classe abstrata para servir como modelo e base para herança
    public abstract class Clientes
    {
        // Propriedades Públicas (Acesso direto)
        public string nome { get; set; }
        public string endereco { get; set; }

        // Atributos Protegidos (Encapsulamento): Apenas classes filhas podem acessar
        protected float valor { get; set; }
        protected float valor_imposto { get; set; }
        protected float total { get; set; }

        // Método Virtual para Polimorfismo: será sobrescrito nas classes filhas
        public virtual void Pagar_Imposto(float v)
        {
            this.valor = v;
            // O cálculo do imposto é definido nas classes filhas
        }

        // Método Comum para mostrar o resultado
        public void MostrarResultado()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Cálculo da Compra/Serviço");
            Console.WriteLine("Cliente: " + nome);
            Console.WriteLine("Endereço: " + endereco);
            Console.WriteLine("Valor da Compra/Serviço: " + valor.ToString("C"));
            Console.WriteLine("Valor do Imposto: " + valor_imposto.ToString("C"));
            Console.WriteLine("Total a Pagar: " + total.ToString("C"));
            Console.WriteLine("------------------------------------------");
        }
    }
}