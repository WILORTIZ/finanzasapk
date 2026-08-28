/**
 * Motor de Base de Datos Local JSON - Finanzas APK
 * Willian S.A.S. | Almacenamiento Autónomo 100% Offline
 */

const DB_KEY = 'FINANZAS_LOCAL_DB_V1';

const DEFAULT_DB_STATE = {
    version: "1.0.0",
    lastUpdated: new Date().toISOString(),
    settings: {
        appName: "Finanzas Willian S.A.S.",
        currency: "COP",
        currencySymbol: "$",
        dateFormat: "YYYY-MM-DD",
        backupFrequency: "semanal"
    },
    accounts: [
        { id: "acc_1", name: "Caja General / Efectivo", type: "efectivo", accountNumber: "EF-001", initialBalance: 500000, currentBalance: 500000, color: "#10b981", isSystem: true, createdAt: new Date().toISOString() },
        { id: "acc_2", name: "Bancolombia Principal", type: "banco", accountNumber: "9204-1234-56", initialBalance: 2500000, currentBalance: 2500000, color: "#3b82f6", isSystem: true, createdAt: new Date().toISOString() },
        { id: "acc_3", name: "Nequi Empresarial", type: "digital", accountNumber: "310-000-0000", initialBalance: 850000, currentBalance: 850000, color: "#8b5cf6", isSystem: false, createdAt: new Date().toISOString() },
        { id: "acc_4", name: "Daviplata Reserva", type: "digital", accountNumber: "320-111-2222", initialBalance: 300000, currentBalance: 300000, color: "#ec4899", isSystem: false, createdAt: new Date().toISOString() }
    ],
    categories: [
        { id: "cat_1", name: "Ventas & Servicios", type: "ingreso", icon: "bi-cash-coin", color: "#10b981" },
        { id: "cat_2", name: "Cobro de Cartera / Intereses", type: "ingreso", icon: "bi-graph-up-arrow", color: "#06b6d4" },
        { id: "cat_3", name: "Honorarios Profesionales", type: "ingreso", icon: "bi-briefcase-fill", color: "#3b82f6" },
        { id: "cat_4", name: "Otros Ingresos", type: "ingreso", icon: "bi-plus-circle-fill", color: "#6366f1" },
        
        { id: "cat_5", name: "Nómina & Sueldos", type: "gasto", icon: "bi-people-fill", color: "#ef4444" },
        { id: "cat_6", name: "Servicios Públicos & Internet", type: "gasto", icon: "bi-lightning-charge-fill", color: "#f59e0b" },
        { id: "cat_7", name: "Arriendos & Locales", type: "gasto", icon: "bi-building-fill", color: "#e11d48" },
        { id: "cat_8", name: "Mantenimiento & Vehículos", type: "gasto", icon: "bi-car-front-fill", color: "#d97706" },
        { id: "cat_9", name: "Suministros & Papelería", type: "gasto", icon: "bi-cart-check-fill", color: "#8b5cf6" },
        { id: "cat_10", name: "Impuestos & Tasas", type: "gasto", icon: "bi-shield-shaded", color: "#64748b" },
        { id: "cat_11", name: "Gastos Financieros & Intereses", type: "gasto", icon: "bi-bank2", color: "#dc2626" },
        { id: "cat_12", name: "Alimentación & Viáticos", type: "gasto", icon: "bi-cup-hot-fill", color: "#059669" }
    ],
    movements: [
        {
            id: "mov_1",
            date: new Date(Date.now() - 2 * 86400000).toISOString().split('T')[0],
            type: "ingreso",
            amount: 1200000,
            accountId: "acc_2",
            destinationAccountId: null,
            categoryId: "cat_1",
            description: "Servicio de auditoría financiera cliente Corporativo",
            reference: "FAC-1082",
            createdAt: new Date(Date.now() - 2 * 86400000).toISOString()
        },
        {
            id: "mov_2",
            date: new Date(Date.now() - 1 * 86400000).toISOString().split('T')[0],
            type: "gasto",
            amount: 180000,
            accountId: "acc_1",
            destinationAccountId: null,
            categoryId: "cat_6",
            description: "Pago servicio de energía e internet oficina",
            reference: "REC-4920",
            createdAt: new Date(Date.now() - 1 * 86400000).toISOString()
        },
        {
            id: "mov_3",
            date: new Date().toISOString().split('T')[0],
            type: "transferencia",
            amount: 200000,
            accountId: "acc_2",
            destinationAccountId: "acc_3",
            categoryId: null,
            description: "Traslado de fondos para gastos operativos Nequi",
            reference: "TRF-003",
            createdAt: new Date().toISOString()
        }
    ],
    cartera: [
        {
            id: "cart_1",
            clientName: "Distribuciones Los Andes",
            clientDocument: "900.842.110-3",
            clientPhone: "315-789-4411",
            principalAmount: 4000000,
            interestRate: 2.5,
            termMonths: 4,
            frequency: "mensual",
            startDate: new Date(Date.now() - 30 * 86400000).toISOString().split('T')[0],
            totalAmount: 4400000,
            balance: 3300000,
            status: "al_dia",
            notes: "Préstamo comercial con garantía de pagaré firmado",
            payments: [
                {
                    id: "pay_c_1",
                    date: new Date(Date.now() - 5 * 86400000).toISOString().split('T')[0],
                    amount: 1100000,
                    principal: 1000000,
                    interest: 100000,
                    accountId: "acc_2",
                    note: "Abono cuota 1 de 4"
                }
            ],
            createdAt: new Date(Date.now() - 30 * 86400000).toISOString()
        },
        {
            id: "cart_2",
            clientName: "Juan Camilo Mendoza",
            clientDocument: "1.098.342.112",
            clientPhone: "320-456-7890",
            principalAmount: 1500000,
            interestRate: 3.0,
            termMonths: 3,
            frequency: "quincenal",
            startDate: new Date(Date.now() - 15 * 86400000).toISOString().split('T')[0],
            totalAmount: 1635000,
            balance: 1635000,
            status: "al_dia",
            notes: "Préstamo personal para libre inversión",
            payments: [],
            createdAt: new Date(Date.now() - 15 * 86400000).toISOString()
        }
    ],
    debts: [
        {
            id: "debt_1",
            creditorName: "Banco de Bogotá - Crédito Libre",
            creditorType: "banco",
            principalAmount: 5000000,
            interestRate: 1.8,
            balance: 3200000,
            dueDate: new Date(Date.now() + 12 * 86400000).toISOString().split('T')[0],
            minPayment: 380000,
            status: "activa",
            notes: "Línea de crédito rotativo empresarial",
            payments: [
                {
                    id: "pay_d_1",
                    date: new Date(Date.now() - 18 * 86400000).toISOString().split('T')[0],
                    amount: 450000,
                    accountId: "acc_2",
                    note: "Pago cuota mensual anticipada"
                }
            ],
            createdAt: new Date(Date.now() - 60 * 86400000).toISOString()
        }
    ],
    fixedExpenses: [
        {
            id: "fx_1",
            name: "Arriendo Oficina Principal",
            categoryId: "cat_7",
            amount: 1200000,
            dueDay: 5,
            frequency: "mensual",
            status: "pagado",
            lastPaidMonth: new Date().toISOString().substring(0, 7),
            notes: "Contrato inmobiliario vigente hasta Diciembre",
            createdAt: new Date().toISOString()
        },
        {
            id: "fx_2",
            name: "Fibra Óptica & Telefonía",
            categoryId: "cat_6",
            amount: 145000,
            dueDay: 18,
            frequency: "mensual",
            status: "pendiente",
            lastPaidMonth: "",
            notes: "Plan corporativo 500 Mbps",
            createdAt: new Date().toISOString()
        },
        {
            id: "fx_3",
            name: "Software Contable & Hosting",
            categoryId: "cat_9",
            amount: 95000,
            dueDay: 25,
            frequency: "mensual",
            status: "pendiente",
            lastPaidMonth: "",
            notes: "Licencia en la nube y respaldos",
            createdAt: new Date().toISOString()
        }
    ],
    vehicleLogs: [
        {
            id: "veh_1",
            vehiclePlate: "WHX-920",
            vehicleName: "Camioneta D-Max 4x4",
            date: new Date(Date.now() - 7 * 86400000).toISOString().split('T')[0],
            mileage: 48500,
            serviceType: "aceite",
            cost: 260000,
            provider: "Lubricentro Especializado",
            notes: "Cambio de aceite sintético 5W-30 + filtros de aceite y aire",
            nextServiceMileage: 58500,
            createdAt: new Date(Date.now() - 7 * 86400000).toISOString()
        },
        {
            id: "veh_2",
            vehiclePlate: "WHX-920",
            vehicleName: "Camioneta D-Max 4x4",
            date: new Date(Date.now() - 2 * 86400000).toISOString().split('T')[0],
            mileage: 48850,
            serviceType: "combustible",
            cost: 180000,
            provider: "Estación Terpel Norte",
            notes: "Tanqueada completa diésel",
            nextServiceMileage: null,
            createdAt: new Date(Date.now() - 2 * 86400000).toISOString()
        }
    ],
    auditLogs: [
        {
            id: "aud_1",
            timestamp: new Date().toISOString(),
            action: "INICIALIZACION",
            module: "SISTEMA",
            details: "Base de datos local JSON instalada exitosamente en el dispositivo móvil.",
            user: "Administrador Willian"
        }
    ]
};

