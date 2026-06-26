const fs = require('fs');
const path = require('path');

const apiBaseUrl = process.env.API_BASE_URL || 'http://localhost:5117/api';
const content = `// Gerado automaticamente pelo build — não edite manualmente em produção
window.APP_CONFIG = {
    apiBaseUrl: '${apiBaseUrl.replace(/'/g, "\\'")}'
};
`;

fs.writeFileSync(path.join(__dirname, '..', 'app-config.js'), content);
console.log('app-config.js gerado com apiBaseUrl:', apiBaseUrl);
