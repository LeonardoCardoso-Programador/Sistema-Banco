// --- Accounts View Logic ---
function initAccountsView() {
    renderAccountsTable();
    populateClientSelect();

    const btnCreateAccount = document.getElementById('btnCreateAccount');
    const modal = document.getElementById('createAccountModal');
    const closeModal = modal.querySelector('.close-modal');
    const form = document.getElementById('createAccountForm');

    btnCreateAccount.onclick = () => {
        populateClientSelect(); // Refresh clients in case they changed
        modal.classList.remove('hidden');
    };

    closeModal.onclick = () => modal.classList.add('hidden');

    window.onclick = (event) => {
        if (event.target == modal) {
            modal.classList.add('hidden');
        }
    };

    form.onsubmit = async (e) => {
        e.preventDefault();
        const formData = new FormData(form);
        const clientId = parseInt(formData.get('clientId'));

        if (!clientId || isNaN(clientId)) {
            await showAlert('Por favor, selecione um cliente válido.');
            return;
        }

        // Payload matches inferred C# DTO
        const newAccountPayload = {
            clienteId: clientId,
            tipoConta: formData.get('type'), // Backend expects String ("Corrente", "Poupanca")
            saldo: parseFloat(formData.get('initialBalance')),
            numeroConta: Math.floor(100000 + Math.random() * 900000).toString() // Generate random 6-digit number
        };

        try {
            const response = await fetch('https://localhost:7060/Conta', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(newAccountPayload)
            });

            if (!response.ok) {
                const errorText = await response.text(); // Get server error if available
                throw new Error('Erro ao criar conta: ' + errorText);
            }

            const contaCriada = await response.json();

            // Add to local state
            state.accounts.push({
                id: contaCriada.contaId !== undefined ? contaCriada.contaId : contaCriada.id,
                clientId: contaCriada.clienteId,
                number: contaCriada.numeroConta,
                type: contaCriada.tipoConta || contaCriada.type,
                balance: contaCriada.saldo !== undefined ? contaCriada.saldo : 0
            });

            // Log initial deposit if applicable (Client-side log only for now, unless API handles transactions automatically)
            // Assuming API doesn't auto-create transaction history accessible here yet.
            if ((contaCriada.saldo || 0) > 0) {
                state.transactions.push({
                    id: Date.now(),
                    accountId: contaCriada.contaId,
                    type: 'deposit',
                    amount: contaCriada.saldo,
                    date: new Date().toLocaleString()
                });
            }

            renderAccountsTable();
            modal.classList.add('hidden');
            form.reset();
            await showAlert('Conta criada com sucesso!');
            window.location.reload();
        } catch (err) {
            await showAlert(err.message);
            console.error(err);
        }
    };

    // Load accounts from API
    loadAccountsFromApi();

    // Ensure clients are loaded for the select dropdown
    if (state.clients.length === 0 && typeof loadClientsFromApi === 'function') {
        // We call the function from clients.js to populate global state
        loadClientsFromApi().then(() => {
            populateClientSelect(); // Refresh select after load
        });
    }
}

async function loadAccountsFromApi() {
    try {
        const response = await fetch('https://localhost:7060/Conta');
        if (!response.ok) throw new Error('Erro ao carregar contas');

        const contas = await response.json();

        // Map API response to local state structure
        state.accounts = contas.map(c => ({
            id: c.contaId,
            clientId: c.clienteId,
            number: c.numeroConta,
            type: c.tipoConta,
            balance: c.saldo
        }));

        renderAccountsTable();
    } catch (error) {
        console.error('Erro ao buscar contas:', error);
    }
}

function populateClientSelect() {
    const select = document.getElementById('clientSelect');
    if (!select) return;

    select.innerHTML = '<option value="">Selecione...</option>';
    if (state.clients && state.clients.length > 0) {
        state.clients.forEach(client => {
            const option = document.createElement('option');
            option.value = client.id;
            option.textContent = `${client.name} (NIF: ${client.nif})`;
            select.appendChild(option);
        });
    } else {
        // Fallback if clients aren't loaded yet? 
        // Ideally they are loaded by main.js or previous nav.
        // We could trigger loadClientsFromApi() here if needed, but keeping it simple.
    }
}

function renderAccountsTable() {
    const tbody = document.getElementById('accountsTableBody');
    if (!tbody) return;

    tbody.innerHTML = '';

    state.accounts.forEach(account => {
        const client = state.clients.find(c => c.id === account.clientId);
        const clientName = client ? client.name : 'Desconhecido (ID: ' + account.clientId + ')';

        const tr = document.createElement('tr');
        tr.innerHTML = `
            <td>#${account.id}</td>
            <td>${account.number || 'N/A'}</td>
            <td>${clientName}</td>
            <td>${account.type === 'Corrente' ? 'Conta Corrente' : 'Conta Poupança'}</td>
            <td style="color: ${account.balance >= 0 ? 'green' : 'red'}">R$ ${account.balance.toFixed(2)}</td>
            <td>
                <button class="btn-primary btn-view-statement" data-id="${account.id}" style="padding: 5px 10px; font-size: 12px; margin-right: 5px;">Ver Extrato</button>
                <button class="btn-primary btn-delete-account" data-id="${account.id}" style="padding: 5px 10px; font-size: 12px; background-color: #dc3545;">Excluir</button>
            </td>
        `;
        tbody.appendChild(tr);
    });

    // Attach event listeners regarding View Statement
    const viewButtons = tbody.querySelectorAll('.btn-view-statement');
    viewButtons.forEach(btn => {
        btn.addEventListener('click', () => {
            if (window.viewAccountStatement) {
                window.viewAccountStatement(btn.dataset.id);
            } else {
                console.error('Função viewAccountStatement não encontrada.');
                alert('Erro: Funcionalidade de extrato indisponível no momento.');
            }
        });
    });

    // Attach event listeners regarding Deletion
    const deleteButtons = tbody.querySelectorAll('.btn-delete-account');
    deleteButtons.forEach(btn => {
        btn.addEventListener('click', () => {
            deleteAccount(btn.dataset.id);
        });
    });

    if (state.accounts.length === 0) {
        tbody.innerHTML = '<tr><td colspan="5" style="text-align:center;">Nenhuma conta cadastrada.</td></tr>';
    }
}

async function deleteAccount(id) {
    if (!await showConfirm('Tem certeza que deseja excluir esta conta?')) return;

    try {
        const response = await fetch(`https://localhost:7060/Conta/${id}`, {
            method: 'DELETE'
        });

        if (!response.ok) throw new Error('Erro ao excluir conta');

        // Update local state
        state.accounts = state.accounts.filter(a => a.id != id);
        renderAccountsTable();
        await showAlert('Conta excluída com sucesso!');
    } catch (err) {
        await showAlert(err.message);
        console.error(err);
    }
}
