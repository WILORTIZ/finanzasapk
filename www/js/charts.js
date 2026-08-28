/**
 * Motor de Gráficos Financieros Autónomo (Canvas 2D - 100% Offline)
 * Finanzas APK - Willian S.A.S.
 */

const FinanceCharts = {
    // Paleta cromática ejecutiva
    colors: [
        '#10b981', '#3b82f6', '#8b5cf6', '#f59e0b', '#ec4899', 
        '#06b6d4', '#ef4444', '#14b8a6', '#6366f1', '#84cc16'
    ],

    formatMoney(amount) {
        return '$ ' + Number(amount || 0).toLocaleString('es-CO');
    },

    // 1. Gráfico de Rosca / Distribución de Gastos por Categoría
    renderExpenseDonut(canvasId, categoryData) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) return;
        const ctx = canvas.getContext('2d');
        const width = canvas.width = canvas.parentElement.clientWidth || 300;
        const height = canvas.height = 220;

        ctx.clearRect(0, 0, width, height);

        if (!categoryData || categoryData.length === 0) {
            ctx.fillStyle = '#64748b';
            ctx.font = '14px Inter, sans-serif';
            ctx.textAlign = 'center';
            ctx.fillText('Sin gastos registrados en el periodo', width / 2, height / 2);
            return;
        }

        const total = categoryData.reduce((sum, item) => sum + item.amount, 0);
        if (total === 0) {
            ctx.fillStyle = '#64748b';
            ctx.font = '14px Inter, sans-serif';
            ctx.textAlign = 'center';
            ctx.fillText('Total gastos: $ 0', width / 2, height / 2);
            return;
        }

        const centerX = width / 2;
        const centerY = height / 2;
        const radius = Math.min(centerX, centerY) - 20;
        const innerRadius = radius * 0.62;

        let startAngle = -Math.PI / 2;

        categoryData.forEach((item, index) => {
            const sliceAngle = (item.amount / total) * 2 * Math.PI;
            const endAngle = startAngle + sliceAngle;
            const color = item.color || this.colors[index % this.colors.length];

            // Dibujar arco
            ctx.beginPath();
            ctx.arc(centerX, centerY, radius, startAngle, endAngle);
            ctx.arc(centerX, centerY, innerRadius, endAngle, startAngle, true);
            ctx.closePath();
            ctx.fillStyle = color;
            ctx.shadowColor = 'rgba(0, 0, 0, 0.2)';
            ctx.shadowBlur = 4;
            ctx.fill();
            ctx.shadowBlur = 0;

            startAngle = endAngle;
        });

        // Círculo central (Efecto Donut)
        ctx.beginPath();
        ctx.arc(centerX, centerY, innerRadius - 2, 0, 2 * Math.PI);
        ctx.fillStyle = '#0f172a';
        ctx.fill();

        // Texto central
        ctx.fillStyle = '#94a3b8';
        ctx.font = '11px Inter, sans-serif';
        ctx.textAlign = 'center';
        ctx.fillText('Total Gastos', centerX, centerY - 8);

        ctx.fillStyle = '#f87171';
        ctx.font = 'bold 13px Inter, sans-serif';
        ctx.fillText(this.formatMoney(total), centerX, centerY + 12);
    },

    // 2. Gráfico de Barras: Comparativa Ingresos vs Gastos
    renderIncomeVsExpenseBars(canvasId, income, expense) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) return;
        const ctx = canvas.getContext('2d');
        const width = canvas.width = canvas.parentElement.clientWidth || 300;
        const height = canvas.height = 140;

        ctx.clearRect(0, 0, width, height);

        const maxVal = Math.max(income, expense, 1);
        const padding = 20;
        const barWidth = 48;
        const startY = height - 30;
        const chartHeight = height - 50;

        // Barra Ingresos
        const incHeight = (income / maxVal) * chartHeight;
        const incX = (width / 2) - barWidth - 15;
        
        // Gradiente Ingresos
        const incGrad = ctx.createLinearGradient(0, startY - incHeight, 0, startY);
        incGrad.addColorStop(0, '#10b981');
        incGrad.addColorStop(1, '#059669');

        ctx.fillStyle = incGrad;
        ctx.beginPath();
        ctx.roundRect(incX, startY - incHeight, barWidth, incHeight, [6, 6, 0, 0]);
        ctx.fill();

        // Barra Gastos
        const expHeight = (expense / maxVal) * chartHeight;
        const expX = (width / 2) + 15;

        // Gradiente Gastos
        const expGrad = ctx.createLinearGradient(0, startY - expHeight, 0, startY);
        expGrad.addColorStop(0, '#f87171');
        expGrad.addColorStop(1, '#dc2626');

        ctx.fillStyle = expGrad;
        ctx.beginPath();
        ctx.roundRect(expX, startY - expHeight, barWidth, expHeight, [6, 6, 0, 0]);
        ctx.fill();

        // Labels
        ctx.fillStyle = '#94a3b8';
        ctx.font = '11px Inter, sans-serif';
        ctx.textAlign = 'center';
        ctx.fillText('Ingresos', incX + (barWidth / 2), height - 12);
        ctx.fillText('Gastos', expX + (barWidth / 2), height - 12);

        // Montos sobre las barras
        ctx.fillStyle = '#34d399';
        ctx.font = 'bold 11px Inter, sans-serif';
        ctx.fillText(this.formatMoney(income), incX + (barWidth / 2), Math.max(startY - incHeight - 6, 14));

        ctx.fillStyle = '#f87171';
        ctx.fillText(this.formatMoney(expense), expX + (barWidth / 2), Math.max(startY - expHeight - 6, 14));
    }
};

window.FinanceCharts = FinanceCharts;
