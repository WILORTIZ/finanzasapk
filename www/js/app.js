/**
 * Controlador de Aplicación Móvil - Finanzas APK
 * Willian S.A.S. | Motor de Vistas, Interacciones y Sincronización JSON Local
 */

document.addEventListener('DOMContentLoaded', () => {
    AppController.init();
});

const AppController = {
    currentView: 'dashboard',

    init() {
        this.bindNavigation();
        this.bindModals();
        this.bindForms();
        this.bindBackupRestore();
        this.renderCurrentView();
    },

    formatMoney(val) {
        return '$ ' + Number(val || 0).toLocaleString('es-CO');
    },

    showToast(message, type = 'success') {
        const container = document.getElementById('toastContainer');
        if (!container) return;
        const toast = document.createElement('div');
        toast.className = 'toast-msg';
        const icon = type === 'success' ? 'bi-check-circle-fill text-emerald-400' : (type === 'error' ? 'bi-exclamation-triangle-fill text-rose-400' : 'bi-info-circle-fill text-blue-400');
        toast.innerHTML = `<i class="bi ${icon}"></i> <span>${message}</span>`;
        container.appendChild(toast);

        setTimeout(() => {
            toast.style.opacity = '0';
            toast.style.transform = 'translateY(-10px)';
            toast.style.transition = 'all 0.2s ease';
            setTimeout(() => toast.remove(), 250);
        }, 2800);
    },

    bindNavigation() {
        const navItems = document.querySelectorAll('.nav-item, [data-view-target]');
        navItems.forEach(item => {
            item.addEventListener('click', (e) => {
                const targetView = item.getAttribute('data-view') || item.getAttribute('data-view-target');
                if (targetView) {
                    this.switchView(targetView);
                }
            });
        });
    },

    switchView(viewName) {
        this.currentView = viewName;

        // Actualizar estados en Bottom Nav
        document.querySelectorAll('.nav-item').forEach(nav => {
            if (nav.getAttribute('data-view') === viewName) {
                nav.classList.add('active');
            } else {
                nav.classList.remove('active');
            }
        });

        // Ocultar y mostrar vistas
        document.querySelectorAll('.view-section').forEach(sec => {
            sec.classList.remove('active');
        });

        const activeSec = document.getElementById(`view-${viewName}`);
        if (activeSec) {
            activeSec.classList.add('active');
            window.scrollTo(0, 0);
        }

        this.renderCurrentView();
    },

    renderCurrentView() {
        switch (this.currentView) {
            case 'dashboard':
                this.renderDashboard();
                break;
            case 'movimientos':
                this.renderMovimientos();
                break;
            case 'cuentas':
                this.renderCuentas();
                break;
            case 'cartera':
                this.renderCartera();
                break;
            case 'deudas':
                this.renderDeudas();
                break;
            case 'gastosFijos':
                this.renderGastosFijos();
                break;
            case 'vehiculos':
                this.renderVehiculos();
                break;
            case 'auditoria':
                this.renderAuditoria();
                break;
            case 'configuracion':
                this.renderConfiguracion();
                break;
        }
    },

    // ==========================================
    // 1. DASHBOARD
    // ==========================================
    renderDashboard() {
        const accounts = window.AppDB.getAll('accounts');
        const movements = window.AppDB.getAll('movements');
        const categories = window.AppDB.getAll('categories');

        // Total Liquidez
        const totalLiquidity = accounts.reduce((sum, a) => sum + Number(a.currentBalance || 0), 0);
        document.getElementById('dashTotalBalance').textContent = this.formatMoney(totalLiquidity);

        // Ingresos y Gastos del Mes Actual
        const now = new Date();
        const currentYearMonth = now.toISOString().substring(0, 7);

        let currentMonthIncome = 0;
        let currentMonthExpense = 0;
        const categoryExpensesMap = {};

        movements.forEach(m => {
            if (m.date && m.date.startsWith(currentYearMonth)) {
                if (m.type === 'ingreso') {
                    currentMonthIncome += Number(m.amount || 0);
                } else if (m.type === 'gasto') {
                    currentMonthExpense += Number(m.amount || 0);
                    const cat = categories.find(c => c.id === m.categoryId);
                    const catName = cat ? cat.name : 'Varios';
                    const catColor = cat ? cat.color : '#94a3b8';
                    if (!categoryExpensesMap[catName]) {
                        categoryExpensesMap[catName] = { name: catName, amount: 0, color: catColor };
                    }
                    categoryExpensesMap[catName].amount += Number(m.amount || 0);
                }
            }
        });

        document.getElementById('dashMonthIncome').textContent = this.formatMoney(currentMonthIncome);
        document.getElementById('dashMonthExpense').textContent = this.formatMoney(currentMonthExpense);

        // Render Gráficos
        window.FinanceCharts.renderIncomeVsExpenseBars('canvasIncomeVsExpense', currentMonthIncome, currentMonthExpense);
        window.FinanceCharts.renderExpenseDonut('canvasExpenseDonut', Object.values(categoryExpensesMap));

        // Render Cuentas Resumen
        const accountsContainer = document.getElementById('dashAccountsCarousel');
        if (accountsContainer) {
            accountsContainer.innerHTML = accounts.map(acc => `
                <div class="account-chip">
                    <div class="account-chip-header">
                        <i class="bi bi-wallet2" style="color: ${acc.color || '#10b981'}; font-size: 16px;"></i>
                        <span class="account-chip-title">${acc.name}</span>
                    </div>
                    <div class="account-chip-bal">${this.formatMoney(acc.currentBalance)}</div>
                </div>
            `).join('');
        }

        // Render Últimos Movimientos
        const recentMovements = movements.slice(0, 5);
        const recentList = document.getElementById('dashRecentTransactions');
        if (recentList) {
            if (recentMovements.length === 0) {
                recentList.innerHTML = `<div class="p-4 text-center text-gray-500 text-sm">No hay transacciones registradas aún.</div>`;
            } else {
                recentList.innerHTML = recentMovements.map(m => this.createTransactionCardHTML(m, categories, accounts)).join('');
            }
        }
    },

    createTransactionCardHTML(m, categories, accounts) {
        const cat = categories.find(c => c.id === m.categoryId);
        const acc = accounts.find(a => a.id === m.accountId);
        const destAcc = accounts.find(a => a.id === m.destinationAccountId);

        let icon = m.type === 'ingreso' ? 'bi-arrow-down-left' : (m.type === 'gasto' ? 'bi-arrow-up-right' : 'bi-arrow-left-right');
        let subtext = acc ? acc.name : 'Cuenta';
        if (m.type === 'transferencia' && destAcc) {
            subtext = `${acc ? acc.name : ''} → ${destAcc.name}`;
        } else if (cat) {
            subtext = `${cat.name} • ${acc ? acc.name : ''}`;
        }

        const sign = m.type === 'ingreso' ? '+' : (m.type === 'gasto' ? '-' : '⇄');

        return `
            <div class="transaction-card">
                <div class="tx-left">
                    <div class="tx-icon-wrap ${m.type}">
                        <i class="bi ${icon}"></i>
                    </div>
                    <div class="tx-info">
                        <div class="tx-title">${m.description || 'Movimiento'}</div>
                        <div class="tx-meta">${m.date} • ${subtext}</div>
                    </div>
                </div>
                <div class="tx-right">
                    <div class="tx-amount ${m.type}">${sign} ${this.formatMoney(m.amount)}</div>
                    <span class="tx-badge ${m.type}">${m.type}</span>
                </div>
            </div>
        `;
    },

    // ==========================================
    // 2. LIBRO DIARIO / MOVIMIENTOS
    // ==========================================
    renderMovimientos() {
        const movements = window.AppDB.getAll('movements');
        const categories = window.AppDB.getAll('categories');
        const accounts = window.AppDB.getAll('accounts');
        const list = document.getElementById('movementsFullList');

        if (!list) return;

        if (movements.length === 0) {
            list.innerHTML = `<div class="p-6 text-center text-gray-400 text-sm">No hay movimientos en el Libro Diario. Presiona el botón + para registrar uno.</div>`;
            return;
        }

        list.innerHTML = movements.map(m => `
            <div class="transaction-card">
                <div class="tx-left">
                    <div class="tx-icon-wrap ${m.type}">
                        <i class="bi ${m.type === 'ingreso' ? 'bi-arrow-down-left' : (m.type === 'gasto' ? 'bi-arrow-up-right' : 'bi-arrow-left-right')}"></i>
                    </div>
                    <div class="tx-info">
                        <div class="tx-title">${m.description || 'Sin descripción'}</div>
                        <div class="tx-meta">${m.date} ${m.reference ? `• Ref: ${m.reference}` : ''}</div>
                    </div>
                </div>
                <div class="tx-right">
                    <div class="tx-amount ${m.type}">${m.type === 'ingreso' ? '+' : (m.type === 'gasto' ? '-' : '⇄')} ${this.formatMoney(m.amount)}</div>
                    <button class="btn-delete-tx text-xs text-rose-400 mt-1 bg-transparent border-0 cursor-pointer" onclick="AppController.deleteMovement('${m.id}')">
                        <i class="bi bi-trash"></i> Eliminar
                    </button>
                </div>
            </div>
        `).join('');
    },

    deleteMovement(id) {
        if (confirm('¿Deseas eliminar esta transacción? Los saldos de las cuentas se recalcularán automáticamente.')) {
            window.AppDB.delete('movements', id, 'Eliminación manual de transacción');
            this.showToast('Transacción eliminada y saldos actualizados.', 'success');
            this.renderCurrentView();
        }
    },

    // ==========================================
    // 3. CUENTAS & BANCOS
    // ==========================================
    renderCuentas() {
        const accounts = window.AppDB.getAll('accounts');
        const container = document.getElementById('cuentasFullList');
        if (!container) return;

        container.innerHTML = accounts.map(acc => `
            <div class="card-premium">
                <div style="display: flex; justify-content: space-between; align-items: flex-start;">
                    <div>
                        <div style="display: flex; align-items: center; gap: 8px;">
                            <span style="display: inline-block; width: 10px; height: 10px; border-radius: 50%; background: ${acc.color || '#10b981'};"></span>
                            <h4 style="font-size: 15px; font-weight: 700; color: #ffffff;">${acc.name}</h4>
                        </div>
                        <div style="font-size: 11px; color: var(--text-dim); margin-top: 4px;">
                            Tipo: <strong style="text-transform: capitalize;">${acc.type}</strong> • No: ${acc.accountNumber || 'N/A'}
                        </div>
                    </div>
                    <div style="text-align: right;">
                        <div style="font-size: 16px; font-weight: 800; color: #34d399;">${this.formatMoney(acc.currentBalance)}</div>
                        <div style="font-size: 10px; color: var(--text-muted);">Saldo Inicial: ${this.formatMoney(acc.initialBalance)}</div>
                    </div>
                </div>
            </div>
        `).join('');
    },

    // ==========================================
    // 4. CARTERA & PRÉSTAMOS POR COBRAR
    // ==========================================
    renderCartera() {
        const cartera = window.AppDB.getAll('cartera');
        const container = document.getElementById('carteraFullList');
        if (!container) return;

        const totalPorCobrar = cartera.reduce((s, c) => s + (c.status !== 'pagado' ? Number(c.balance || 0) : 0), 0);
        document.getElementById('carteraTotalCobrar').textContent = this.formatMoney(totalPorCobrar);

        if (cartera.length === 0) {
            container.innerHTML = `<div class="p-6 text-center text-gray-400 text-sm">No hay préstamos otorgados registrados en cartera.</div>`;
            return;
        }

        container.innerHTML = cartera.map(c => `
            <div class="card-premium">
                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 8px;">
                    <div>
                        <h4 style="font-size: 14px; font-weight: 700; color: #ffffff;">${c.clientName}</h4>
                        <div style="font-size: 11px; color: var(--text-dim);">${c.clientPhone ? `Tel: ${c.clientPhone} • ` : ''}Doc: ${c.clientDocument || 'S/N'}</div>
                    </div>
                    <span class="status-chip ${c.status === 'pagado' ? 'success' : (c.status === 'mora' ? 'danger' : 'warning')}">
                        ${c.status === 'pagado' ? 'Completado' : (c.status === 'mora' ? 'En Mora' : 'Al Día')}
                    </span>
                </div>
                <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 8px; background: #0b1120; padding: 10px; border-radius: var(--radius-sm); margin-bottom: 10px;">
                    <div>
                        <div style="font-size: 10px; color: var(--text-muted);">Saldo Pendiente</div>
                        <div style="font-size: 14px; font-weight: 800; color: #38bdf8;">${this.formatMoney(c.balance)}</div>
                    </div>
                    <div>
                        <div style="font-size: 10px; color: var(--text-muted);">Total Préstamo</div>
                        <div style="font-size: 13px; font-weight: 600; color: #ffffff;">${this.formatMoney(c.totalAmount)}</div>
                    </div>
                </div>
                ${c.status !== 'pagado' ? `
                    <button class="btn-secondary-mobile" style="font-size: 12px; padding: 8px;" onclick="AppController.openAbonoModal('${c.id}')">
                        <i class="bi bi-cash-stack text-emerald-400"></i> Registrar Abono de Cuota
                    </button>
                ` : ''}
            </div>
        `).join('');
    },

    openAbonoModal(loanId) {
        const loan = window.AppDB.getById('cartera', loanId);
        if (!loan) return;
        const amount = prompt(`Registrar Abono para ${loan.clientName}\nSaldo pendiente: ${this.formatMoney(loan.balance)}\n\nIngresa el valor del abono:`);
        if (amount && !isNaN(amount) && Number(amount) > 0) {
            const abonoVal = Number(amount);
            const newBal = Math.max(0, loan.balance - abonoVal);
            const accounts = window.AppDB.getAll('accounts');
            const defaultAcc = accounts[0]?.id;

            loan.payments.push({
                id: `pay_${Date.now()}`,
                date: new Date().toISOString().split('T')[0],
                amount: abonoVal,
                accountId: defaultAcc,
                note: "Abono registrado desde app móvil"
            });

            loan.balance = newBal;
            if (newBal === 0) loan.status = 'pagado';

            // Crear movimiento de ingreso en el Libro Diario
            window.AppDB.insert('movements', {
                date: new Date().toISOString().split('T')[0],
                type: 'ingreso',
                amount: abonoVal,
                accountId: defaultAcc,
                categoryId: 'cat_2',
                description: `Cobro cuota cartera: ${loan.clientName}`,
                reference: `ABN-${loanId.substring(0, 5)}`
            }, `Abono de cuota a préstamo ${loan.clientName}`);

            window.AppDB.update('cartera', loan.id, loan, `Abono a cartera de ${loan.clientName}`);
            this.showToast(`Abono de ${this.formatMoney(abonoVal)} registrado con éxito.`);
            this.renderCurrentView();
        }
    },

    // ==========================================
    // 5. DEUDAS POR PAGAR
    // ==========================================
    renderDeudas() {
        const debts = window.AppDB.getAll('debts');
        const container = document.getElementById('deudasFullList');
        if (!container) return;

        const totalDeudas = debts.reduce((s, d) => s + (d.status !== 'pagada' ? Number(d.balance || 0) : 0), 0);
        document.getElementById('deudasTotalPagar').textContent = this.formatMoney(totalDeudas);

        if (debts.length === 0) {
            container.innerHTML = `<div class="p-6 text-center text-gray-400 text-sm">No tienes deudas activas registradas. ¡Excelente salud financiera!</div>`;
            return;
        }

        container.innerHTML = debts.map(d => `
            <div class="card-premium">
                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 8px;">
                    <div>
                        <h4 style="font-size: 14px; font-weight: 700; color: #ffffff;">${d.creditorName}</h4>
                        <div style="font-size: 11px; color: var(--text-dim);">Vence: ${d.dueDate || 'Sin fecha'} • Tipo: ${d.creditorType}</div>
                    </div>
                    <span class="status-chip ${d.status === 'pagada' ? 'success' : 'danger'}">
                        ${d.status === 'pagada' ? 'Cancelada' : 'Activa'}
                    </span>
                </div>
                <div style="display: flex; justify-content: space-between; align-items: center; background: #0b1120; padding: 10px; border-radius: var(--radius-sm); margin-bottom: 10px;">
                    <div>
                        <div style="font-size: 10px; color: var(--text-muted);">Saldo Deuda</div>
                        <div style="font-size: 15px; font-weight: 800; color: #f87171;">${this.formatMoney(d.balance)}</div>
                    </div>
                    <div style="text-align: right;">
                        <div style="font-size: 10px; color: var(--text-muted);">Pago Mínimo</div>
                        <div style="font-size: 13px; font-weight: 600; color: #ffffff;">${this.formatMoney(d.minPayment)}</div>
                    </div>
                </div>
                ${d.status !== 'pagada' ? `
                    <button class="btn-secondary-mobile" style="font-size: 12px; padding: 8px;" onclick="AppController.openAmortizarModal('${d.id}')">
                        <i class="bi bi-credit-card text-rose-400"></i> Amortizar / Pagar Deuda
                    </button>
                ` : ''}
            </div>
        `).join('');
    },

    openAmortizarModal(debtId) {
        const debt = window.AppDB.getById('debts', debtId);
        if (!debt) return;
        const amount = prompt(`Pagar deuda a ${debt.creditorName}\nSaldo restante: ${this.formatMoney(debt.balance)}\n\nIngresa el monto a pagar:`);
        if (amount && !isNaN(amount) && Number(amount) > 0) {
            const payVal = Number(amount);
            const newBal = Math.max(0, debt.balance - payVal);
            const accounts = window.AppDB.getAll('accounts');
            const defaultAcc = accounts[0]?.id;

            debt.payments.push({
                id: `pay_d_${Date.now()}`,
                date: new Date().toISOString().split('T')[0],
                amount: payVal,
                accountId: defaultAcc
            });

            debt.balance = newBal;
            if (newBal === 0) debt.status = 'pagada';

            // Crear movimiento de gasto en el Libro Diario
            window.AppDB.insert('movements', {
                date: new Date().toISOString().split('T')[0],
                type: 'gasto',
                amount: payVal,
                accountId: defaultAcc,
                categoryId: 'cat_11',
                description: `Amortización deuda: ${debt.creditorName}`,
                reference: `PAG-${debtId.substring(0, 5)}`
            }, `Pago / amortización de deuda ${debt.creditorName}`);

            window.AppDB.update('debts', debt.id, debt, `Amortización de deuda ${debt.creditorName}`);
            this.showToast(`Pago de ${this.formatMoney(payVal)} aplicado a la deuda.`);
            this.renderCurrentView();
        }
    },

    // ==========================================
    // 6. GASTOS FIJOS
    // ==========================================
    renderGastosFijos() {
        const fixed = window.AppDB.getAll('fixedExpenses');
        const container = document.getElementById('gastosFijosFullList');
        if (!container) return;

        const totalMes = fixed.reduce((s, f) => s + Number(f.amount || 0), 0);
        document.getElementById('gastosFijosTotalMes').textContent = this.formatMoney(totalMes);

        container.innerHTML = fixed.map(f => `
            <div class="card-premium">
                <div style="display: flex; justify-content: space-between; align-items: center;">
                    <div>
                        <h4 style="font-size: 14px; font-weight: 700; color: #ffffff;">${f.name}</h4>
                        <div style="font-size: 11px; color: var(--text-dim);">Día de pago sugerido: ${f.dueDay} de cada mes</div>
                    </div>
                    <div style="text-align: right;">
                        <div style="font-size: 14px; font-weight: 800; color: #f87171;">${this.formatMoney(f.amount)}</div>
                        <span class="status-chip ${f.status === 'pagado' ? 'success' : 'warning'}" style="margin-top: 4px;">
                            ${f.status === 'pagado' ? 'Pagado este mes' : 'Pendiente'}
                        </span>
                    </div>
                </div>
            </div>
        `).join('');
    },

    // ==========================================
    // 7. VEHÍCULOS & MANTENIMIENTO
    // ==========================================
    renderVehiculos() {
        const logs = window.AppDB.getAll('vehicleLogs');
        const container = document.getElementById('vehiculosFullList');
        if (!container) return;

        if (logs.length === 0) {
            container.innerHTML = `<div class="p-6 text-center text-gray-400 text-sm">No hay registros de combustible o mantenimiento vehicular.</div>`;
            return;
        }

        container.innerHTML = logs.map(l => `
            <div class="card-premium">
                <div style="display: flex; justify-content: space-between; align-items: flex-start;">
                    <div>
                        <div style="display: flex; align-items: center; gap: 6px;">
                            <i class="bi bi-car-front-fill text-amber-400"></i>
                            <h4 style="font-size: 14px; font-weight: 700; color: #ffffff;">${l.vehicleName} (${l.vehiclePlate})</h4>
                        </div>
                        <div style="font-size: 11px; color: var(--text-dim); margin-top: 4px;">
                            ${l.date} • ${l.serviceType.toUpperCase()} • ${Number(l.mileage || 0).toLocaleString()} Km
                        </div>
                        ${l.notes ? `<div style="font-size: 11px; color: #cbd5e1; margin-top: 4px;">${l.notes}</div>` : ''}
                    </div>
                    <div style="text-align: right;">
                        <div style="font-size: 14px; font-weight: 800; color: #f87171;">${this.formatMoney(l.cost)}</div>
                        ${l.nextServiceMileage ? `<div style="font-size: 10px; color: #38bdf8;">Próx: ${l.nextServiceMileage.toLocaleString()} Km</div>` : ''}
                    </div>
                </div>
            </div>
        `).join('');
    },

    // ==========================================
    // 8. AUDITORÍA
    // ==========================================
    renderAuditoria() {
        const logs = window.AppDB.getAll('auditLogs');
        const container = document.getElementById('auditoriaFullList');
        if (!container) return;

        container.innerHTML = logs.map(a => `
            <div style="background: #0b1120; border: 1px solid var(--border-color); border-radius: var(--radius-sm); padding: 10px; margin-bottom: 8px;">
                <div style="display: flex; justify-content: space-between; font-size: 11px; color: var(--text-dim); margin-bottom: 4px;">
                    <span><strong style="color: #38bdf8;">${a.action}</strong> • ${a.module}</span>
                    <span>${new Date(a.timestamp).toLocaleString()}</span>
                </div>
                <div style="font-size: 12px; color: #e2e8f0;">${a.details}</div>
            </div>
        `).join('');
    },

    // ==========================================
    // 9. CONFIGURACIÓN & BACKUP / RESTORE JSON
    // ==========================================
    renderConfiguracion() {
        const db = window.AppDB.getDatabase();
        document.getElementById('confLastUpdated').textContent = new Date(db.lastUpdated).toLocaleString();
        document.getElementById('confAccountsCount').textContent = db.accounts.length;
        document.getElementById('confMovementsCount').textContent = db.movements.length;
        document.getElementById('confCarteraCount').textContent = db.cartera.length;
        document.getElementById('confDebtsCount').textContent = db.debts.length;
    },

    bindBackupRestore() {
        // Exportar Base de Datos JSON a archivo
        const exportBtn = document.getElementById('btnExportJSON');
        if (exportBtn) {
            exportBtn.addEventListener('click', () => {
                const blob = window.AppDB.exportJSONBlob();
                const nowStr = new Date().toISOString().replace(/[:.]/g, '-').substring(0, 19);
                const fileName = `finanzas_backup_${nowStr}.json`;

                const a = document.createElement('a');
                a.href = URL.createObjectURL(blob);
                a.download = fileName;
                document.body.appendChild(a);
                a.click();
                document.body.removeChild(a);
                URL.revokeObjectURL(a.href);

                this.showToast('Copia de seguridad JSON descargada al almacenamiento.');
            });
        }

        // Importar Base de Datos JSON desde archivo
        const importInput = document.getElementById('inputImportJSON');
        if (importInput) {
            importInput.addEventListener('change', (e) => {
                const file = e.target.files[0];
                if (!file) return;

                const reader = new FileReader();
                reader.onload = (event) => {
                    const content = event.target.result;
                    const res = window.AppDB.importJSON(content);
                    if (res.success) {
                        this.showToast(res.message, 'success');
                        this.renderCurrentView();
                    } else {
                        this.showToast(res.message, 'error');
                    }
                };
                reader.readAsText(file);
                importInput.value = '';
            });
        }

        // Reinicio de Base de Datos
        const resetBtn = document.getElementById('btnResetDB');
        if (resetBtn) {
            resetBtn.addEventListener('click', () => {
                if (confirm('ADVERTENCIA: ¿Estás seguro de que deseas restablecer la base de datos a sus valores de fábrica? Se perderán las transacciones no respaldadas.')) {
                    window.AppDB.resetDatabase();
                    this.showToast('Base de datos restablecida a los valores iniciales.');
                    this.renderCurrentView();
                }
            });
        }
    },

    // ==========================================
    // MODALES & FORMULARIOS
    // ==========================================
    bindModals() {
        // FAB abre el modal de nuevo movimiento
        const fab = document.getElementById('fabAdd');
        if (fab) {
            fab.addEventListener('click', () => {
                this.openModal('modalNewMovement');
            });
        }

        // Cerrar modales con botones de clase [data-close-modal]
        document.querySelectorAll('[data-close-modal]').forEach(btn => {
            btn.addEventListener('click', () => {
                this.closeAllModals();
            });
        });

        // Cerrar al tocar fuera de la hoja
        document.querySelectorAll('.modal-backdrop').forEach(backdrop => {
            backdrop.addEventListener('click', (e) => {
                if (e.target === backdrop) {
                    this.closeAllModals();
                }
            });
        });
    },

    openModal(modalId) {
        this.populateSelects();
        const m = document.getElementById(modalId);
        if (m) m.classList.add('open');
    },

    closeAllModals() {
        document.querySelectorAll('.modal-backdrop').forEach(m => m.classList.remove('open'));
    },

    populateSelects() {
        const accounts = window.AppDB.getAll('accounts');
        const categories = window.AppDB.getAll('categories');

        // Select de Cuentas
        const accSelects = document.querySelectorAll('.select-account-populate');
        accSelects.forEach(sel => {
            sel.innerHTML = accounts.map(a => `<option value="${a.id}">${a.name} (${this.formatMoney(a.currentBalance)})</option>`).join('');
        });

        // Select de Categorías
        const catSelect = document.getElementById('txCategorySelect');
        if (catSelect) {
            const txType = document.getElementById('txTypeSegment')?.querySelector('.segment-btn.active')?.getAttribute('data-type') || 'ingreso';
            const filteredCats = categories.filter(c => c.type === txType);
            catSelect.innerHTML = filteredCats.map(c => `<option value="${c.id}">${c.name}</option>`).join('');
        }
    },

    bindForms() {
        // Toggle tipo en nuevo movimiento (Ingreso / Gasto / Transferencia)
        const typeButtons = document.querySelectorAll('#txTypeSegment .segment-btn');
        typeButtons.forEach(btn => {
            btn.addEventListener('click', () => {
                typeButtons.forEach(b => b.classList.remove('active'));
                btn.classList.add('active');
                const type = btn.getAttribute('data-type');

                const destGroup = document.getElementById('groupDestAccount');
                const catGroup = document.getElementById('groupCategory');
                
                if (type === 'transferencia') {
                    if (destGroup) destGroup.style.display = 'block';
                    if (catGroup) catGroup.style.display = 'none';
                } else {
                    if (destGroup) destGroup.style.display = 'none';
                    if (catGroup) catGroup.style.display = 'block';
                }
                this.populateSelects();
            });
        });

        // Submit Nuevo Movimiento
        const formTx = document.getElementById('formNewMovement');
        if (formTx) {
            formTx.addEventListener('submit', (e) => {
                e.preventDefault();
                const type = document.querySelector('#txTypeSegment .segment-btn.active').getAttribute('data-type');
                const amount = Number(document.getElementById('txAmount').value);
                const accountId = document.getElementById('txAccountSelect').value;
                const destinationAccountId = type === 'transferencia' ? document.getElementById('txDestAccountSelect').value : null;
                const categoryId = type !== 'transferencia' ? document.getElementById('txCategorySelect').value : null;
                const description = document.getElementById('txDescription').value;
                const reference = document.getElementById('txReference').value;
                const date = document.getElementById('txDate').value || new Date().toISOString().split('T')[0];

                if (!amount || amount <= 0) {
                    alert('Por favor ingresa un monto válido mayor a 0');
                    return;
                }

                if (type === 'transferencia' && accountId === destinationAccountId) {
                    alert('La cuenta de origen y destino no pueden ser iguales.');
                    return;
                }

                window.AppDB.insert('movements', {
                    date,
                    type,
                    amount,
                    accountId,
                    destinationAccountId,
                    categoryId,
                    description,
                    reference
                }, `Movimiento de ${type} por ${this.formatMoney(amount)}`);

                this.showToast('¡Transacción registrada y guardada en JSON local!', 'success');
                formTx.reset();
                document.getElementById('txDate').value = new Date().toISOString().split('T')[0];
                this.closeAllModals();
                this.renderCurrentView();
            });
        }

        // Form Nueva Cuenta
        const formAcc = document.getElementById('formNewAccount');
        if (formAcc) {
            formAcc.addEventListener('submit', (e) => {
                e.preventDefault();
                const name = document.getElementById('accName').value;
                const type = document.getElementById('accType').value;
                const accountNumber = document.getElementById('accNumber').value;
                const initialBalance = Number(document.getElementById('accInitBal').value || 0);
                const color = document.getElementById('accColor').value;

                window.AppDB.insert('accounts', {
                    name,
                    type,
                    accountNumber,
                    initialBalance,
                    currentBalance: initialBalance,
                    color,
                    isSystem: false
                }, `Creación de cuenta ${name}`);

                this.showToast(`Cuenta ${name} creada exitosamente.`);
                formAcc.reset();
                this.closeAllModals();
                this.renderCurrentView();
            });
        }

        // Form Nuevo Préstamo de Cartera
        const formCart = document.getElementById('formNewCartera');
        if (formCart) {
            formCart.addEventListener('submit', (e) => {
                e.preventDefault();
                const clientName = document.getElementById('cartClientName').value;
                const clientDocument = document.getElementById('cartClientDoc').value;
                const clientPhone = document.getElementById('cartClientPhone').value;
                const principalAmount = Number(document.getElementById('cartPrincipal').value);
                const interestRate = Number(document.getElementById('cartRate').value || 0);
                const termMonths = Number(document.getElementById('cartTerm').value || 1);
                const frequency = document.getElementById('cartFreq').value;
                const sourceAccId = document.getElementById('cartSourceAccount').value;

                const totalInterest = principalAmount * (interestRate / 100) * termMonths;
                const totalAmount = principalAmount + totalInterest;

                // 1. Insertar en Cartera
                window.AppDB.insert('cartera', {
                    clientName,
                    clientDocument,
                    clientPhone,
                    principalAmount,
                    interestRate,
                    termMonths,
                    frequency,
                    startDate: new Date().toISOString().split('T')[0],
                    totalAmount,
                    balance: totalAmount,
                    status: 'al_dia',
                    payments: []
                }, `Desembolso de préstamo a ${clientName}`);

                // 2. Registrar egreso en Libro Diario si se seleccionó cuenta de desembolso
                if (sourceAccId) {
                    window.AppDB.insert('movements', {
                        date: new Date().toISOString().split('T')[0],
                        type: 'gasto',
                        amount: principalAmount,
                        accountId: sourceAccId,
                        categoryId: 'cat_2',
                        description: `Desembolso préstamo cartera: ${clientName}`,
                        reference: `PREST-${Date.now().toString().substring(8)}`
                    }, `Desembolso cartera ${clientName}`);
                }

                this.showToast(`Préstamo a ${clientName} registrado con éxito.`);
                formCart.reset();
                this.closeAllModals();
                this.renderCurrentView();
            });
        }
    }
};

window.AppController = AppController;
