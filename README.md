# Pizzaria de Eventos

Projeto de estudo de mensageria e nuvem: uma pizzaria em que cada etapa do pedido é um programa separado, e eles
conversam só por mensagens.

O desenho do sistema e as decisões estão em [docs/arquitetura.md](docs/arquitetura.md).

## Passo a passo

- [x] **0. Arquitetura e repositório:** serviços, eventos e responsabilidades
- [x] **1. Primeira mensagem:** um programa envia, outro recebe
- [x] **2. Pedidos e Cozinha:** API publicando e confirmação de mensagem
- [x] **3. Entrega e Painel ao vivo:** um evento com vários interessados
- [x] **4. Quebrar de propósito:** novas tentativas, fila de erros e mensagens duplicadas
- [x] **5. Banco de dados e outbox:** não perder mensagem entre o banco e a fila
- [ ] **6. Contêineres e testes automáticos:** Docker e GitHub Actions
- [ ] **7. Primeiro serviço na nuvem:** Cloud Run, configuração, segredos e alerta de orçamento
- [ ] **8. Sistema completo na nuvem:** Pub/Sub, logs e acompanhamento

## Requisitos

- .NET SDK 11
- Docker Desktop

## Rodar

Suba o RabbitMQ e o PostgreSQL:

```powershell
docker compose up -d
```

Só na primeira vez, crie os bancos e as tabelas de Pedidos:

```powershell
'cozinha','entrega','painel' | ForEach-Object { docker compose exec postgres createdb -U pizzaria $_ }
```
```powershell
dotnet tool restore
```
```powershell
dotnet ef database update --project src/Pedidos
```

Ligue cada serviço em um terminal:

```powershell
dotnet run --project src/Painel
```
```powershell
dotnet run --project src/Entrega
```
```powershell
dotnet run --project src/Cozinha
```
```powershell
dotnet run --project src/Pedidos
```

Faça um pedido em outro terminal:

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:5100/pedidos -ContentType 'application/json' -Body '{"cliente":"Ana","sabor":"Calabresa"}'
```

Acompanhe os pedidos ao vivo em http://localhost:5200. A tela do RabbitMQ fica em http://localhost:15672, com usuário e senha `guest`.

## Provocar falhas

| Sabor | O que acontece |
|---|---|
| `Teimosa` | O forno falha duas vezes e depois funciona |
| `Impossivel` | O forno falha sempre, e o pedido vai para a fila `cozinha-erros` |
