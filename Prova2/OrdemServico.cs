

//A classe ordem de serviço é responsável por controlar os serviços que são executados. Cada ordem
//de serviço possui um id, data de início, uma lista de ItemServico (um atributo do tipo List de
//ItemServico), status (se foi finalizado a ordem ou não), a porcentagem de desconto e o valor final da
//ordem. Além disso, cada ordem tem um veículo e um cliente (da classe Cliente para permitir qualquer
//tipo de cliente).

namespace Prova2
{
    public class OrdemServico
    {
        public int id;
        public DateTime dataInicio;
        public List<ItemServico> itemServicos;
        public string status;
        public double desconto;
        public double valorFinal;



        public int veiculo Veiculo();
        {
            return;
        }
    public int cliente Cliente();
        {
            return;
        }
  
    }
}
