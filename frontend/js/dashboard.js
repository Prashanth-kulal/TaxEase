// ====================================================================
// TaxEase — Dashboard Logic
// ====================================================================

document.addEventListener('DOMContentLoaded', async () => {
    await loadDashboardSummary();
});

async function loadDashboardSummary() {
    try {
        const data = await API.get('/dashboard/summary');

        // Populate metrics
        document.getElementById('totalCustomers').innerText = data.totalCustomers || 0;
        document.getElementById('totalProducts').innerText = data.totalProducts || 0;
        document.getElementById('totalInvoices').innerText = data.totalInvoices || 0;
        document.getElementById('totalSales').innerText = API.formatCurrency(data.totalSales || 0);

        // Populate recent invoices table
        const tbody = document.getElementById('recentInvoicesTable');
        tbody.innerHTML = '';

        if (!data.recentInvoices || data.recentInvoices.length === 0) {
            tbody.innerHTML = '<tr><td colspan="8" class="text-center py-4 text-muted">No recent invoices found.</td></tr>';
            return;
        }

        data.recentInvoices.forEach(inv => {
            const statusBadge = inv.paymentStatus === 'Paid' 
                ? '<span class="badge badge-paid">Paid</span>'
                : inv.paymentStatus === 'Pending'
                ? '<span class="badge badge-pending">Pending</span>'
                : '<span class="badge badge-unpaid">Unpaid</span>';

            const row = `
                <tr>
                    <td class="fw-bold">${inv.invoiceNumber}</td>
                    <td>${inv.customerName}</td>
                    <td>${API.formatDate(inv.invoiceDate)}</td>
                    <td>${API.formatCurrency(inv.subTotal)}</td>
                    <td>${API.formatCurrency(inv.gstAmount)}</td>
                    <td class="fw-bold text-primary">${API.formatCurrency(inv.grandTotal)}</td>
                    <td>${statusBadge}</td>
                    <td>
                        <a href="invoices.html?id=${inv.invoiceId}" class="btn btn-sm btn-light border"><i class="fa-solid fa-eye me-1"></i> View</a>
                    </td>
                </tr>
            `;
            tbody.insertAdjacentHTML('beforeend', row);
        });

    } catch (error) {
        console.error('Error loading dashboard:', error);
        document.getElementById('recentInvoicesTable').innerHTML = 
            `<tr><td colspan="8" class="text-center py-4 text-danger">Failed to load dashboard data: ${error.message}</td></tr>`;
    }
}
