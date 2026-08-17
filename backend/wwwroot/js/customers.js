// ====================================================================
// TaxEase — Customer Management Logic
// ====================================================================

let customerModal;

document.addEventListener('DOMContentLoaded', () => {
    customerModal = new bootstrap.Modal(document.getElementById('customerModal'));
    loadCustomers();

    // Instant search listener
    document.getElementById('searchCustomer').addEventListener('input', (e) => {
        loadCustomers(e.target.value.trim());
    });

    // Form submission
    document.getElementById('customerForm').addEventListener('submit', handleSaveCustomer);
});

async function loadCustomers(searchQuery = '') {
    const tbody = document.getElementById('customersTableBody');
    try {
        const endpoint = searchQuery ? `/customers?search=${encodeURIComponent(searchQuery)}` : '/customers';
        const customers = await API.get(endpoint);

        tbody.innerHTML = '';
        if (customers.length === 0) {
            tbody.innerHTML = '<tr><td colspan="7" class="text-center py-4 text-muted">No customers found.</td></tr>';
            return;
        }

        customers.forEach(c => {
            const row = `
                <tr>
                    <td class="text-muted fw-bold">#${c.customerId}</td>
                    <td class="fw-bold">${c.customerName}</td>
                    <td>${c.phone}</td>
                    <td>${c.email || '-'}</td>
                    <td><span class="badge bg-light text-dark border">${c.gstin || 'Unregistered'}</span></td>
                    <td>${API.formatDate(c.createdAt)}</td>
                    <td class="text-end">
                        <button class="btn btn-sm btn-light border text-primary me-1" onclick="openEditCustomerModal(${c.customerId})">
                            <i class="fa-solid fa-pen-to-square"></i> Edit
                        </button>
                        <button class="btn btn-sm btn-light border text-danger" onclick="deleteCustomer(${c.customerId}, '${c.customerName}')">
                            <i class="fa-solid fa-trash"></i> Delete
                        </button>
                    </td>
                </tr>
            `;
            tbody.insertAdjacentHTML('beforeend', row);
        });

    } catch (error) {
        tbody.innerHTML = `<tr><td colspan="7" class="text-center py-4 text-danger">Error: ${error.message}</td></tr>`;
    }
}

function openAddCustomerModal() {
    document.getElementById('customerForm').reset();
    document.getElementById('customerId').value = '';
    document.getElementById('customerModalTitle').innerText = 'Add New Customer';
    document.getElementById('saveCustomerBtn').innerText = 'Save Customer';
}

async function openEditCustomerModal(id) {
    try {
        const customer = await API.get(`/customers/${id}`);
        document.getElementById('customerId').value = customer.customerId;
        document.getElementById('customerName').value = customer.customerName;
        document.getElementById('phone').value = customer.phone;
        document.getElementById('email').value = customer.email || '';
        document.getElementById('address').value = customer.address || '';
        document.getElementById('gstin').value = customer.gstin || '';

        document.getElementById('customerModalTitle').innerText = 'Edit Customer';
        document.getElementById('saveCustomerBtn').innerText = 'Update Customer';
        customerModal.show();
    } catch (error) {
        showAlert('danger', `Failed to load customer details: ${error.message}`);
    }
}

async function handleSaveCustomer(e) {
    e.preventDefault();
    const id = document.getElementById('customerId').value;
    const customerData = {
        customerId: id ? parseInt(id) : 0,
        customerName: document.getElementById('customerName').value.trim(),
        phone: document.getElementById('phone').value.trim(),
        email: document.getElementById('email').value.trim() || null,
        address: document.getElementById('address').value.trim() || null,
        gstin: document.getElementById('gstin').value.trim() || null
    };

    try {
        if (id) {
            await API.put(`/customers/${id}`, customerData);
            showAlert('success', 'Customer updated successfully!');
        } else {
            await API.post('/customers', customerData);
            showAlert('success', 'Customer created successfully!');
        }
        customerModal.hide();
        loadCustomers();
    } catch (error) {
        showAlert('danger', `Error: ${error.message}`);
    }
}

async function deleteCustomer(id, name) {
    if (!confirm(`Are you sure you want to delete customer "${name}"?`)) return;

    try {
        await API.delete(`/customers/${id}`);
        showAlert('success', `Customer "${name}" deleted successfully.`);
        loadCustomers();
    } catch (error) {
        showAlert('danger', error.message);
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
