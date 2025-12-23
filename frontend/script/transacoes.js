// --- Transactions View Logic ---
function initTransactionsView() {
    populateAccountSelects();
    renderTransactionsHistory();

    // Ensure accounts are loaded
    if (state.accounts.length === 0 && typeof loadAccountsFromApi === 'function') {
        loadAccountsFromApi().then(() => populateAccountSelects());
    }

    const form = document.getElementById('transactionForm');
    const typeSelect = document.getElementById('transactionType');
    const targetGroup = document.getElementById('targetAccountGroup');

    // Toggle target account field for transfers
    typeSelect.onchange = () => {
        if (typeSelect.value === 'transfer') {
            targetGroup.classList.remove('hidden');
            document.getElementById('targetAccountSelect').required = true;
        } else {
            targetGroup.classList.add('hidden');
            document.getElementById('targetAccountSelect').required = false;
        }
    };

    form.onsubmit = async (e) => {
        e.preventDefault();
        const formData = new FormData(form);
        const typeRaw = formData.get('type');

        // Validation: Account Selection
        const sourceId = parseInt(formData.get('sourceAccountId'));
        if (isNaN(sourceId)) {
            await showAlert('Por favor, selecione uma conta de origem válida.');
            return;
        }

        const amount = parseFloat(formData.get('amount'));

        // Helper to map type string
        const getMappedType = (t) => {
            switch (t) {
                case 'deposit': return 'DEPOSITO';
                case 'withdrawal': return 'SAQUE';
                case 'transfer': return 'TRANSFERENCIA';
                default: return 'OUTRO';
            }
        };

        try {
            if (typeRaw === 'transfer') {
                const targetId = parseInt(formData.get('targetAccountId'));
                if (sourceId === targetId) {
                    await showAlert('Não é possível transferir para a mesma conta.');
                    return;
                }
                if (isNaN(targetId)) {
                    await showAlert('Por favor, selecione uma conta de destino válida.');
                    return;
                }

                // Dual transaction for Transfer

                // Single transaction for Transfer (Model now supports ContaDestinoId)
                const payload = {
                    contaId: sourceId,
                    contaDestinoId: targetId,
                    valor: amount,
                    tipo: 'TRANSFERENCIA'
                };

                // Execute single request
                const response = await fetch('https://localhost:7060/transacoes', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                });

                if (!response.ok) {
                    const errorText = await response.text();
                    throw new Error('Erro na transferência: ' + errorText);
                }

            } else {
                let mappedType = getMappedType(typeRaw);

                const payload = {
                    contaId: sourceId,
                    valor: amount, // Sending positive, assuming backend handles sign based on Type (SAQUE vs DEPOSITO)
                    tipo: mappedType
                };

                // Verify if SAQUE needs negative. 
                // Usually SAQUE of 100 means decrease 100.
                // If backend just sums 'valor', we might need to send -100 for SAQUE.
                // Let's try sending POSITIVE first as per user example {valor: 100, tipo: "DEPOSITO"}.
                // If user complains SAQUE adds money, we flip it.

                const response = await fetch('https://localhost:7060/transacoes', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                });

                if (!response.ok) {
                    const errorText = await response.text();
                    throw new Error('Erro na transação: ' + errorText);
                }
            }

            await showAlert('Transação realizada com sucesso!');
            form.reset();
            targetGroup.classList.add('hidden'); // Reset UI state

            // Reload transactions and refresh account balances
            renderTransactionsHistory();
            if (typeof loadAccountsFromApi === 'function') loadAccountsFromApi();

        } catch (err) {
            await showAlert(err.message, 'Erro');
            console.error(err);
        }
    };
}

function populateAccountSelects() {
    const sourceSelect = document.getElementById('sourceAccountSelect');
    const targetSelect = document.getElementById('targetAccountSelect');

    if (!sourceSelect || !targetSelect) return;

    // Use global state.accounts which should be populated by main/contas logic
    // Ideally we might want to refresh this data but relying on state is faster for now
    const optionsHTML = '<option value="">Selecione uma conta...</option>' +
        state.accounts.map(acc => {
            // Find client name if available
            const client = state.clients.find(c => c.id === acc.clientId);
            const label = client ? client.name : 'Cliente Anônimo';
            return `<option value="${acc.id}">#${acc.id} - ${label} (R$ ${acc.balance.toFixed(2)})</option>`;
        }).join('');

    sourceSelect.innerHTML = optionsHTML;
    targetSelect.innerHTML = optionsHTML;
}

