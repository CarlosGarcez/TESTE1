using System;

namespace Atividade
{
    class Pessoa_Fisica
    {
        public string nome;
        public string endereco;
        public string cpf;
        public string rg;
        public float valor;
        public float valor_imposto;
        public float total;

        public void Pagar_Imposto(float valorCompra)
        {
            valor = valorCompra;
            // Exemplo: imposto de 10% para pessoa física
            valor_imposto = valor * 0.10f;
            total = valor + valor_imposto;
        }
    }
}