class LocalJSONDatabase {
    constructor() {
        this.db = null;
        this.init();
    }

    init() {
        try {
            const raw = localStorage.getItem(DB_KEY);
            if (!raw) {
                console.log("[DB] Inicializando nueva base de datos JSON local...");
                this.db = JSON.parse(JSON.stringify(DEFAULT_DB_STATE));
                this.save();
            } else {
                this.db = JSON.parse(raw);
                this.migrateIfNeeded();
            }
            this.recalculateAllBalances();
        } catch (e) {
            console.error("[DB] Error leyendo base de datos local, restableciendo:", e);
            this.db = JSON.parse(JSON.stringify(DEFAULT_DB_STATE));
            this.save();
        }
    }

    migrateIfNeeded() {
        let modified = false;
        for (const key of Object.keys(DEFAULT_DB_STATE)) {
            if (!this.db[key]) {
                this.db[key] = Array.isArray(DEFAULT_DB_STATE[key]) ? [] : { ...DEFAULT_DB_STATE[key] };
                modified = true;
            }
        }
        if (modified) {
            this.save();
        }
    }

    save() {
        this.db.lastUpdated = new Date().toISOString();
        localStorage.setItem(DB_KEY, JSON.stringify(this.db));
    }

    getDatabase() {
        return this.db;
    }

