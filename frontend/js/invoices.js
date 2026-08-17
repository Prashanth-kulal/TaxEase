// ====================================================================
// TaxEase — Invoice History & Detailed View Logic
// ====================================================================

let detailsModal;

document.addEventListener('DOMContentLoaded', async () => {
    detailsModal = new bootstrap.Modal(document.getElementById('invoiceDetailsModal'));
    
    // Check URL parameters for direct viewing (e.g., invoices.html?id=2)
    const urlParams = new URLSearchParams(window.location.search);
    const directInvoiceId = urlParams.get('id');

    await loadInvoices();

    if (directInvoiceId) {
        viewInvoiceDetails(parseInt(directInvoiceId));
    }

    // Filter listeners
    document.getElementById('searchInvoice').addEventListener('input', applyFilters);
    document.getElementById('statusFilter').addEventListener('change', applyFilters);
    document.getElementById('fromDate').addEventListener('change', applyFilters);
    document.getElementById('toDate').addEventListener('change', applyFilters);
    document.getElementById('clearFiltersBtn').addEventListener('click', clearFilters);
});

function applyFilters() {
    const search = document.getElementById('searchInvoice').value.trim();
    const status = document.getElementById('statusFilter').value;
    const fromDate = document.getElementById('fromDate').value;
    const toDate = document.getElementById('toDate').value;
    loadInvoices(search, status, fromDate, toDate);
}

function clearFilters() {
    document.getElementById('searchInvoice').value = '';
    document.getElementById('statusFilter').value = 'All';
    document.getElementById('fromDate').value = '';
    document.getElementById('toDate').value = '';
    loadInvoices();
}

async function loadInvoices(search = '', status = 'All', fromDate = '', toDate = '') {
    const tbody = document.getElementById('invoicesTableBody');
    try {
        let endpoint = '/invoices';
        const params = new URLSearchParams();
        if (search) params.append('search', search);
        if (status && status !== 'All') params.append('status', status);
        if (fromDate) params.append('fromDate', fromDate);
        if (toDate) params.append('toDate', toDate);

        if (params.toString()) {
            endpoint += `?${params.toString()}`;
        }

        const invoices = await API.get(endpoint);
        tbody.innerHTML = '';

        if (invoices.length === 0) {
            tbody.innerHTML = '<tr><td colspan="9" class="text-center py-4 text-muted">No invoices found matching criteria.</td></tr>';
            return;
        }

        invoices.forEach(inv => {
            const statusBadge = inv.paymentStatus === 'Paid' 
                ? '<span class="badge badge-paid">Paid</span>'
                : inv.paymentStatus === 'Pending'
                ? '<span class="badge badge-pending">Pending</span>'
                : '<span class="badge badge-unpaid">Unpaid</span>';

            const row = `
                <tr>
                    <td class="fw-bold text-primary">${inv.invoiceNumber}</td>
                    <td>${inv.customerName}</td>
                    <td>${API.formatDate(inv.invoiceDate)}</td>
                    <td>${API.formatCurrency(inv.subTotal)}</td>
                    <td>${API.formatCurrency(inv.gstAmount)}</td>
                    <td>${API.formatCurrency(inv.discount)}</td>
                    <td class="fw-bold">${API.formatCurrency(inv.grandTotal)}</td>
                    <td>${statusBadge}</td>
                    <td class="text-end">
                        <button class="btn btn-sm btn-light border text-primary" onclick="viewInvoiceDetails(${inv.invoiceId})">
                            <i class="fa-solid fa-eye me-1"></i> View Details
                        </button>
                    </td>
                </tr>
            `;
            tbody.insertAdjacentHTML('beforeend', row);
        });

    } catch (error) {
        tbody.innerHTML = `<tr><td colspan="9" class="text-center py-4 text-danger">Error loading invoices: ${error.message}</td></tr>`;
    }
}

