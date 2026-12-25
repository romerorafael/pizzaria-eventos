# Pizzaria de Eventos

Projeto de estudo de mensageria e nuvem: uma pizzaria em que cada etapa do pedido é um programa separado, e eles
conversam só por mensagens.

O desenho do sistema e as decisões estão em [docs/arquitetura.md](docs/arquitetura.md).

## Passo a passo

- [x] **0. Arquitetura e repositório:** serviços, eventos e responsabilidades
- [ ] **1. Primeira mensagem:** um programa envia, outro recebe
- [ ] **2. Pedidos e Cozinha:** API publicando e confirmação de mensagem
- [ ] **3. Entrega e Painel ao vivo:** um evento com vários interessados
- [ ] **4. Quebrar de propósito:** novas tentativas, fila de erros e mensagens duplicadas
- [ ] **5. Banco de dados e outbox:** não perder mensagem entre o banco e a fila
- [ ] **6. Contêineres e testes automáticos:** Docker e GitHub Actions
- [ ] **7. Primeiro serviço na nuvem:** Cloud Run, configuração, segredos e alerta de orçamento
- [ ] **8. Sistema completo na nuvem:** Pub/Sub, logs e acompanhamento

## Requisitos

- .NET SDK 11
- Docker Desktop, a partir do passo 1
