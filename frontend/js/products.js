// ====================================================================
// TaxEase — Product Management Logic
// ====================================================================

let productModal;

document.addEventListener('DOMContentLoaded', () => {
    productModal = new bootstrap.Modal(document.getElementById('productModal'));
    loadProducts();

    // Instant search & GST filter listeners
    document.getElementById('searchProduct').addEventListener('input', applyFilters);
    document.getElementById('gstFilter').addEventListener('change', applyFilters);

    // Form submission
    document.getElementById('productForm').addEventListener('submit', handleSaveProduct);
});

function applyFilters() {
    const query = document.getElementById('searchProduct').value.trim();
    const gst = document.getElementById('gstFilter').value;
    loadProducts(query, gst);
}

async function loadProducts(searchQuery = '', gstFilter = '') {
    const tbody = document.getElementById('productsTableBody');
    try {
        let endpoint = '/products';
        const params = new URLSearchParams();
        if (searchQuery) params.append('search', searchQuery);
        if (gstFilter !== '') params.append('gstFilter', gstFilter);

        if (params.toString()) {
            endpoint += `?${params.toString()}`;
        }

        const products = await API.get(endpoint);

        tbody.innerHTML = '';
        if (products.length === 0) {
            tbody.innerHTML = '<tr><td colspan="7" class="text-center py-4 text-muted">No products found matching criteria.</td></tr>';
            return;
        }

        products.forEach(p => {
            const stockBadge = p.stockQuantity <= 10
                ? `<span class="badge bg-danger">${p.stockQuantity} (Low Stock)</span>`
                : `<span class="badge bg-success">${p.stockQuantity}</span>`;

            const row = `
                <tr>
                    <td class="text-muted fw-bold">#${p.productId}</td>
                    <td class="fw-bold">${p.productName}</td>
                    <td><code class="text-dark">${p.hsnCode}</code></td>
                    <td class="fw-bold text-primary">${API.formatCurrency(p.price)}</td>
                    <td><span class="badge bg-info text-dark">${p.gstPercentage}% GST</span></td>
                    <td>${stockBadge}</td>
                    <td class="text-end">
                        <button class="btn btn-sm btn-light border text-primary me-1" onclick="openEditProductModal(${p.productId})">
                            <i class="fa-solid fa-pen-to-square"></i> Edit
                        </button>
                        <button class="btn btn-sm btn-light border text-danger" onclick="deleteProduct(${p.productId}, '${p.productName}')">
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

function openAddProductModal() {
    document.getElementById('productForm').reset();
    document.getElementById('productId').value = '';
    document.getElementById('productModalTitle').innerText = 'Add New Product';
    document.getElementById('saveProductBtn').innerText = 'Save Product';
}

async function openEditProductModal(id) {
    try {
        const product = await API.get(`/products/${id}`);
        document.getElementById('productId').value = product.productId;
        document.getElementById('productName').value = product.productName;
        document.getElementById('hsnCode').value = product.hsnCode;
        document.getElementById('price').value = product.price;
        document.getElementById('gstPercentage').value = product.gstPercentage;
        document.getElementById('stockQuantity').value = product.stockQuantity;
        document.getElementById('description').value = product.description || '';

        document.getElementById('productModalTitle').innerText = 'Edit Product';
        document.getElementById('saveProductBtn').innerText = 'Update Product';
        productModal.show();
    } catch (error) {
        showAlert('danger', `Failed to load product details: ${error.message}`);
    }
}

async function handleSaveProduct(e) {
    e.preventDefault();
    const id = document.getElementById('productId').value;
    const productData = {
        productId: id ? parseInt(id) : 0,
        productName: document.getElementById('productName').value.trim(),
        hsnCode: document.getElementById('hsnCode').value.trim(),
        price: parseFloat(document.getElementById('price').value),
        gstPercentage: parseFloat(document.getElementById('gstPercentage').value),
        stockQuantity: parseInt(document.getElementById('stockQuantity').value),
        description: document.getElementById('description').value.trim() || null
    };

    try {
        if (id) {
            await API.put(`/products/${id}`, productData);
            showAlert('success', 'Product updated successfully!');
        } else {
            await API.post('/products', productData);
            showAlert('success', 'Product created successfully!');
        }
        productModal.hide();
        applyFilters();
    } catch (error) {
        showAlert('danger', `Error: ${error.message}`);
    }
}

async function deleteProduct(id, name) {
    if (!confirm(`Are you sure you want to delete product "${name}"?`)) return;

    try {
        await API.delete(`/products/${id}`);
        showAlert('success', `Product "${name}" deleted successfully.`);
        applyFilters();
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
