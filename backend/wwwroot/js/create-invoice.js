// ====================================================================
// TaxEase — Create GST Invoice Logic (Dynamic Live Math & API Call)
// ====================================================================

let customersCache = [];
let productsCache = [];
let itemRowCounter = 0;

document.addEventListener('DOMContentLoaded', async () => {
    // Set default date to today
    document.getElementById('invoiceDate').valueAsDate = new Date();

    await loadFormData();

    // Event listeners
    document.getElementById('customerSelect').addEventListener('change', handleCustomerChange);
    document.getElementById('addRowBtn').addEventListener('click', () => addProductRow());
    document.getElementById('discountInput').addEventListener('input', calculateTotals);
    document.getElementById('invoiceForm').addEventListener('submit', handleInvoiceSubmit);

    // Add initial row by default
    addProductRow();
});

async function loadFormData() {
    try {
        const [customers, products] = await Promise.all([
            API.get('/customers'),
            API.get('/products')
        ]);

        customersCache = customers;
        productsCache = products;

        // Populate customer dropdown
        const customerSelect = document.getElementById('customerSelect');
        customerSelect.innerHTML = '<option value="">-- Select Customer --</option>';
        customers.forEach(c => {
            const opt = document.createElement('option');
            opt.value = c.customerId;
            opt.textContent = `${c.customerName} (${c.phone})`;
            customerSelect.appendChild(opt);
        });

    } catch (error) {
        showAlert('danger', `Failed to load setup data: ${error.message}`);
    }
}

function handleCustomerChange(e) {
    const custId = parseInt(e.target.value);
    const preview = document.getElementById('customerPreview');

    if (!custId) {
        preview.classList.add('d-none');
        return;
    }

    const customer = customersCache.find(c => c.customerId === custId);
    if (customer) {
        document.getElementById('prevPhone').innerText = customer.phone || '-';
        document.getElementById('prevGstin').innerText = customer.gstin || 'Unregistered';
        document.getElementById('prevEmail').innerText = customer.email || '-';
        document.getElementById('prevAddress').innerText = customer.address || '-';
        preview.classList.remove('d-none');
    }
}

function addProductRow() {
    itemRowCounter++;
    const rowId = `itemRow_${itemRowCounter}`;
    const tbody = document.getElementById('itemsTableBody');

    let productOptionsHtml = '<option value="">-- Select Product --</option>';
    productsCache.forEach(p => {
        productOptionsHtml += `<option value="${p.productId}">${p.productName} (Stock: ${p.stockQuantity})</option>`;
    });

    const rowHtml = `
        <tr id="${rowId}" class="item-row">
            <td>
                <select class="form-select product-select" required onchange="handleProductSelect('${rowId}')">
                    ${productOptionsHtml}
                </select>
            </td>
            <td><input type="text" class="form-control hsn-input" readonly placeholder="-"></td>
            <td><input type="number" step="0.01" class="form-control price-input text-end" readonly placeholder="0.00"></td>
            <td><input type="text" class="form-control gst-input text-center" readonly placeholder="0%"></td>
            <td>
                <input type="number" min="1" max="1000" class="form-control qty-input text-center" value="1" required oninput="calculateTotals()">
            </td>
            <td>
                <input type="text" class="form-control line-total-input text-end fw-bold" readonly value="₹0.00">
            </td>
            <td>
                <button type="button" class="btn btn-sm btn-outline-danger" onclick="removeProductRow('${rowId}')">
                    <i class="fa-solid fa-trash"></i>
                </button>
            </td>
        </tr>
    `;

    tbody.insertAdjacentHTML('beforeend', rowHtml);
    calculateTotals();
}

function removeProductRow(rowId) {
    const rows = document.querySelectorAll('.item-row');
    if (rows.length <= 1) {
        showAlert('warning', 'An invoice must contain at least one product row.');
        return;
    }
    const row = document.getElementById(rowId);
    if (row) {
        row.remove();
        calculateTotals();
    }
}