    getAll(collection) {
        return this.db[collection] || [];
    }

    getById(collection, id) {
        return (this.db[collection] || []).find(item => item.id === id) || null;
    }

    insert(collection, item, auditDetails = "") {
        if (!this.db[collection]) this.db[collection] = [];
        
        if (!item.id) {
            item.id = `${collection.substring(0, 3)}_${Date.now()}_${Math.floor(Math.random() * 1000)}`;
        }
        item.createdAt = item.createdAt || new Date().toISOString();
        
        this.db[collection].unshift(item);
        
        // Registrar en Auditoría
        this.addAudit("CREAR", collection.toUpperCase(), auditDetails || `Registro creado en ${collection} (ID: ${item.id})`);
        
        this.recalculateAllBalances();
        this.save();
        return item;
    }

    update(collection, id, updates, auditDetails = "") {
        if (!this.db[collection]) return null;
        const idx = this.db[collection].findIndex(item => item.id === id);
        if (idx === -1) return null;

        this.db[collection][idx] = {
            ...this.db[collection][idx],
            ...updates,
            updatedAt: new Date().toISOString()
        };

        this.addAudit("ACTUALIZAR", collection.toUpperCase(), auditDetails || `Registro modificado en ${collection} (ID: ${id})`);

        this.recalculateAllBalances();
        this.save();
        return this.db[collection][idx];
    }

