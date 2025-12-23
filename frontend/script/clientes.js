// --- Clients View Logic ---
function initClientsView() {
    renderClientsTable();

    const btnAddClient = document.getElementById('btnAddClient');
    const modal = document.getElementById('addClientModal');
    const closeModal = modal.querySelector('.close-modal');
    const form = document.getElementById('addClientForm');
    const modalTitle = modal.querySelector('h3');

    // "Novo Cliente" - Reset form specifically for creation
    btnAddClient.onclick = () => {
        form.reset();
        form.elements['id'].value = ''; // Ensure ID is empty
        modalTitle.textContent = 'Adicionar Novo Cliente';
        modal.classList.remove('hidden');
    };

    closeModal.onclick = () => modal.classList.add('hidden');

    // Close modal on outside click
    window.onclick = (event) => {
        if (event.target == modal) {
            modal.classList.add('hidden');
        }
    };

    form.onsubmit = async (e) => {
        e.preventDefault();
        const formData = new FormData(form);
        const clientId = formData.get('id');

        const clientData = {
            clienteId: clientId ? parseInt(clientId) : 0, // 0 for new, ID for update
            nome: formData.get('name'),
            nif: formData.get('nif'),
            email: formData.get('email'),
            telefone: formData.get('phone')
        };

        const isEdit = !!clientId;
        const url = isEdit
            ? `https://localhost:7060/clientes/${clientId}`
            : 'https://localhost:7060/clientes';

        const method = isEdit ? 'PUT' : 'POST';

        try {
            const response = await fetch(url, {
                method: method,
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(clientData)
            });

            if (!response.ok) throw new Error(`Erro ao ${isEdit ? 'atualizar' : 'adicionar'} cliente`);

            if (isEdit) {
                // Update local state
                const index = state.clients.findIndex(c => c.id == clientId);
                if (index !== -1) {
                    state.clients[index] = {
                        id: clientData.clienteId,
                        name: clientData.nome,
                        nif: clientData.nif,
                        email: clientData.email,
                        phone: clientData.telefone
                    };
                }
                await showAlert('Cliente atualizado com sucesso!');
            } else {
                // Add new to local state
                const clienteCriado = await response.json();
                state.clients.push({
                    id: clienteCriado.clienteId,
                    name: clienteCriado.nome,
                    nif: clienteCriado.nif,
                    email: clienteCriado.email,
                    phone: clienteCriado.telefone
                });
                await showAlert('Cliente adicionado com sucesso!');
            }

            renderClientsTable();
            form.reset();
            modal.classList.add('hidden');
        } catch (err) {
            await showAlert(err.message);
            console.error(err);
        }
    };

    // Carrega clientes da API na inicialização
    if (state.clients.length === 0) {
        loadClientsFromApi();
    }
}


async function loadClientsFromApi() {
    try {
        const response = await fetch('https://localhost:7060/clientes'); // seu endpoint GET
        if (!response.ok) throw new Error('Erro ao carregar clientes');

        const clients = await response.json();
        console.log('Clientes carregados:', clients); // Debugging

        state.clients = clients.map(c => ({
            id: c.clienteId || c.ClienteId || c.id,
            name: c.nome || c.Nome,
            nif: c.nif || c.Nif,
            email: c.email || c.Email,
            phone: c.telefone || c.Telefone
        }));

        renderClientsTable();
    } catch (error) {
        console.error('Erro ao buscar clientes:', error);
    }
}


function renderClientsTable() {
    const tbody = document.getElementById('clientsTableBody');
    if (!tbody) return;

    tbody.innerHTML = '';

    state.clients.forEach(client => {
        const tr = document.createElement('tr');
        // Make row clickable
        tr.style.cursor = 'pointer';
        tr.onclick = (e) => {
            // Prevent triggering if clicked on button inside
            if (e.target.tagName === 'BUTTON') return;
            showClientDetails(client.id);
        };

        tr.innerHTML = `
            <td>${client.name}</td>
            <td>${client.nif}</td>
            <td>${client.email}</td>
            <td>${client.phone}</td>
            <td>
                <button class="btn-primary btn-edit" data-id="${client.id}" style="padding: 5px 10px; font-size: 12px; margin-right: 5px;">Editar</button>
                <button class="btn-primary btn-delete" data-id="${client.id}" style="padding: 5px 10px; font-size: 12px; background-color: #dc3545;">Excluir</button>
            </td>
        `;
        tbody.appendChild(tr);
    });

    // Attach event listeners to all edit buttons
    const editButtons = tbody.querySelectorAll('.btn-edit');
    editButtons.forEach(btn => {
        btn.addEventListener('click', (e) => {
            e.stopPropagation(); // Stop row click
            const id = btn.dataset.id;
            const client = state.clients.find(c => c.id == id);
            if (client) {
                openEditModal(client);
            }
        });
    });

    // Attach event listeners to all delete buttons
    const deleteButtons = tbody.querySelectorAll('.btn-delete');
    deleteButtons.forEach(btn => {
        btn.addEventListener('click', (e) => {
            e.stopPropagation(); // Stop row click
            const id = btn.dataset.id;
            deleteClient(id);
        });
    });

    if (state.clients.length === 0) {
        tbody.innerHTML = '<tr><td colspan="5" style="text-align:center;">Nenhum cliente cadastrado.</td></tr>';
    }
}

