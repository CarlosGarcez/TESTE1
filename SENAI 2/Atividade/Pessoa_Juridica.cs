using System;

namespace Atividade
{
    class Pessoa_Juridica
    {
        public string nome;
        public string endereco;
        public string cnpj;
        public string ie;
        public float valor;
        public float valor_imposto;
        public float total;

        public void Pagar_Imposto(float valorCompra)
        {
            valor = valorCompra;
            // Exemplo: imposto de 15% para pessoa jurídica
            valor_imposto = valor * 0.15f;
            total = valor + valor_imposto;
        }
    }
}
