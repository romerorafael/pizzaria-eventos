# Arquitetura

Este documento descreve o sistema completo. Cada parte só é construída no passo indicado no [README](../README.md).

## Visão geral

```mermaid
flowchart LR
    Cliente -->|HTTP| Pedidos
    Pedidos -->|PedidoCriado| Broker{{Broker}}
    Broker -->|PedidoCriado| Cozinha
    Cozinha -->|PizzaPronta| Broker
    Broker -->|PizzaPronta| Entrega
    Entrega -->|PedidoEntregue| Broker
    Broker -->|todos os eventos| Painel
    Painel -->|tela ao vivo| Navegador
```

O **broker** é o correio do sistema: recebe as mensagens, guarda e entrega. No computador, é o RabbitMQ. Na nuvem,
o Pub/Sub.

## Vocabulário

| Termo | Significado |
|---|---|
| Evento | Mensagem que conta algo que já aconteceu. Por isso o nome fica no passado: `PedidoCriado`. |
| Produtor | Quem publica a mensagem. Não sabe quem vai receber. |
| Consumidor | Quem recebe e processa a mensagem. |
| Fila | Onde as mensagens esperam até o consumidor processar. |
| Exchange | Quem recebe a mensagem do produtor e coloca uma cópia em cada fila interessada. A nossa se chama `pizzaria`. |
| Confirmação (*ack*) | Aviso do consumidor de que terminou. Sem ela, o broker entrega a mensagem de novo. |

## Serviços

Cada serviço tem uma única responsabilidade e roda sozinho.

| Serviço | Responsabilidade | Recebe | Publica |
|---|---|---|---|
| Pedidos | Aceitar e validar pedidos | HTTP | `PedidoCriado` |
| Cozinha | Preparar a pizza | `PedidoCriado` | `PizzaPronta` |
| Entrega | Levar ao cliente | `PizzaPronta` | `PedidoEntregue` |
| Painel | Mostrar a situação dos pedidos ao vivo | todos os eventos | nada |

Regras:

- Um serviço nunca chama outro diretamente nem lê o banco de outro.
- O Painel monta a própria visão a partir dos eventos.
- Para simplificar, cada pedido tem uma pizza. O preparo e a entrega são simulados com uma espera curta.

## Eventos

Todo evento viaja no mesmo envelope:

| Campo | Para quê |
|---|---|
| `id` | Identifica a mensagem e permite descobrir duplicadas |
| `tipo` | Nome do evento |
| `versao` | Permite mudar o formato no futuro |
| `ocorridoEm` | Data e hora em UTC |
| `pedidoId` | Liga todos os eventos do mesmo pedido |
| `dados` | Conteúdo próprio de cada evento |

Exemplo:

```json
{
  "id": "5b0c1f0e-6a55-4f0e-9d39-0c5c1a7e2b11",
  "tipo": "PedidoCriado",
  "versao": 1,
  "ocorridoEm": "2026-12-25T22:30:00Z",
  "pedidoId": "c1d7a3a4-2f43-4a53-8a0b-7f4b7c0f9e22",
  "dados": { "cliente": "Ana", "sabor": "Calabresa" }
}
```

## Filas

Cada consumidor tem a própria fila. Assim, todos os interessados recebem uma cópia do evento, e a parada de um não
atrapalha os outros.

| Fila | Recebe |
|---|---|
| `cozinha` | `PedidoCriado` |
| `entrega` | `PizzaPronta` |
| `painel-pedido-criado` | `PedidoCriado` |
| `painel-pizza-pronta` | `PizzaPronta` |
| `painel-pedido-entregue` | `PedidoEntregue` |

O Painel tem uma fila por evento, porque cada consumidor trata um único tipo. Assim, o consumidor da Cozinha e da
Entrega serve para ele sem mudança.

Cada fila tem uma fila de erros ao lado, com o final `-erros`, como `cozinha-erros`. O RabbitMQ não muda as opções de
uma fila que já existe: para mudá-las, é preciso apagar a fila antes.

## Quando algo falha

| Situação | Resposta | Passo |
|---|---|---|
| Consumidor desligado | A mensagem espera na fila | 2 |
| Consumidor cai no meio do trabalho | A confirmação só vem depois do trabalho. Sem ela, a mensagem é entregue de novo | 2 |
| Erro passageiro | Até 4 tentativas, com espera de 1, 2 e 4 segundos | 4 |
| Erro que não passa | A mensagem vai para uma fila de erros | 4 |
| Mensagem duplicada | O consumidor guarda os `id` já processados e ignora a repetição | 4 e 5 |
| Pedidos ligado sem o endereço do broker | Avisa no log e guarda os eventos no banco. Quando houver broker, eles são publicados | 7 |
| Pedido salvo, mas evento não publicado | *Outbox*: os dois são gravados na mesma transação, e o evento é publicado depois | 5 |

A entrega é **pelo menos uma vez**: uma mensagem pode chegar repetida, e todo consumidor precisa aguentar isso.
Cada evento recebido passa por camadas: `ManipuladorSemRepeticao`, `ManipuladorComTentativas` e, por fim, a classe do
serviço. Os `id` ficam na tabela `eventos_processados` do banco de cada consumidor.

A ordem também não é garantida. O Painel não pode voltar um pedido para uma situação anterior.

## Bancos

Um só PostgreSQL, com um banco para cada serviço.

| Banco | Tabelas |
|---|---|
| `pedidos` | `pedidos` e `eventos_pendentes` |
| `cozinha`, `entrega` | `eventos_processados` |
| `painel` | `eventos_processados` e `quadro` |

