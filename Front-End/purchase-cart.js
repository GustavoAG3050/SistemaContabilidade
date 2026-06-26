(function (global) {
    const lines = [];

    function lineKey(fornecedorId, nomeProduto) {
        return `${fornecedorId}::${nomeProduto}`;
    }

    function findLine(fornecedorId, nomeProduto) {
        return lines.find(l => l.fornecedorId === fornecedorId && l.nomeProduto === nomeProduto);
    }

    function addItem({ fornecedorId, fornecedorNome, fornecedorCategoria, nomeProduto, preco }) {
        const existing = findLine(fornecedorId, nomeProduto);
        if (existing) {
            existing.quantidade += 1;
        } else {
            lines.push({
                fornecedorId,
                fornecedorNome,
                fornecedorCategoria,
                nomeProduto,
                preco,
                quantidade: 1
            });
        }
        notifyChange();
    }

    function removeItem(fornecedorId, nomeProduto) {
        const existing = findLine(fornecedorId, nomeProduto);
        if (!existing) return;
        existing.quantidade -= 1;
        if (existing.quantidade <= 0) {
            const idx = lines.indexOf(existing);
            if (idx >= 0) lines.splice(idx, 1);
        }
        notifyChange();
    }

    function getTotalCount() {
        return lines.reduce((sum, l) => sum + l.quantidade, 0);
    }

    function getTotalValue() {
        return lines.reduce((sum, l) => sum + l.preco * l.quantidade, 0);
    }

    function getLines() {
        return lines.map(l => ({ ...l, subtotal: l.preco * l.quantidade }));
    }

    function getLinesByFornecedor(fornecedorId) {
        return getLines().filter(l => l.fornecedorId === fornecedorId);
    }

    function getQuantity(fornecedorId, nomeProduto) {
        const line = findLine(fornecedorId, nomeProduto);
        return line ? line.quantidade : 0;
    }

    function clear() {
        lines.length = 0;
        notifyChange();
    }

    function clearFornecedor(fornecedorId) {
        for (let i = lines.length - 1; i >= 0; i--) {
            if (lines[i].fornecedorId === fornecedorId) lines.splice(i, 1);
        }
        notifyChange();
    }

    const listeners = [];

    function onChange(callback) {
        listeners.push(callback);
    }

    function notifyChange() {
        listeners.forEach(cb => cb(getLines(), getTotalCount()));
    }

    global.PurchaseCart = {
        addItem,
        removeItem,
        getTotalCount,
        getTotalValue,
        getLines,
        getLinesByFornecedor,
        getQuantity,
        clear,
        clearFornecedor,
        onChange
    };
})(window);
