// Dashboard.Web/wwwroot/js/wms-pages.js

// Dashboard Functions
function loadDashboard() {
    const activeInventory = inventory.filter(item => item.status !== 'archived');
    const activeTransactions = transactions.filter(t => !t.archived);

    // Stats
    document.getElementById('totalItems').textContent = activeInventory.length;
    document.getElementById('availableItems').textContent = activeInventory.filter(item => item.availableQty > 0).length;

    const borrowedCount = activeTransactions.filter(t => t.status === 'released').length;
    document.getElementById('borrowedItems').textContent = borrowedCount;

    const overdueCount = activeTransactions.filter(t => isOverdue(t)).length;
    document.getElementById('overdueItems').textContent = overdueCount;

    const lowStockCount = activeInventory.filter(item => item.availableQty <= item.minStock && item.availableQty > 0).length;
    document.getElementById('lowStockItems').textContent = lowStockCount;

    // Recent Transactions
    const recentTransactions = activeTransactions.slice(-5).reverse();
    const tbody = document.getElementById('recentTransactionsTable');
    if (recentTransactions.length === 0) {
        tbody.innerHTML = '<tr><td colspan="6" class="text-center text-secondary">No recent transactions</td></tr>';
    } else {
        tbody.innerHTML = recentTransactions.map(t => `
            <tr>
                <td><strong>${t.id}</strong></td>
                <td>${t.borrowerName}</td>
                <td>${t.items.length} item(s)</td>
                <td>${formatDate(t.releaseDate)}</td>
                <td>${getStatusBadge(t)}</td>
                <td>
                    <button class="btn btn-sm btn-outline" onclick="viewTransactionDetails('${t.id}')">View</button>
                </td>
            </tr>
        `).join('');
    }

    // Low Stock Items
    const lowStockItems = activeInventory.filter(item => item.availableQty <= item.minStock && item.availableQty > 0);
    const lowStockTbody = document.getElementById('lowStockTable');
    if (lowStockItems.length === 0) {
        lowStockTbody.innerHTML = '<tr><td colspan="5" class="text-center text-secondary">No low stock items</td></tr>';
    } else {
        lowStockTbody.innerHTML = lowStockItems.map(item => `
            <tr>
                <td><strong>${item.code}</strong></td>
                <td>${item.name}</td>
                <td><span class="text-warning">${item.availableQty} ${item.unit}</span></td>
                <td>${item.minStock} ${item.unit}</td>
                <td>
                    <button class="btn btn-sm btn-outline" onclick="showEditItemModal('${item.id}')">Edit</button>
                </td>
            </tr>
        `).join('');
    }
}

// Inventory Functions
function loadInventory() {
    updateCategoryFilter();
    filterInventory();
}

