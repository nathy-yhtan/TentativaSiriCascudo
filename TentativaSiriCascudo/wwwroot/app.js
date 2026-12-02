let API_BASE_URL = "https://localhost:7235";
let carrinho = [];

document.addEventListener("DOMContentLoaded", () => {
    carregarProdutos();
    carregarHistorico();
});

// GET /api/Produto (Vitrine)
async function carregarProdutos() {
    const gridContainer = document.getElementById("grid-produtos");
    try {
        const response = await fetch(`${API_BASE_URL}/api/Produto`);
        if (!response.ok) throw new Error("Erro ao consultar a API de Produtos");

        const produtos = await response.json();
        gridContainer.innerHTML = "";

        if (produtos.length === 0) {
            gridContainer.innerHTML = `<div class="col-12"><div class="alert alert-warning">Nenhum produto cadastrado no banco de dados.</div></div>`;
            return;
        }

        produtos.forEach(prod => {
            gridContainer.innerHTML += `
                <div class="col">
                    <div class="card h-100 card-custom card-produto">
                        <div class="card-body d-flex flex-column justify-content-between">
                            <div>
                                <h5 class="card-title fw-bold" style="color: var(--cor-madeira);">${prod.nome}</h5>
                                <p class="card-text preco-destaque fs-5 fw-bold mb-3">R$ ${prod.preco.toFixed(2).replace('.', ',')}</p>
                            </div>
                            <button class="btn btn-outline-coral w-100" onclick="adicionarAoCarrinho(${prod.id}, '${prod.nome}', ${prod.preco})">
                                <i class="bi bi-cart-plus me-1"></i> Adicionar
                            </button>
                        </div>
                    </div>
                </div>
            `;
        });
    } catch (err) {
        gridContainer.innerHTML = `
            <div class="col-12">
                <div class="alert alert-danger">
                    <i class="bi bi-exclamation-triangle-fill me-2"></i>
                    Não foi possível conectar à API em <strong>${API_BASE_URL}</strong>. Verifique se a aplicação C# está rodando no Visual Studio (F5).
                </div>
            </div>`;
    }
}

// CARRINHO
function adicionarAoCarrinho(id, nome, preco) {
    const itemExistente = carrinho.find(item => item.id === id);
    if (itemExistente) {
        itemExistente.qtd += 1;
    } else {
        carrinho.push({ id, nome, preco, qtd: 1 });
    }
    renderizarCarrinho();
}

function alterarQuantidade(id, delta) {
    const item = carrinho.find(item => item.id === id);
    if (item) {
        item.qtd += delta;
        if (item.qtd <= 0) {
            carrinho = carrinho.filter(i => i.id !== id);
        }
    }
    renderizarCarrinho();
}

function renderizarCarrinho() {
    const container = document.getElementById("lista-carrinho");
    const btnFinalizar = document.getElementById("btn-finalizar");
    const badgeQtd = document.getElementById("badge-carrinho-qtd");
    let total = 0;
    let totalItens = 0;

    if (carrinho.length === 0) {
        container.innerHTML = `<p class="text-center py-4 mb-0" style="color: var(--texto-suave);">Seu carrinho está vazio.</p>`;
        btnFinalizar.disabled = true;
        badgeQtd.innerText = "0 itens";
        document.getElementById("valor-total").innerText = "R$ 0,00";
        return;
    }

    container.innerHTML = "";
    carrinho.forEach(item => {
        const subtotal = item.preco * item.qtd;
        total += subtotal;
        totalItens += item.qtd;

        container.innerHTML += `
            <div class="list-group-item d-flex justify-content-between align-items-center px-0 py-2">
                <div>
                    <div class="fw-semibold">${item.nome}</div>
                    <small style="color: var(--texto-suave);">R$ ${item.preco.toFixed(2).replace('.', ',')} un.</small>
                </div>
                <div class="d-flex align-items-center">
                    <button class="btn btn-sm btn-light border px-2 py-0 me-2" onclick="alterarQuantidade(${item.id}, -1)">-</button>
                    <span class="fw-bold me-2">${item.qtd}</span>
                    <button class="btn btn-sm btn-light border px-2 py-0 me-3" onclick="alterarQuantidade(${item.id}, 1)">+</button>
                    <span class="fw-bold me-2">R$ ${subtotal.toFixed(2).replace('.', ',')}</span>
                </div>
            </div>
        `;
    });

    badgeQtd.innerText = `${totalItens} item(ns)`;
    document.getElementById("valor-total").innerText = `R$ ${total.toFixed(2).replace('.', ',')}`;
    btnFinalizar.disabled = false;
}

// POST /api/Pedidos (com envio do Token JWT)
async function finalizarPedido() {
    const tokenBruto = document.getElementById('inputToken').value.trim();
    const token = tokenBruto.replace(/^Bearer\s+/i, "");

    if (!token) {
        alert("🔒 Acesso negado: cole o token JWT no campo indicado antes de finalizar.");
        return;
    }

    const nMesa = parseInt(document.getElementById("num-mesa").value);
    if (!nMesa || nMesa <= 0) {
        alert("Por favor, informe um número de mesa válido!");
        return;
    }

    const payloadPedido = {
        dataHora: new Date().toISOString(),
        nMesa: nMesa
    };

    try {
        const response = await fetch(`${API_BASE_URL}/api/Pedidos`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify(payloadPedido)
        });

        if (response.ok) {
            alert("🎉 Pedido gravado no banco de dados com sucesso!");
            carrinho = [];
            renderizarCarrinho();
            carregarHistorico();
        } else if (response.status === 401) {
            alert("❌ Token inválido ou expirado (Erro 401). Gere um novo token no Swagger e cole novamente.");
        } else {
            const errText = await response.text();
            alert(`Falha ao registrar pedido (${response.status}): ${errText}`);
        }
    } catch (err) {
        alert(`Erro de conexão com a API: ${err.message}`);
    }
}

// GET /api/Pedidos (Histórico)
async function carregarHistorico() {
    const tabelaBody = document.getElementById("tabela-pedidos");
    try {
        const response = await fetch(`${API_BASE_URL}/api/Pedidos`);
        if (!response.ok) throw new Error("Não foi possível buscar os pedidos.");

        const pedidos = await response.json();
        tabelaBody.innerHTML = "";

        if (pedidos.length === 0) {
            tabelaBody.innerHTML = `<tr><td colspan="4" class="text-center py-4" style="color: var(--texto-suave);">Nenhum pedido registrado até o momento.</td></tr>`;
            return;
        }

        // MAIS RECENTE EM CIMA
        pedidos.sort((a, b) => (b.id || b.id_pedido || 0) - (a.id || a.id_pedido || 0));

        pedidos.forEach(ped => {
            const rawData = ped.dataHora || ped.data_pedido;
            let dataFmt = "-";
            if (rawData) {
                const dataUtc = rawData.endsWith("Z") ? rawData : rawData + "Z";
                dataFmt = new Date(dataUtc).toLocaleString('pt-BR');
            }

            tabelaBody.innerHTML += `
                <tr>
                    <td><span class="badge" style="background-color: var(--cor-madeira);">#${ped.id || ped.id_pedido || '-'}</span></td>
                    <td><span class="fw-semibold">Mesa ${ped.nMesa || ped.n_mesa_pedido || '-'}</span></td>
                    <td>${dataFmt}</td>
                    <td><span class="badge badge-oceano">Registrado</span></td>
                </tr>
            `;
        });
    } catch (err) {
        tabelaBody.innerHTML = `<tr><td colspan="4" class="text-center py-4 text-danger">Erro ao carregar histórico da API.</td></tr>`;
    }
}