function handleProductSelect(rowId) {
    const row = document.getElementById(rowId);
    const prodId = parseInt(row.querySelector('.product-select').value);

    if (!prodId) {
        row.querySelector('.hsn-input').value = '-';
        row.querySelector('.price-input').value = '0.00';
        row.querySelector('.gst-input').value = '0%';
        calculateTotals();
        return;
    }

    const product = productsCache.find(p => p.productId === prodId);
    if (product) {
        row.querySelector('.hsn-input').value = product.hsnCode;
        row.querySelector('.price-input').value = product.price.toFixed(2);
        row.querySelector('.gst-input').value = `${product.gstPercentage}%`;
    }
    calculateTotals();
}

function calculateTotals() {
    let subtotal = 0;
    let totalGST = 0;

    const rows = document.querySelectorAll('.item-row');
    rows.forEach(row => {
        const prodId = parseInt(row.querySelector('.product-select').value);
        const qty = parseInt(row.querySelector('.qty-input').value) || 0;

        if (prodId && qty > 0) {
            const product = productsCache.find(p => p.productId === prodId);
            if (product) {
                const lineBase = qty * product.Price || qty * product.price;
                const lineGST = lineBase * (product.gstPercentage / 100);
                const lineTotal = lineBase + lineGST;

                subtotal += lineBase;
                totalGST += lineGST;

                row.querySelector('.line-total-input').value = API.formatCurrency(lineTotal);
            }
        } else {
            row.querySelector('.line-total-input').value = '₹0.00';
        }
    });

    const discount = parseFloat(document.getElementById('discountInput').value) || 0;
    let grandTotal = subtotal + totalGST - discount;
    if (grandTotal < 0) grandTotal = 0;

    document.getElementById('summarySubTotal').innerText = API.formatCurrency(subtotal);
    document.getElementById('summaryGST').innerText = API.formatCurrency(totalGST);
    document.getElementById('summaryGrandTotal').innerText = API.formatCurrency(grandTotal);
}

async function handleInvoiceSubmit(e) {
    e.preventDefault();

    const customerId = parseInt(document.getElementById('customerSelect').value);
    const invoiceDate = document.getElementById('invoiceDate').value;
    const discount = parseFloat(document.getElementById('discountInput').value) || 0;

    if (!customerId) {
        showAlert('danger', 'Please select a customer.');
        return;
    }

    const items = [];
    const rows = document.querySelectorAll('.item-row');
    let hasError = false;

    rows.forEach(row => {
        const prodId = parseInt(row.querySelector('.product-select').value);
        const qty = parseInt(row.querySelector('.qty-input').value);

        if (!prodId || isNaN(qty) || qty <= 0) {
            hasError = true;
            return;
        }

        items.push({
            productId: prodId,
            quantity: qty
        });
    });

    if (hasError || items.length === 0) {
        showAlert('danger', 'Please select valid products and quantities for all lines.');
        return;
    }

    const dto = {
        customerId: customerId,
        invoiceDate: invoiceDate,
        discount: discount,
        items: items
    };

    const submitBtn = document.getElementById('submitInvoiceBtn');
    submitBtn.disabled = true;
    submitBtn.innerHTML = '<i class="fa-solid fa-spinner fa-spin me-2"></i> Processing Invoice...';

    try {
        const result = await API.post('/invoices', dto);
        showAlert('success', `Invoice ${result.invoiceNumber} generated successfully! Redirecting...`);
        setTimeout(() => {
            window.location.href = `invoices.html?id=${result.invoiceId}`;
        }, 1500);
    } catch (error) {
        showAlert('danger', `Failed to create invoice: ${error.message}`);
        submitBtn.disabled = false;
        submitBtn.innerHTML = '<i class="fa-solid fa-check-circle me-2"></i> Save & Generate Invoice';
    }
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