function filterInventory() {
    const search = document.getElementById('inventorySearch')?.value.toLowerCase() || '';
    const category = document.getElementById('categoryFilter')?.value.toLowerCase() || '';
    const status = document.getElementById('statusFilter')?.value.toLowerCase() || '';

    const filtered = inventory.filter(item => {
        const matchSearch = item.name.toLowerCase().includes(search) ||
            item.code.toLowerCase().includes(search) ||
            item.description?.toLowerCase().includes(search);
        const matchCategory = !category || item.category.toLowerCase() === category;
        const matchStatus = !status || item.status.toLowerCase() === status;
        return matchSearch && matchCategory && matchStatus;
    });

    const tbody = document.getElementById('inventoryTable');
    if (!tbody) return;

    if (filtered.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="8">
                    <div class="empty-state">
                        <svg fill="currentColor" viewBox="0 0 24 24">
                            <path d="M20 2H4c-1 0-2 .9-2 2v3.01c0 .72.43 1.34 1 1.69V20c0 1.1 1.1 2 2 2h14c.9 0 2-.9 2-2V8.7c.57-.35 1-.97 1-1.69V4c0-1.1-1-2-2-2zM19 20H5V9h14v11zm1-13H4V4h16v3z"/>
                        </svg>
                        <p>No items found</p>
                    </div>
                </td>
            </tr>
        `;
    } else {
        tbody.innerHTML = filtered.map(item => `
            <tr>
                <td><strong>${item.code}</strong></td>
                <td>${item.name}</td>
                <td>${item.category}</td>
                <td>${item.totalQty} ${item.unit}</td>
                <td>${item.availableQty} ${item.unit}</td>
                <td>${item.unit}</td>
                <td>${getItemStatusBadge(item)}</td>
                <td>
                    <button class="btn btn-sm btn-outline" onclick="showEditItemModal('${item.id}')">Edit</button>
                    <button class="btn btn-sm btn-outline" onclick="showAdjustModal('${item.id}')">Adjust</button>
                    <button class="btn btn-sm btn-outline" onclick="archiveItem('${item.id}')">
                        ${item.status === 'archived' ? 'Restore' : 'Archive'}
                    </button>
                </td>
            </tr>
        `).join('');
    }
}

function updateCategoryFilter() {
    const categories = [...new Set(inventory.map(item => item.category))];
    const select = document.getElementById('categoryFilter');
    if (!select) return;

    const currentValue = select.value;
    select.innerHTML = '<option value="">All Categories</option>' +
        categories.map(cat => `<option value="${cat}">${cat}</option>`).join('');
    select.value = currentValue;

    const datalist = document.getElementById('categoryList');
    if (datalist) {
        datalist.innerHTML = categories.map(cat => `<option value="${cat}">`).join('');
    }
}

// Borrow Transactions Functions
function loadBorrowTransactions() {
    filterBorrowTransactions();
}

function filterBorrowTransactions() {
    const search = document.getElementById('borrowSearch')?.value.toLowerCase() || '';
    const status = document.getElementById('borrowStatusFilter')?.value.toLowerCase() || '';

    const filtered = transactions.filter(t => {
        if (t.archived) return false;
        const matchSearch = t.id.toLowerCase().includes(search) ||
            t.borrowerName.toLowerCase().includes(search) ||
            (t.borrowerContact && t.borrowerContact.toLowerCase().includes(search));
        const transStatus = getTransactionStatus(t).toLowerCase();
        const matchStatus = !status || transStatus === status;
        return matchSearch && matchStatus;
    });

    const tbody = document.getElementById('borrowTable');
    if (!tbody) return;

    if (filtered.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="8">
                    <div class="empty-state">
                        <svg fill="currentColor" viewBox="0 0 24 24">
                            <path d="M19 3h-4.18C14.4 1.84 13.3 1 12 1c-1.3 0-2.4.84-2.82 2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm-7 0c.55 0 1 .45 1 1s-.45 1-1 1-1-.45-1-1 .45-1 1-1zm2 14H7v-2h7v2zm3-4H7v-2h10v2zm0-4H7V7h10v2z"/>
                        </svg>
                        <p>No transactions found</p>
                    </div>
                </td>
            </tr>
        `;
    } else {
        tbody.innerHTML = filtered.map(t => `
            <tr>
                <td><strong>${t.id}</strong></td>
                <td>${t.borrowerName}</td>
                <td>${t.borrowerContact || '-'}</td>
                <td>${t.items.length}</td>
                <td>${formatDate(t.releaseDate)}</td>
                <td>${formatDate(t.expectedReturnDate)}</td>
                <td>${getStatusBadge(t)}</td>
                <td>
                    <button class="btn btn-sm btn-outline" onclick="viewTransactionDetails('${t.id}')">View</button>
                    ${t.status === 'released' ?
                `<button class="btn btn-sm btn-success" onclick="showReturnModal('${t.id}')">Return</button>` :
                ''}
                </td>
            </tr>
        `).join('');
    }
}

// All Transactions Functions
function loadAllTransactions() {
    filterAllTransactions();
}