async function showClientDetails(clientId) {
    const client = state.clients.find(c => c.id == clientId);
    if (!client) return;

    // Use Main Content Area to render Details Template
    const contentArea = document.getElementById('contentArea');
    const template = document.getElementById('client-details-template');
    const clone = template.content.cloneNode(true);

    contentArea.innerHTML = '';
    contentArea.appendChild(clone);

    // Populate Info
    document.getElementById('detailName').textContent = client.name;
    document.getElementById('detailNif').textContent = client.nif;
    document.getElementById('detailEmail').textContent = client.email;
    document.getElementById('detailPhone').textContent = client.phone;

    // Back Button
    document.getElementById('btnBackToClients').onclick = () => {
        navigateTo('clients'); // Re-uses main navigation to go back to list
    };

    // Fetch and Render Accounts
    const accountsBody = document.getElementById('clientAccountsTableBody');
    accountsBody.innerHTML = '<tr><td colspan="5" style="text-align:center;">Carregando contas...</td></tr>';

    try {
        // Fetching accounts from Conta controller
        const response = await fetch(`https://localhost:7060/Conta/${clientId}/contaCliente`);

        let clientAccounts = [];
        if (response.status === 204) {
            clientAccounts = [];
        } else if (!response.ok) {
            throw new Error(`Erro ao buscar contas: ${response.status} ${response.statusText}`);
        } else {
            clientAccounts = await response.json();
        }

        accountsBody.innerHTML = '';

        if (!clientAccounts || clientAccounts.length === 0) {
            accountsBody.innerHTML = '<tr><td colspan="5" style="text-align:center;">Este cliente não possui contas.</td></tr>';
        } else {
            clientAccounts.forEach(acc => {
                const tr = document.createElement('tr');

                // Map fields based on what API likely returns (Account DTO)
                // Adjusting to match probable DTO: id/contaId, numeroConta, tipoConta, saldo
                const accId = acc.contaId || acc.id;
                const accNum = acc.numeroConta || acc.number || 'N/A';
                const accType = acc.tipoConta || acc.type || 'Desconhecido';
                const accBal = acc.saldo !== undefined ? acc.saldo : acc.balance;

                tr.innerHTML = `
                    <td>#${accId}</td>
                    <td>${accNum}</td>
                    <td>${accType}</td>
                    <td style="color: ${accBal >= 0 ? 'green' : 'red'}">R$ ${parseFloat(accBal).toFixed(2)}</td>
                    <td>
                        <button class="btn-primary btn-view-statement" data-id="${accId}" style="padding: 5px 10px; font-size: 12px; margin-right: 5px;">Extrato</button>
                        <button class="btn-primary btn-delete-account-details" data-id="${accId}" style="padding: 5px 10px; font-size: 12px; background-color: #dc3545;">Excluir</button>
                    </td>
                `;
                accountsBody.appendChild(tr);
            });

            // Re-attach statement listener
            const stmtButtons = accountsBody.querySelectorAll('.btn-view-statement');
            stmtButtons.forEach(btn => {
                btn.addEventListener('click', () => {
                    if (window.viewAccountStatement) {
                        window.viewAccountStatement(btn.dataset.id);
                    } else {
                        console.error('Função viewAccountStatement não encontrada.');
                        alert('Erro: Funcionalidade de extrato indisponível no momento.');
                    }
                });
            });

            // Attach delete listener
            const deleteButtons = accountsBody.querySelectorAll('.btn-delete-account-details');
            deleteButtons.forEach(btn => {
                btn.addEventListener('click', async () => {
                    const id = btn.dataset.id;
                    if (!await showConfirm('Tem certeza que deseja excluir esta conta?', 'Excluir Conta')) return;

                    try {
                        const response = await fetch(`https://localhost:7060/Conta/${id}`, {
                            method: 'DELETE'
                        });

                        if (!response.ok) throw new Error('Erro ao excluir conta');

                        await showAlert('Conta excluída com sucesso!');
                        // Refresh the view
                        showClientDetails(clientId);
                    } catch (err) {
                        await showAlert(err.message);
                        console.error(err);
                    }
                });
            });
        }

    } catch (err) {
        console.error(err);
        accountsBody.innerHTML = `<tr><td colspan="5" style="text-align:center; color:red;">Erro ao carregar contas: ${err.message}</td></tr>`;
    }
}

function openEditModal(client) {
    const modal = document.getElementById('addClientModal');
    const form = document.getElementById('addClientForm');
    const modalTitle = modal.querySelector('h3');

    modalTitle.textContent = 'Editar Cliente';

    // Pre-fill form
    form.elements['id'].value = client.id;
    form.elements['name'].value = client.name;
    form.elements['nif'].value = client.nif;
    form.elements['email'].value = client.email;
    form.elements['phone'].value = client.phone;

    modal.classList.remove('hidden');
}

async function deleteClient(id) {
    if (!await showConfirm('Tem certeza que deseja excluir este cliente?', 'Excluir Cliente')) return;

    try {
        const response = await fetch(`https://localhost:7060/clientes/${id}`, {
            method: 'DELETE'
        });

        if (!response.ok) throw new Error('Erro ao excluir cliente');

        // Update local state
        state.clients = state.clients.filter(c => c.id != id);
        renderClientsTable();
        await showAlert('Cliente excluído com sucesso!');
    } catch (err) {
        await showAlert(err.message);
        console.error(err);
    }
}
