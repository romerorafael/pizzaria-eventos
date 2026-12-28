# Pedidos na nuvem

Como o serviço Pedidos roda no Google Cloud, como publicar uma versão nova e como desligar tudo. O motivo de cada
escolha está no [plano do passo 7](plano-passo-7.md).

## O que existe lá

| Peça | Nome | Para quê |
|---|---|---|
| Projeto do Google Cloud | `pizzaria-eventos` | Junta tudo da pizzaria |
| Cloud Run | `pedidos`, em `us-east4` | Roda o serviço. Desliga sozinho sem acessos |
| Artifact Registry | `pizzaria`, em `us-east4` | Guarda as imagens |
| Secret Manager | `pedidos-banco` | Guarda o endereço do banco, com a senha |
| Conta de serviço | `pedidos` | Identidade do serviço. Só pode ler o `pedidos-banco` |
| Neon | banco `pedidos`, em `aws-us-east-1` | PostgreSQL na nuvem |

Não há RabbitMQ na nuvem. Sem o endereço dele, Pedidos avisa no log e guarda os eventos em `eventos_pendentes` até o
passo 8.

## Fazer um pedido

O serviço só aceita quem tem login e permissão. O token vale cerca de uma hora e não deve ser mostrado.

```powershell
$token = gcloud auth print-identity-token
```
```powershell
$url = gcloud run services describe pedidos --region=us-east4 --project=pizzaria-eventos --format="value(status.url)"
```
```powershell
Invoke-RestMethod -Method Post -Uri "$url/pedidos" -Headers @{ Authorization = "Bearer $token" } -ContentType 'application/json' -Body '{"cliente":"Ana","sabor":"Calabresa"}'
```

Sem o cabeçalho `Authorization`, a resposta é 403.

## Ver o log

```powershell
gcloud run services logs read pedidos --region=us-east4 --project=pizzaria-eventos --limit=30
```

## Publicar uma versão nova

Troque o `2` pelo próximo número, para saber qual versão está no ar. Só na primeira vez em cada computador, deixe o
Docker usar o login do Google:

```powershell
gcloud auth configure-docker us-east4-docker.pkg.dev
```

Depois, a cada versão:

```powershell
docker compose build pedidos
```
```powershell
docker tag pizzaria-pedidos:latest us-east4-docker.pkg.dev/pizzaria-eventos/pizzaria/pedidos:2
```
```powershell
docker push us-east4-docker.pkg.dev/pizzaria-eventos/pizzaria/pedidos:2
```
```powershell
gcloud run deploy pedidos --image=us-east4-docker.pkg.dev/pizzaria-eventos/pizzaria/pedidos:2 --region=us-east4 --project=pizzaria-eventos --service-account=pedidos@pizzaria-eventos.iam.gserviceaccount.com --set-secrets=ConnectionStrings__Pedidos=pedidos-banco:4 --no-allow-unauthenticated --max-instances=1 --memory=512Mi --cpu=1
```

Cada imagem ocupa cerca de 115 MB, e a cota gratuita é de 0,5 GB. Apague as antigas.

## Trocar o endereço do banco

1. No Neon, em **Connect**, escolha o banco `pedidos`, desligue **Connection pooling** e use o formato **.NET**.
2. Crie uma versão nova do segredo `pedidos-banco` pela tela, **sem as aspas** que o Neon mostra em volta do endereço.
3. Publique de novo, trocando o `4` de `pedidos-banco:4` pelo número da versão nova.

O endereço nunca vai para um arquivo do projeto nem para o Git.

## Desligar tudo

Os comandos abaixo apagam de vez e pedem confirmação. Para só parar de usar, não é preciso fazer nada: sem acessos, o
Cloud Run e o Neon desligam sozinhos.

```powershell
gcloud run services delete pedidos --region=us-east4 --project=pizzaria-eventos
```
```powershell
gcloud artifacts repositories delete pizzaria --location=us-east4 --project=pizzaria-eventos
```
```powershell
gcloud secrets delete pedidos-banco --project=pizzaria-eventos
```
```powershell
gcloud iam service-accounts delete pedidos@pizzaria-eventos.iam.gserviceaccount.com --project=pizzaria-eventos
```

O banco é apagado na tela do Neon, nas configurações do projeto.
