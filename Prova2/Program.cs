//a) Crie uma instância de cliente do tipo PF, atribuindo o telefone “69 998078976”, data de castro
//“03 / 12 / 2025”, nome “João do teste”, data de nascimento “22/09/1989”, CPF “023.589.756-75”.
//Também crie uma instância de serviço com descrição “Troca de óleo”, valor sugerido R$ 180,00,
//tempo estimado 30 minutos.
using Prova2;

ClientePF PF = new ClientePF();
PF.telefone = ("69 998078976");
PF.dataCadastro = "03-12-2025";
PF.nome = "João do Teste";
PF.dataNasc = "22-09-1989";
PF.cpf = "023.589.756-75";
Servico S = new Servico();
S.descricao = "Troca de óleo";
S.valor = "180";
S.tempoServico = 30;

//b) Crie uma instância da classe Ordem de Serviço, passando os valores DataInicio “03/12/2025”, status
//“Aberto”, desconto “2%”, atribui o cliente criado na letra A como sendo o cliente da ordem.
OrdemServico OS = new OrdemServico();
OS.dataInicio = ("03-12-2025");
OS.status = "Aberto";
OS.desconto = "2%";

//c) Crie uma instância da Classe ItemServico, passando os seguintes valores ValorUnitário “R$ 180”,
//Quantidade “2”, para a Ordem de serviço, atribui a Ordem criada na letra B e o serviço do item o
//serviço criado na letra A. Atribui a instância criada da classe ItemServico na lista da Ordem de
//serviço.
ItemServico IS = new ItemServico();
IS.valorUnit = "180";
IS.quantidade = "2";
IS.(OS);


//d) Usando o objeto da ordem de serviço, chame o método responsável por calcular o valor final da
//ordem e imprime esse resultado na tela para o usuário.//
