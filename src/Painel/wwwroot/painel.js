const situacoes = ["NaCozinha", "SaiuParaEntrega", "Entregue"];
const aviso = document.getElementById("aviso");

function criarCartao(pedido) {
    const cartao = document.createElement("li");
    cartao.textContent = `${pedido.cliente}: ${pedido.sabor}`;
    return cartao;
}

function mostrar(pedidos) {
    for (const situacao of situacoes) {
        const cartoes = pedidos
            .filter(pedido => pedido.situacao === situacao)
            .map(criarCartao);

        document.getElementById(situacao).replaceChildren(...cartoes);
    }
}

async function atualizar() {
    try {
        const resposta = await fetch("/pedidos");
        mostrar(await resposta.json());
        aviso.hidden = true;
    } catch {
        aviso.hidden = false;
    }

    setTimeout(atualizar, 1000);
}

atualizar();