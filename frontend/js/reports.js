// ====================================================================
// TaxEase — Sales Reports Logic
// ====================================================================

document.addEventListener('DOMContentLoaded', async () => {
    await loadSalesReport();

    document.getElementById('reportFilterForm').addEventListener('submit', (e) => {
        e.preventDefault();
        const fromDate = document.getElementById('fromDate').value;
        const toDate = document.getElementById('toDate').value;
        loadSalesReport(fromDate, toDate);
    });

    document.getElementById('resetReportBtn').addEventListener('click', () => {
        document.getElementById('fromDate').value = '';
        document.getElementById('toDate').value = '';
        loadSalesReport();
    });
});

async function loadSalesReport(fromDate = '', toDate = '') {
    const tbody = document.getElementById('topProductsTableBody');
    try {
        let endpoint = '/reports/sales';
        const params = new URLSearchParams();
        if (fromDate) params.append('fromDate', fromDate);
        if (toDate) params.append('toDate', toDate);

        if (params.toString()) {
            endpoint += `?${params.toString()}`;
        }

        const report = await API.get(endpoint);

        // Update metric display
        document.getElementById('reportRevenue').innerText = API.formatCurrency(report.totalRevenue);
        document.getElementById('reportGST').innerText = API.formatCurrency(report.totalGSTAmount);
        document.getElementById('reportCount').innerText = report.totalInvoicesCount || 0;
        document.getElementById('reportDiscount').innerText = API.formatCurrency(report.totalDiscountAmount);

        // Update Top Products table
        tbody.innerHTML = '';
        if (!report.topProducts || report.topProducts.length === 0) {
            tbody.innerHTML = '<tr><td colspan="5" class="text-center py-4 text-muted">No sales recorded for the selected period.</td></tr>';
            return;
        }

        report.topProducts.forEach((p, idx) => {
            const rankBadge = idx === 0 
                ? '<span class="badge bg-warning text-dark fs-6"><i class="fa-solid fa-crown me-1"></i> #1</span>' 
                : `<span class="badge bg-secondary">#${idx + 1}</span>`;

            const row = `
                <tr>
                    <td>${rankBadge}</td>
                    <td class="fw-bold">${p.productName}</td>
                    <td><code>${p.hsnCode}</code></td>
                    <td class="fw-bold text-center">${p.totalQuantitySold} units</td>
                    <td class="fw-bold text-success">${API.formatCurrency(p.totalRevenueGenerated)}</td>
                </tr>
            `;
            tbody.insertAdjacentHTML('beforeend', row);
        });

    } catch (error) {
        tbody.innerHTML = `<tr><td colspan="5" class="text-center py-4 text-danger">Error loading report: ${error.message}</td></tr>`;
    }
}
