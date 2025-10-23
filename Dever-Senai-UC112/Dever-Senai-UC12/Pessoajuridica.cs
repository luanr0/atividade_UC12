namespace SistemaControleClientes
{
    // Implementa Herança: herda de Clientes
    public class PessoaJuridica : Clientes
    {
        // Atributos específicos da Pessoa Jurídica
        public string cnpj { get; set; }
        public string ie { get; set; }

        // Sobrescrita do método (Polimorfismo): Implementa a regra de imposto PJ (20%)
        public override void Pagar_Imposto(float v)
        {
            this.valor = v;
            this.valor_imposto = this.valor * 0.20f; // 20% de imposto
            this.total = this.valor + this.valor_imposto;
        }
    }
}