function filterAllTransactions() {
    const search = document.getElementById('transactionSearch')?.value.toLowerCase() || '';
    const startDate = document.getElementById('startDateFilter')?.value || '';
    const endDate = document.getElementById('endDateFilter')?.value || '';
    const status = document.getElementById('transactionStatusFilter')?.value.toLowerCase() || '';

    const filtered = transactions.filter(t => {
        if (t.archived) return false;

        const matchSearch = t.id.toLowerCase().includes(search) ||
            t.borrowerName.toLowerCase().includes(search);

        const releaseDate = t.releaseDate.split('T')[0];
        const matchStartDate = !startDate || releaseDate >= startDate;
        const matchEndDate = !endDate || releaseDate <= endDate;

        const transStatus = getTransactionStatus(t).toLowerCase();
        const matchStatus = !status || transStatus === status;

        return matchSearch && matchStartDate && matchEndDate && matchStatus;
    });

    const tbody = document.getElementById('transactionsTable');
    if (!tbody) return;

    if (filtered.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="8">
                    <div class="empty-state">
                        <p>No transactions found</p>
                    </div>
                </td>
            </tr>
        `;
    } else {
        tbody.innerHTML = filtered.map(t => `
            <tr>
                <td><strong>${t.id}</strong></td>
                <td>${t.borrowerName}</td>
                <td>${t.items.length} item(s)</td>
                <td>${formatDate(t.releaseDate)}</td>
                <td>${formatDate(t.expectedReturnDate)}</td>
                <td>${t.actualReturnDate ? formatDate(t.actualReturnDate) : '-'}</td>
                <td>${getStatusBadge(t)}</td>
                <td>
                    <button class="btn btn-sm btn-outline" onclick="viewTransactionDetails('${t.id}')">View</button>
                    ${t.status === 'released' ?
                `<button class="btn btn-sm btn-success" onclick="showReturnModal('${t.id}')">Return</button>` :
                `<button class="btn btn-sm btn-outline" onclick="archiveTransaction('${t.id}')">Archive</button>`}
                </td>
            </tr>
        `).join('');
    }
}

// Stock Log Functions
function loadStockLog() {
    filterStockLog();
}

function filterStockLog() {
    const search = document.getElementById('stockLogSearch')?.value.toLowerCase() || '';
    const action = document.getElementById('actionFilter')?.value.toLowerCase() || '';
    const startDate = document.getElementById('logStartDate')?.value || '';
    const endDate = document.getElementById('logEndDate')?.value || '';

    const filtered = stockLog.filter(log => {
        const matchSearch = log.itemCode.toLowerCase().includes(search) ||
            log.itemName.toLowerCase().includes(search) ||
            log.reference.toLowerCase().includes(search);
        const matchAction = !action || log.action.toLowerCase() === action;

        const logDate = log.date.split('T')[0];
        const matchStartDate = !startDate || logDate >= startDate;
        const matchEndDate = !endDate || logDate <= endDate;

        return matchSearch && matchAction && matchStartDate && matchEndDate;
    });

    const tbody = document.getElementById('stockLogTable');
    if (!tbody) return;

    if (filtered.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="8" class="text-center text-secondary">No stock movements found</td>
            </tr>
        `;
    } else {
        tbody.innerHTML = filtered.reverse().map(log => `
            <tr>
                <td>${formatDateTime(log.date)}</td>
                <td><strong>${log.itemCode}</strong></td>
                <td>${log.itemName}</td>
                <td><span class="badge badge-${getActionBadgeClass(log.action)}">${log.action}</span></td>
                <td class="${log.quantityChange > 0 ? 'text-success' : 'text-danger'}">
                    ${log.quantityChange > 0 ? '+' : ''}${log.quantityChange}
                </td>
                <td>${log.previousStock}</td>
                <td>${log.newStock}</td>
                <td class="text-secondary">${log.reference}</td>
            </tr>
        `).join('');
    }
}

// Archive Functions
function loadArchive() {
    loadArchivedItems();
    loadArchivedTransactions();
}

function showArchiveSection(section) {
    document.getElementById('archivedItemsSection')?.classList.toggle('hidden', section !== 'items');
    document.getElementById('archivedTransactionsSection')?.classList.toggle('hidden', section !== 'transactions');
}

function loadArchivedItems() {
    const archivedItems = inventory.filter(item => item.status === 'archived');
    const tbody = document.getElementById('archivedItemsTable');
    if (!tbody) return;

    if (archivedItems.length === 0) {
        tbody.innerHTML = '<tr><td colspan="6" class="text-center text-secondary">No archived items</td></tr>';
    } else {
        tbody.innerHTML = archivedItems.map(item => `
            <tr>
                <td><strong>${item.code}</strong></td>
                <td>${item.name}</td>
                <td>${item.category}</td>
                <td>${item.totalQty} ${item.unit}</td>
                <td>${formatDate(item.archivedAt)}</td>
                <td>
                    <button class="btn btn-sm btn-outline" onclick="archiveItem('${item.id}')">Restore</button>
                    <button class="btn btn-sm btn-danger" onclick="deleteItemPermanently('${item.id}')">Delete</button>
                </td>
            </tr>
        `).join('');
    }
}

function loadArchivedTransactions() {
    const archivedTrans = transactions.filter(t => t.archived);
    const tbody = document.getElementById('archivedTransactionsTable');
    if (!tbody) return;

    if (archivedTrans.length === 0) {
        tbody.innerHTML = '<tr><td colspan="6" class="text-center text-secondary">No archived transactions</td></tr>';
    } else {
        tbody.innerHTML = archivedTrans.map(t => `
            <tr>
                <td><strong>${t.id}</strong></td>
                <td>${t.borrowerName}</td>
                <td>${t.items.length}</td>
                <td>${formatDate(t.releaseDate)}</td>
                <td>${getStatusBadge(t)}</td>
                <td>
                    <button class="btn btn-sm btn-outline" onclick="viewTransactionDetails('${t.id}')">View</button>
                    <button class="btn btn-sm btn-outline" onclick="restoreTransaction('${t.id}')">Restore</button>
                    <button class="btn btn-sm btn-danger" onclick="deleteTransactionPermanently('${t.id}')">Delete</button>
                </td>
            </tr>
        `).join('');
    }
}