// Global State
const state = {
    clients: [],
    accounts: [],
    transactions: []
};

// Global Helper: Navigation
const contentArea = document.getElementById('contentArea');
const pageTitle = document.getElementById('pageTitle');
const navItems = document.querySelectorAll('.nav-item');

const templates = {
    clients: document.getElementById('clients-view-template'),
    accounts: document.getElementById('accounts-view-template'),
    transactions: document.getElementById('transactions-view-template')
};

function navigateTo(viewName) {
    // Update Active Nav
    navItems.forEach(item => {
        if (item.dataset.view === viewName) {
            item.classList.add('active');
        } else {
            item.classList.remove('active');
        }
    });

    // Update Title
    const titles = {
        clients: 'Gerenciamento de Clientes',
        accounts: 'Gerenciamento de Contas',
        transactions: 'Transações Financeiras'
    };
    pageTitle.textContent = titles[viewName];

    // Render View
    contentArea.innerHTML = '';
    const clone = templates[viewName].content.cloneNode(true);
    contentArea.appendChild(clone);

    // Initialize View Specific Logic
    // These functions are defined in other script files
    if (viewName === 'clients' && typeof initClientsView === 'function') initClientsView();
    if (viewName === 'accounts' && typeof initAccountsView === 'function') initAccountsView();
    if (viewName === 'transactions' && typeof initTransactionsView === 'function') initTransactionsView();
}

// Initialization
document.addEventListener('DOMContentLoaded', () => {
    // Load initial view
    navigateTo('clients');

    // Navigation Event Listeners
    navItems.forEach(item => {
        item.addEventListener('click', (e) => {
            e.preventDefault();
            const view = item.dataset.view;
            navigateTo(view);
        });
    });
});

// Global Modal Utilities
function showAlert(message, title = 'Aviso') {
    const modal = document.getElementById('globalMessageModal');
    const titleEl = document.getElementById('globalModalTitle');
    const msgEl = document.getElementById('globalModalMessage');
    const btnOk = document.getElementById('btnGlobalOk');
    const btnCancel = document.getElementById('btnGlobalCancel');

    if (!modal) {
        alert(message); // Fallback
        return;
    }

    titleEl.textContent = title;
    msgEl.textContent = message;

    // Setup for Alert: Only OK button
    btnOk.style.display = 'block';
    btnCancel.style.display = 'none';

    modal.classList.remove('hidden');

    return new Promise((resolve) => {
        const close = () => {
            modal.classList.add('hidden');
            resolve();
            cleanup();
        };

        const cleanup = () => {
            btnOk.removeEventListener('click', close);
        };

        btnOk.addEventListener('click', close, { once: true });
    });
}

function showConfirm(message, title = 'Confirmação') {
    const modal = document.getElementById('globalMessageModal');
    const titleEl = document.getElementById('globalModalTitle');
    const msgEl = document.getElementById('globalModalMessage');
    const btnOk = document.getElementById('btnGlobalOk');
    const btnCancel = document.getElementById('btnGlobalCancel');

    if (!modal) {
        return confirm(message); // Fallback
    }

    titleEl.textContent = title;
    msgEl.textContent = message;

    // Setup for Confirm: OK and Cancel
    btnOk.style.display = 'block';
    btnCancel.style.display = 'block';
    btnCancel.style.backgroundColor = '#dc3545'; // Danger color

    modal.classList.remove('hidden');

    return new Promise((resolve) => {
        const handleOk = () => {
            modal.classList.add('hidden');
            cleanup();
            resolve(true);
        };

        const handleCancel = () => {
            modal.classList.add('hidden');
            cleanup();
            resolve(false);
        };

        const cleanup = () => {
            btnOk.removeEventListener('click', handleOk);
            btnCancel.removeEventListener('click', handleCancel);
        };

        btnOk.onclick = handleOk;
        btnCancel.onclick = handleCancel;
    });
}