async function viewInvoiceDetails(id) {
    const area = document.getElementById('printableArea');
    area.innerHTML = '<div class="text-center py-4"><i class="fa-solid fa-spinner fa-spin fa-2x text-primary"></i><p class="mt-2 text-muted">Loading invoice details...</p></div>';
    detailsModal.show();

    try {
        const inv = await API.get(`/invoices/${id}`);
        document.getElementById('modalInvoiceTitle').innerText = `TAX INVOICE — ${inv.invoiceNumber}`;

        let itemsRows = '';
        inv.items.forEach((item, index) => {
            itemsRows += `
                <tr>
                    <td>${index + 1}</td>
                    <td class="fw-bold">${item.productName}</td>
                    <td><code>${item.hsnCode}</code></td>
                    <td class="text-end">${API.formatCurrency(item.unitPrice)}</td>
                    <td class="text-center">${item.quantity}</td>
                    <td class="text-center">${item.gstPercentage}%</td>
                    <td class="text-end fw-bold">${API.formatCurrency(item.totalAmount)}</td>
                </tr>
            `;
        });

        const invoiceHtml = `
            <div class="invoice-print-area">
                <!-- Top Header -->
                <div class="row pb-3 mb-3 border-bottom align-items-center">
                    <div class="col-md-6">
                        <h3 class="invoice-header-title mb-0">TAXEASE ENTERPRISES</h3>
                        <small class="text-muted">GST Registered Business Entity</small><br>
                        <small class="text-muted">GSTIN: 29ABCDE1234F1Z5 | Phone: +91 98450 00000</small>
                    </div>
                    <div class="col-md-6 text-end">
                        <h4 class="text-uppercase text-secondary font-weight-bold mb-1">TAX INVOICE</h4>
                        <p class="mb-0"><strong>Invoice #:</strong> ${inv.invoiceNumber}</p>
                        <p class="mb-0"><strong>Date:</strong> ${API.formatDate(inv.invoiceDate)}</p>
                    </div>
                </div>

                <!-- Customer Details -->
                <div class="row p-3 mb-4 bg-light rounded border">
                    <div class="col-md-6">
                        <h6 class="text-uppercase fw-bold text-muted mb-2">Billed To (Customer):</h6>
                        <h5 class="mb-1 font-weight-bold">${inv.customerName}</h5>
                        <p class="mb-0 text-muted">${inv.customerAddress || 'Address not provided'}</p>
                        <p class="mb-0 text-muted">Phone: ${inv.customerPhone} | Email: ${inv.customerEmail || '-'}</p>
                    </div>
                    <div class="col-md-6 text-end">
                        <h6 class="text-uppercase fw-bold text-muted mb-2">GSTIN Details:</h6>
                        <span class="badge bg-secondary fs-6">${inv.customerGSTIN || 'Unregistered Customer'}</span>
                        <div class="mt-3">
                            <label class="form-label me-2 fw-bold text-muted">Payment Status:</label>
                            <select class="form-select form-select-sm d-inline-block w-auto" onchange="updatePaymentStatus(${inv.invoiceId}, this.value)">
                                <option value="Unpaid" ${inv.paymentStatus === 'Unpaid' ? 'selected' : ''}>Unpaid</option>
                                <option value="Paid" ${inv.paymentStatus === 'Paid' ? 'selected' : ''}>Paid</option>
                                <option value="Pending" ${inv.paymentStatus === 'Pending' ? 'selected' : ''}>Pending</option>
                            </select>
                        </div>
                    </div>
                </div>

                <!-- Items Table -->
                <table class="table table-bordered mb-4 align-middle">
                    <thead class="table-light">
                        <tr>
                            <th>#</th>
                            <th>Item Description</th>
                            <th>HSN</th>
                            <th class="text-end">Unit Price</th>
                            <th class="text-center">Qty</th>
                            <th class="text-center">GST %</th>
                            <th class="text-end">Total Amount</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${itemsRows}
                    </tbody>
                </table>

                <!-- Summary Breakdown -->
                <div class="row justify-content-end">
                    <div class="col-md-5">
                        <table class="table table-sm border-0">
                            <tr>
                                <td class="text-muted">Subtotal (Excl. GST):</td>
                                <td class="text-end fw-bold">${API.formatCurrency(inv.subTotal)}</td>
                            </tr>
                            <tr>
                                <td class="text-muted">Total GST Amount:</td>
                                <td class="text-end fw-bold text-info">${API.formatCurrency(inv.gstAmount)}</td>
                            </tr>
                            <tr>
                                <td class="text-muted">Discount Applied:</td>
                                <td class="text-end fw-bold text-danger">- ${API.formatCurrency(inv.discount)}</td>
                            </tr>
                            <tr class="border-top border-2">
                                <td class="fs-5 fw-bold text-dark">Grand Total:</td>
                                <td class="fs-5 fw-bold text-end text-primary">${API.formatCurrency(inv.grandTotal)}</td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        `;

        area.innerHTML = invoiceHtml;

    } catch (error) {
        area.innerHTML = `<div class="alert alert-danger">Error loading invoice details: ${error.message}</div>`;
    }
}

async function updatePaymentStatus(invoiceId, newStatus) {
    try {
        await API.put(`/invoices/${invoiceId}/status`, { paymentStatus: newStatus });
        showAlert('success', `Payment status updated to "${newStatus}".`);
        loadInvoices();
    } catch (error) {
        showAlert('danger', `Failed to update status: ${error.message}`);
    }
}

function printInvoice() {
    window.print();
}

function showAlert(type, message) {
    const alertBox = `
        <div class="alert alert-${type} alert-dismissible fade show" role="alert">
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        </div>
    `;
    document.getElementById('alertContainer').innerHTML = alertBox;
}