    delete(collection, id, auditDetails = "") {
        if (!this.db[collection]) return false;
        const initialLen = this.db[collection].length;
        this.db[collection] = this.db[collection].filter(item => item.id !== id);
        
        if (this.db[collection].length !== initialLen) {
            this.addAudit("ELIMINAR", collection.toUpperCase(), auditDetails || `Registro eliminado en ${collection} (ID: ${id})`);
            this.recalculateAllBalances();
            this.save();
            return true;
        }
        return false;
    }

    addAudit(action, module, details) {
        if (!this.db.auditLogs) this.db.auditLogs = [];
        this.db.auditLogs.unshift({
            id: `aud_${Date.now()}_${Math.floor(Math.random() * 1000)}`,
            timestamp: new Date().toISOString(),
            action: action,
            module: module,
            details: details,
            user: "Willian S.A.S."
        });
        // Limitar a los últimos 500 registros para optimización móvil
        if (this.db.auditLogs.length > 500) {
            this.db.auditLogs = this.db.auditLogs.slice(0, 500);
        }
    }

    recalculateAllBalances() {
        if (!this.db.accounts) return;

        // 1. Resetear saldos al initialBalance
        const accountBalances = {};
        this.db.accounts.forEach(acc => {
            accountBalances[acc.id] = Number(acc.initialBalance || 0);
        });

        // 2. Procesar movimientos
        const movements = (this.db.movements || []).slice().sort((a, b) => new Date(a.date) - new Date(b.date));
        
        movements.forEach(m => {
            const amount = Number(m.amount || 0);
            if (m.type === 'ingreso' && m.accountId && accountBalances[m.accountId] !== undefined) {
                accountBalances[m.accountId] += amount;
            } else if (m.type === 'gasto' && m.accountId && accountBalances[m.accountId] !== undefined) {
                accountBalances[m.accountId] -= amount;
            } else if (m.type === 'transferencia') {
                if (m.accountId && accountBalances[m.accountId] !== undefined) {
                    accountBalances[m.accountId] -= amount;
                }
                if (m.destinationAccountId && accountBalances[m.destinationAccountId] !== undefined) {
                    accountBalances[m.destinationAccountId] += amount;
                }
            }
        });

        // 3. Asignar saldo actual calculado
        this.db.accounts.forEach(acc => {
            acc.currentBalance = accountBalances[acc.id] !== undefined ? accountBalances[acc.id] : Number(acc.initialBalance || 0);
        });
    }

    // Funcionalidades de Backup & Restauración JSON para el Móvil
    exportJSON() {
        this.recalculateAllBalances();
        return JSON.stringify(this.db, null, 2);
    }

    exportJSONBlob() {
        const jsonStr = this.exportJSON();
        return new Blob([jsonStr], { type: "application/json" });
    }

    importJSON(jsonString) {
        try {
            const parsed = JSON.parse(jsonString);
            if (!parsed.accounts || !parsed.movements || !parsed.categories) {
                throw new Error("El archivo no tiene el formato válido de la base de datos de Finanzas APK.");
            }
            this.db = parsed;
            this.recalculateAllBalances();
            this.addAudit("RESTAURACION", "SISTEMA", "Base de datos JSON restaurada desde copia de seguridad externa.");
            this.save();
            return { success: true, message: "Base de datos JSON restaurada con éxito." };
        } catch (e) {
            console.error("[DB Import Error]", e);
            return { success: false, message: e.message || "Error al procesar el archivo JSON." };
        }
    }

    resetDatabase() {
        this.db = JSON.parse(JSON.stringify(DEFAULT_DB_STATE));
        this.save();
        return true;
    }
}

// Instancia global del motor JSON
window.AppDB = new LocalJSONDatabase();
