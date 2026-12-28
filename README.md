# Pizzaria de Eventos

![Testes](https://github.com/romerorafael/pizzaria-eventos/actions/workflows/testes.yml/badge.svg)

Projeto de estudo de mensageria e nuvem: uma pizzaria em que cada etapa do pedido é um programa separado, e eles
conversam só por mensagens.

O desenho do sistema e as decisões estão em [docs/arquitetura.md](docs/arquitetura.md). O serviço Pedidos também roda no
Google Cloud: veja [docs/nuvem.md](docs/nuvem.md).

## Passo a passo

- [x] **0. Arquitetura e repositório:** serviços, eventos e responsabilidades
- [x] **1. Primeira mensagem:** um programa envia, outro recebe
- [x] **2. Pedidos e Cozinha:** API publicando e confirmação de mensagem
- [x] **3. Entrega e Painel ao vivo:** um evento com vários interessados
- [x] **4. Quebrar de propósito:** novas tentativas, fila de erros e mensagens duplicadas
- [x] **5. Banco de dados e outbox:** não perder mensagem entre o banco e a fila
- [x] **6. Contêineres e testes automáticos:** Docker e GitHub Actions
- [x] **7. Primeiro serviço na nuvem:** Cloud Run, configuração, segredos e alerta de orçamento
- [ ] **8. Sistema completo na nuvem:** Pub/Sub, logs e acompanhamento

## Requisitos

- Docker Desktop
- .NET SDK 11, só para desenvolver e testar

## Rodar

Ligue a pizzaria inteira. A primeira vez demora mais, porque cria as imagens:

```powershell
docker compose up -d --build
```

Faça um pedido:

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:5100/pedidos -ContentType 'application/json' -Body '{"cliente":"Ana","sabor":"Calabresa"}'
```

Acompanhe os pedidos ao vivo em http://localhost:5200. A tela do RabbitMQ fica em http://localhost:15672, com usuário e
senha `guest`.

Desligue sem perder os dados:

```powershell
docker compose stop
```

## Desenvolver

Para rodar um serviço fora do contêiner, desligue o dele antes. Exemplo com a Cozinha:

```powershell
docker compose stop cozinha
```
```powershell
dotnet run --project src/Cozinha
```

Para ligar Pedidos sem mensageria, como na nuvem, deixe o endereço do RabbitMQ vazio. Os eventos ficam guardados no banco:

```powershell
dotnet run --project src/Pedidos -- --ConnectionStrings:RabbitMq=
```

## Testar

Com o Docker ligado:

```powershell
dotnet test
```

Os testes de integração ligam um RabbitMQ e um PostgreSQL próprios e os apagam no final. O GitHub Actions roda tudo a
cada envio para a `main`.

## Provocar falhas

| Sabor | O que acontece |
|---|---|
| `Teimosa` | O forno falha duas vezes e depois funciona |
| `Impossivel` | O forno falha sempre, e o pedido vai para a fila `cozinha-erros` |
