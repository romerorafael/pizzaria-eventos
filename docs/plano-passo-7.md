# Plano do passo 7: primeiro serviço na nuvem

**Situação em 28/12/2026:** no ar. Falta só conferir na tela de faturamento o alerta e o teto de gastos, criados no
pedacinho 1. Pedidos está no Cloud Run, e um pedido feito pela nuvem foi conferido no Neon, com o
evento à espera do passo 8. Como usar, publicar e desligar: [nuvem.md](nuvem.md).

**Objetivo:** Pedidos rodando no Google Cloud Run, com um PostgreSQL na nuvem, senha guardada num cofre e gasto
controlado. Só Pedidos vai agora. Os outros serviços vão no passo 8, com o Pub/Sub.

**Pronto quando:** um pedido feito pela nuvem aparece no banco da nuvem, com o evento guardado à espera do passo 8, e o
alerta e o teto de gastos estão ligados.

## O desenho

```mermaid
flowchart LR
    Voce[Você] -->|HTTPS, com o token do seu login| Pedidos[Pedidos no Cloud Run]
    Pedidos -->|lê a senha ao ligar| Cofre[Secret Manager]
    Imagem[Artifact Registry] -->|imagem| Pedidos
    Pedidos -->|pedido + evento| Neon[(PostgreSQL no Neon)]
    Neon -.->|passo 8| PubSub{{Pub/Sub}}
```

## Decisões

| Decisão | Motivo | Custo aceito |
|---|---|---|
| Começar por Pedidos | Com o *outbox*, ele aceita pedidos mesmo sem mensageria. Os outros não fazem nada sem eventos | A pizza não é feita na nuvem até o passo 8 |
| Banco no Neon | Plano gratuito sem prazo, com 1 GB. Dorme após 5 minutos parado e acorda sozinho | Mais uma conta, e o primeiro acesso depois de dormir é mais lento |
| Serviço fechado, só com login | Se fosse aberto, qualquer pessoa poderia criar pedidos e gastar a cota | Testar exige um comando a mais |
| Cloud Run em `us-east4` e Neon em `aws-us-east-1` | Os dois ficam na Virgínia, então conversam rápido. É a faixa de preço mais barata | Mais distante do Brasil |
| No máximo 1 cópia do serviço | Limita o gasto e evita duas cópias criando as tabelas juntas | Não aguenta muitos acessos, o que não é preciso aqui |

Alternativas descartadas para o banco: o Cloud SQL, do próprio Google, não está na cota gratuita. O Supabase pausa o
projeto depois de uma semana sem uso.

## Quanto custa

Limites gratuitos por mês, conferidos em 27/12/2026:

| Serviço | Grátis | Nosso cuidado |
|---|---|---|
| Cloud Run | 2 milhões de acessos e 180 mil segundos de processador | Desliga quando ninguém usa |
| Artifact Registry | 0,5 GB | Apagar imagens antigas: cada uma ocupa cerca de 115 MB |
| Secret Manager | 6 versões de segredos | Só uma fica ativa. Destruir as antigas |
| Neon | 1 GB e 100 horas de processamento | Ao passar do limite, ele para em vez de cobrar |

O cadastro no Google Cloud pede um cartão. Quem nunca foi cliente pagante ganha US$ 300 de crédito por 90 dias e **não é
cobrado nesse período**, a menos que mude para a conta paga. No fim dos 90 dias, sem a mudança, os serviços param, e
são apagados 30 dias depois. A cota gratuita continua para quem muda.

Três proteções, da mais fraca para a mais forte:

1. **Alerta de orçamento:** avisa por e-mail, mas não impede o gasto.
2. **Teto de gastos (*spend cap*):** pausa o Cloud Run até o mês seguinte. Não é instantâneo, então um gasto pequeno pode
   passar. Falta confirmar se ele aparece durante o período de teste.
3. **Limites do serviço:** 1 cópia, pouca memória e acesso só com login.

## Pedacinhos

### 1. Conta, projeto e proteção de gastos
- Criar a conta e um projeto só para a pizzaria.
- Criar o alerta de orçamento e o teto do Cloud Run **antes** de pôr qualquer coisa no ar.
- Instalar o `gcloud`, o programa que controla o Google Cloud pelo terminal.
- **Ver:** o alerta na tela e `gcloud config list` mostrando o projeto.

### 2. Banco na nuvem
- Criar a conta no Neon e o banco `pedidos`.
- Rodar Pedidos **no computador**, apontando para o banco da nuvem.
- **Ver:** um pedido feito aqui aparecer no painel do Neon.

### 3. Pedidos sem mensageria
- Hoje Pedidos fecha se não encontrar o RabbitMQ, que não vai existir na nuvem.
- Mudança no código: sem o endereço do RabbitMQ na configuração, ele não liga o publicador e avisa no log. Os eventos
  ficam em `eventos_pendentes`.
- Teste automático para essa regra.
- **Ver:** Pedidos ligado sem RabbitMQ, aceitando pedidos. Com o `docker compose`, tudo continua como antes.

### 4. Senha no cofre
- Guardar o endereço do banco no Secret Manager, pela tela. Pelo PowerShell, uma quebra de linha pode entrar junto.
- Criar uma identidade própria para Pedidos, com permissão só para ler esse segredo.
- **Ver:** o segredo na lista, e nenhuma senha da nuvem no código ou no Git.

### 5. No ar
- Criar o depósito de imagens, enviar a imagem e publicar no Cloud Run.
- Acessar com o token do seu login. O plano previa o `gcloud run services proxy`, mas ele exige instalar outro componente.
- **Ver:** um pedido pela nuvem, a linha no Neon, o evento pendente e o log na tela. Sem login, o acesso é recusado.

### 6. Revisão
- Atualizar o README e a arquitetura, conferir os gastos e fazer o commit.
- Escrever como desligar tudo.

## Quem faz o quê

- **Você:** cadastros, cartão, senhas e aceite de termos. O endereço do banco com a senha não deve ser colado na conversa.
- **Claude:** orienta, testa o código antes numa cópia e revisa depois.

## Para o passo 8

- No modo mais barato do Cloud Run, o processador só trabalha durante um acesso. O carteiro do *outbox*, que confere a
  cada segundo, não funciona bem assim, e ainda impediria o Neon de dormir. Será preciso outro jeito de acioná-lo.

## Fontes

- [Cota gratuita e período de teste do Google Cloud](https://docs.cloud.google.com/free/docs/free-cloud-features)
- [Preços do Cloud Run](https://cloud.google.com/run/pricing)
- [Teto de gastos](https://docs.cloud.google.com/billing/docs/how-to/budgets-spend-caps)
- [Segredos no Cloud Run](https://docs.cloud.google.com/run/docs/configuring/services/secrets)
- [Acesso a um serviço fechado](https://docs.cloud.google.com/run/docs/authenticating/developers)
- [Planos do Neon](https://neon.com/docs/introduction/plans) e [regiões](https://neon.com/docs/introduction/regions)
- [Preços do Supabase](https://supabase.com/pricing)
