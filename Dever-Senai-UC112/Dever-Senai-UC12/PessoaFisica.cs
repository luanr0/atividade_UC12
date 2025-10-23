namespace SistemaControleClientes
{
    // Implementa Herança: herda de Clientes
    public class PessoaFisica : Clientes
    {
        // Atributos específicos da Pessoa Física
        public string cpf { get; set; }
        public string rg { get; set; }

        // Sobrescrita do método (Polimorfismo): Implementa a regra de imposto PF (10%)
        public override void Pagar_Imposto(float v)
        {
            this.valor = v;
            this.valor_imposto = this.valor * 0.10f; // 10% de imposto
            this.total = this.valor + this.valor_imposto;
        }
    }
}