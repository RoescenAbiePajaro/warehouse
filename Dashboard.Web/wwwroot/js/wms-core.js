// Dashboard.Web/wwwroot/js/wms-core.js

let inventory = JSON.parse(localStorage.getItem('wms_inventory')) || [];
let transactions = JSON.parse(localStorage.getItem('wms_transactions')) || [];
let reservations = JSON.parse(localStorage.getItem('wms_reservations')) || [];
let stockLog = JSON.parse(localStorage.getItem('wms_stockLog')) || [];
let itemCounter = parseInt(localStorage.getItem('wms_itemCounter')) || 1;
let transactionCounter = parseInt(localStorage.getItem('wms_transactionCounter')) || 1;
let reservationCounter = parseInt(localStorage.getItem('wms_reservationCounter')) || 1;
let currentEditingItem = null;
let currentTransactionId = null;
let currentReservationId = null;

// Initialize
document.addEventListener('DOMContentLoaded', function () {
    loadDashboard();
    setupNavigation();
    setupFilters();
    setDefaultDate();
    updateClock();
    setInterval(updateClock, 1000);
});

// Clock Function
function updateClock() {
    const now = new Date();
    const timeElement = document.getElementById('currentTime');
    const dateElement = document.getElementById('currentDate');

    if (timeElement) {
        const hours = String(now.getHours()).padStart(2, '0');
        const minutes = String(now.getMinutes()).padStart(2, '0');
        const seconds = String(now.getSeconds()).padStart(2, '0');
        timeElement.textContent = `${hours}:${minutes}:${seconds}`;
    }

    if (dateElement) {
        const options = { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' };
        dateElement.textContent = now.toLocaleDateString('en-US', options);
    }
}

// Navigation - DISABLED for ASP.NET Core routing
function setupNavigation() {
    // SPA navigation disabled - using standard ASP.NET Core routing
    // document.querySelectorAll('.nav-link').forEach(link => {
    //     link.addEventListener('click', function (e) {
    //         e.preventDefault();
    //         const page = this.dataset.page;
    //         navigateTo(page);
    //     });
    // });
}

function navigateTo(page) {
    document.querySelectorAll('.nav-link').forEach(link => {
        link.classList.remove('active');
    });
    document.querySelector(`[data-page="${page}"]`).classList.add('active');

    document.querySelectorAll('.page').forEach(p => {
        p.classList.add('hidden');
    });
    document.getElementById(`${page}-page`).classList.remove('hidden');

    switch (page) {
        case 'dashboard':
            loadDashboard();
            break;
        case 'inventory':
            loadInventory();
            break;
        case 'borrow':
            loadBorrowTransactions();
            break;
        case 'reservations':
            loadReservations();
            break;
        case 'transactions':
            loadAllTransactions();
            break;
        case 'stock-log':
            loadStockLog();
            break;
        case 'archive':
            loadArchive();
            break;
        case 'reports':
            loadReports();
            break;
    }
}

// Utility Functions
function generateId(prefix) {
    return `${prefix}-${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;
}

function formatDate(dateString) {
    if (!dateString) return '-';
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: 'numeric' });
}

function formatDateTime(dateString) {
    if (!dateString) return '-';
    const date = new Date(dateString);
    return date.toLocaleString('en-US', {
        year: 'numeric',
        month: 'short',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    });
}

function getItemStatus(item) {
    if (item.status === 'archived') return 'archived';
    if (item.availableQty <= 0) return 'out of stock';
    if (item.availableQty <= item.minStock) return 'low stock';
    return 'available';
}

function getItemStatusBadge(item) {
    const status = item.status;
    if (status === 'archived') return '<span class="badge badge-secondary">Archived</span>';
    if (item.availableQty <= 0) return '<span class="badge badge-danger">Out of Stock</span>';
    if (item.availableQty <= item.minStock) return '<span class="badge badge-warning">Low Stock</span>';
    return '<span class="badge badge-success">Available</span>';
}

function getTransactionStatus(transaction) {
    if (transaction.status === 'returned') return 'returned';
    if (isOverdue(transaction)) return 'overdue';
    return 'released';
}

function isOverdue(transaction) {
    if (transaction.status === 'returned') return false;
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const expectedDate = new Date(transaction.expectedReturnDate);
    expectedDate.setHours(0, 0, 0, 0);
    return today > expectedDate;
}

function getStatusBadge(transaction) {
    const status = getTransactionStatus(transaction);
    switch (status) {
        case 'returned':
            return '<span class="badge badge-success">Returned</span>';
        case 'overdue':
            return '<span class="badge badge-danger">Overdue</span>';
        case 'released':
            return '<span class="badge badge-info">Released</span>';
        default:
            return '<span class="badge badge-secondary">Unknown</span>';
    }
}

function getActionBadgeClass(action) {
    switch (action.toLowerCase()) {
        case 'added':
            return 'success';
        case 'borrowed':
            return 'info';
        case 'returned':
            return 'success';
        case 'adjusted':
            return 'warning';
        case 'archived':
            return 'secondary';
        default:
            return 'secondary';
    }
}

function addStockLog(item, action, quantityChange, previousStock, newStock, reference) {
    stockLog.push({
        date: new Date().toISOString(),
        itemId: item.id,
        itemCode: item.code,
        itemName: item.name,
        action: action,
        quantityChange: quantityChange,
        previousStock: previousStock,
        newStock: newStock,
        reference: reference
    });
}

// Modal Functions
function openModal(modalId) {
    document.getElementById(modalId).classList.add('active');
}

function closeModal(modalId) {
    document.getElementById(modalId).classList.remove('active');
}

// Toast Notifications
function showToast(message, type = 'info') {
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    toast.innerHTML = `
        <div class="toast-message">${message}</div>
        <button class="toast-close" onclick="this.parentElement.remove()">&times;</button>
    `;
    document.getElementById('toastContainer').appendChild(toast);

    setTimeout(() => {
        toast.remove();
    }, 5000);
}

// Data Persistence
function saveData() {
    localStorage.setItem('wms_inventory', JSON.stringify(inventory));
    localStorage.setItem('wms_transactions', JSON.stringify(transactions));
    localStorage.setItem('wms_reservations', JSON.stringify(reservations));
    localStorage.setItem('wms_stockLog', JSON.stringify(stockLog));
}

// Filters Setup
function setupFilters() {
    document.getElementById('inventorySearch')?.addEventListener('input', filterInventory);
    document.getElementById('categoryFilter')?.addEventListener('change', filterInventory);
    document.getElementById('statusFilter')?.addEventListener('change', filterInventory);

    document.getElementById('borrowSearch')?.addEventListener('input', filterBorrowTransactions);
    document.getElementById('borrowStatusFilter')?.addEventListener('change', filterBorrowTransactions);

    document.getElementById('transactionSearch')?.addEventListener('input', filterAllTransactions);
    document.getElementById('startDateFilter')?.addEventListener('change', filterAllTransactions);
    document.getElementById('endDateFilter')?.addEventListener('change', filterAllTransactions);
    document.getElementById('transactionStatusFilter')?.addEventListener('change', filterAllTransactions);

    document.getElementById('stockLogSearch')?.addEventListener('input', filterStockLog);
    document.getElementById('actionFilter')?.addEventListener('change', filterStockLog);
    document.getElementById('logStartDate')?.addEventListener('change', filterStockLog);
    document.getElementById('logEndDate')?.addEventListener('change', filterStockLog);

    document.getElementById('reservationSearch')?.addEventListener('input', filterReservations);
    document.getElementById('reservationStatusFilter')?.addEventListener('change', filterReservations);
}

function setDefaultDate() {
    const today = new Date().toISOString().split('T')[0];
    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 1);
    const tomorrowStr = tomorrow.toISOString().split('T')[0];

    if (document.getElementById('expectedReturnDate')) {
        document.getElementById('expectedReturnDate').min = tomorrowStr;
    }
}

// Close modal when clicking outside
window.addEventListener('click', function (e) {
    if (e.target.classList.contains('modal')) {
        e.target.classList.remove('active');
    }
});