O *outbox* funciona em duas partes:

1. `RepositorioDePedidos` grava o pedido e o evento na mesma transação.
2. `PublicadorDeEventosPendentes` procura, a cada segundo, os eventos sem `PublicadoEm`, publica e marca. Se cair entre
   publicar e marcar, o evento sai de novo com o mesmo `id`, e o consumidor ignora a repetição.

Limite conhecido: só Pedidos tem *outbox*. Se a Cozinha cair depois de publicar `PizzaPronta` e antes de guardar o `id`
recebido, ela refaz a pizza e publica um evento com outro `id`, que ninguém reconhece como repetido. O mesmo vale para
a Entrega.

## Organização do código

```
src/
  Contratos/             eventos e envelope, sem dependências
  Mensageria/            interfaces para publicar e consumir
  Mensageria.RabbitMq/   implementação local (passo 2)
  Mensageria.Postgres/   registro dos eventos já processados (passo 5)
  Mensageria.PubSub/     implementação na nuvem (passo 8)
  Pedidos/  Cozinha/  Entrega/  Painel/
tests/
  Testes.Unidade/        uma peça por vez, com dublês
  Testes.Integracao/     com RabbitMQ e PostgreSQL de verdade, no Docker
```

Dentro de cada serviço, o código é separado por responsabilidade. Exemplo com Pedidos:

```
Pedidos/
  Dominio/      o que é um pedido e suas regras: Pedido
  Aplicacao/    o que o serviço faz: CriarPedido
  Api/          entrada por HTTP: NovoPedidoRequest, PedidosEndpoints
  Infraestrutura/  ferramentas concretas, como o FornoSimulado da Cozinha
  Program.cs    só liga as peças e inicia o serviço
```

- As dependências apontam para dentro: `Api` conhece `Aplicacao`, que conhece `Dominio`. O `Dominio` não conhece ninguém.
- Só a montagem do serviço conhece o RabbitMQ, por meio de `Mensageria.RabbitMq`: o `Program.cs` e, em Pedidos, a classe
  `PublicacaoDeEventosExtensions`. O resto usa as interfaces de `Mensageria`.
- Cada classe, record ou interface fica no próprio arquivo, com o mesmo nome.
- Um objeto nunca existe em estado inválido: as regras são conferidas no construtor.
- Um serviço sem HTTP, como a Cozinha, não tem a pasta `Api`.

Como o SOLID aparece aqui:

- **Responsabilidade única:** cada serviço cuida de uma etapa.
- **Aberto/fechado:** um novo interessado, como um serviço de avaliações, entra com uma fila nova, sem mudar quem
  publica.
- **Substituição:** RabbitMQ e Pub/Sub precisam passar nos mesmos testes de comportamento.
- **Segregação de interfaces:** publicar e consumir são interfaces separadas. Pedidos só publica, e o Painel só consome.
- **Inversão de dependência:** as regras dependem das interfaces de `Mensageria`, e só a inicialização de cada
  serviço escolhe a implementação.

## Contêineres e configuração

- Um só `Dockerfile` serve aos quatro serviços. O argumento `SERVICO` diz qual compilar.
- Nenhum endereço fica no código. No computador, eles vêm do `appsettings.Development.json`. Nos contêineres, de
  variáveis de ambiente no `compose.yaml`, como `ConnectionStrings__RabbitMq`. Na nuvem, o endereço do banco vem do
  Secret Manager.
- Em Pedidos, o endereço do RabbitMQ é opcional. Sem ele, `PublicacaoDeEventosExtensions` não liga o publicador e liga o
  `AvisoDeMensageriaDesligada`.
- No `docker compose`, os serviços só ligam depois que o RabbitMQ e o PostgreSQL respondem.
- `postgres/criar-bancos.sql` cria os bancos quando o volume está vazio. Cada serviço cria as próprias tabelas ao ligar.

## Decisões

| Decisão | Motivo | Custo aceito |
|---|---|---|
| Serviços separados, num só repositório | Ver a mensageria funcionando entre programas de verdade | Mais peças do que uma pizzaria pequena precisaria |
| Eventos, sem um coordenador central | O fluxo é simples e reto | O caminho completo só aparece juntando os eventos |
| RabbitMQ no computador | Mostra filas e mensagens numa tela própria e roda no Docker | Será preciso trocar na nuvem |
| Pub/Sub na nuvem | Entrega por HTTP, o que permite ao Cloud Run desligar quando ocioso | As filas são configuradas de outro jeito |
| Biblioteca do RabbitMQ direto, sem MassTransit ou similar | Aprender o que essas ferramentas escondem | Escrever mais código |
| PostgreSQL, só no passo 5 | Primeiro sentir o problema, depois resolver | Até lá, reiniciar um serviço apaga a memória dele |
| Entity Framework em Pedidos, SQL direto no resto | Pedidos grava duas tabelas juntas e muda com o tempo. As outras são pequenas e fixas | Dois jeitos de acessar o banco |
| *Outbox* consultado a cada segundo | Simples de entender | Até um segundo de espera por evento |
| Tabelas criadas ao ligar o serviço | Um comando basta para começar | Com várias cópias do mesmo serviço, seria melhor uma etapa separada |
| PostgreSQL da nuvem no Neon | Plano gratuito sem prazo, e dorme sem uso | Mais uma conta, e o primeiro acesso depois de dormir é mais lento |
| Na nuvem, serviço fechado e com uma só cópia | Limita o gasto e o acesso | Testar exige login, e não aguenta muitos acessos |

O que está na nuvem e como publicar: [nuvem.md](nuvem.md).