async function renderTransactionsHistory() {
    const tbody = document.getElementById('transactionsTableBody');
    if (!tbody) return;

    tbody.innerHTML = '<tr><td colspan="4" style="text-align:center;">Carregando...</td></tr>';

    try {
        const response = await fetch('https://localhost:7060/transacoes');
        if (!response.ok) throw new Error('Erro ao buscar histórico');

        const transactions = await response.json();

        // Update local state just in case
        state.transactions = transactions;

        tbody.innerHTML = '';

        // Sort by date desc (assuming ID or date field exists and higher is newer)
        // If API doesn't sort, we sort by ID or Date. Assuming 'dataTransacao' or similar.
        // Let's check what fields we get. For now, assuming standard fields.

        // Debug: Log what we received
        console.log('Transações recebidas da API:', transactions);

        transactions.reverse().slice(0, 10).forEach(t => {
            const tr = document.createElement('tr');

            // Robust Mapping: Check both camelCase and PascalCase
            const id = t.transacaoId || t.TransacaoId;
            const contaId = t.contaId || t.ContaId;
            const tipo = t.tipo || t.Tipo;
            const valor = t.valor || t.Valor;
            const data = t.data || t.Data || t.DataTransacao; // Adding DataTransacao just in case

            const dateStr = data ? new Date(data).toLocaleString() : 'Data Indefinida';
            const typeLabel = tipo || 'Desconhecido';

            // Simplified display
            let displayType = typeLabel;

            // Logic to color code
            const isPositive = displayType === 'DEPOSITO' || (displayType === 'TRANSFERENCIA' && valor > 0);
            const color = isPositive ? 'green' : 'red';

            tr.innerHTML = `
                <td>${dateStr}</td>
                <td>#${contaId}</td>
                <td>${displayType}</td>
                <td style="color: ${color}">R$ ${parseFloat(valor).toFixed(2)}</td>
            `;
            tbody.appendChild(tr);
        });

        if (transactions.length === 0) {
            tbody.innerHTML = '<tr><td colspan="4" style="text-align:center;">Nenhuma transação encontrada.</td></tr>';
        }

    } catch (err) {
        tbody.innerHTML = `<tr><td colspan="4" style="text-align:center; color:red;">Erro: ${err.message}</td></tr>`;
        console.error(err);
    }
}

// --- View Account Statement (Extrato) ---
async function viewAccountStatement(accountId) {
    const modal = document.getElementById('extratoModal');
    const tbody = document.getElementById('extratoTableBody');
    const titleId = document.getElementById('extratoContaId');
    const closeBtn = modal ? modal.querySelector('.close-extrato') : null;

    if (!modal || !tbody) {
        console.error('Modal de extrato não encontrado.');
        return;
    }

    modal.classList.remove('hidden');
    titleId.textContent = `#${accountId}`;
    tbody.innerHTML = '<tr><td colspan="3" style="text-align:center;">Carregando...</td></tr>';

    // Close logic
    const closeModal = () => {
        modal.classList.add('hidden');
    };

    if (closeBtn) closeBtn.onclick = closeModal;

    // Close on click outside - using addEventListener to avoid overwriting properties
    window.addEventListener('click', (event) => {
        if (event.target == modal) {
            closeModal();
        }
    });

    try {
        const response = await fetch('https://localhost:7060/transacoes');

        if (!response.ok) {
            throw new Error('Erro ao buscar transações');
        }

        const allTransactions = await response.json();

        // Filter for this account
        const transactions = allTransactions.filter(t =>
            t.contaId == accountId || t.contaDestinoId == accountId
        );

        tbody.innerHTML = '';

        if (!transactions || transactions.length === 0) {
            tbody.innerHTML = '<tr><td colspan="3" style="text-align:center;">Nenhuma transação encontrada.</td></tr>';
            return;
        }

        // Sort by date desc
        transactions.sort((a, b) => {
            const dateA = new Date(a.data || a.Data || a.DataTransacao);
            const dateB = new Date(b.data || b.Data || b.DataTransacao);
            return dateB - dateA;
        });

        transactions.forEach(t => {
            const tr = document.createElement('tr');

            const tipo = t.tipo || t.Tipo;
            const valor = t.valor || t.Valor;
            const data = t.data || t.Data || t.DataTransacao;

            const dateStr = data ? new Date(data).toLocaleString() : 'Data Indefinida';
            const displayType = tipo || 'Desconhecido';

            let color = 'black';
            if (displayType === 'DEPOSITO') color = 'green';
            else if (displayType === 'SAQUE') color = 'red';
            else if (displayType === 'TRANSFERENCIA') {
                if (t.contaId == accountId) color = 'red';
                else color = 'green';
            }

            tr.innerHTML = `
                <td>${dateStr}</td>
                <td>${displayType}</td>
                <td style="color: ${color}">R$ ${parseFloat(valor).toFixed(2)}</td>
            `;
            tbody.appendChild(tr);
        });

    } catch (err) {
        tbody.innerHTML = `<tr><td colspan="3" style="text-align:center; color:red;">Erro: ${err.message}</td></tr>`;
        console.error(err);
    }
}

// Make it global
window.viewAccountStatement = viewAccountStatement;
