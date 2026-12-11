const express = require('express');
const fs = require('fs');
const path = require('path');

function loadEnvFile(filePath) {
  if (!fs.existsSync(filePath)) return;
  const lines = fs.readFileSync(filePath, 'utf-8').split(/\r?\n/);
  for (const rawLine of lines) {
    const line = rawLine.trim();
    if (!line || line.startsWith('#')) continue;
    const eqIdx = line.indexOf('=');
    if (eqIdx <= 0) continue;
    const key = line.slice(0, eqIdx).trim();
    let val = line.slice(eqIdx + 1).trim();
    if (
      (val.startsWith('"') && val.endsWith('"')) ||
      (val.startsWith("'") && val.endsWith("'"))
    ) {
      val = val.slice(1, -1);
    }
    if (process.env[key] === undefined) {
      process.env[key] = val;
    }
  }
}

loadEnvFile(path.join(__dirname, '..', '.env'));
loadEnvFile(path.join(__dirname, '.env'));

const login = require('./api/auth/login');
const convertCsv = require('./api/total-logistic/convert-csv');
const convertCsvIpsi = require('./api/total-logistic/convert-csv-ipsi');
const convertAesCsv = require('./api/total-logistic/convert-aes-csv');

const app = express();

// express.json() ignora las peticiones cuyo Content-Type no sea JSON,
// por lo que no interfiere con las subidas multipart/form-data.
app.use(express.json());

app.post('/api/auth/login', login);
app.post('/api/total-logistic/convert-csv', convertCsv);
app.post('/api/total-logistic/convert-csv-ipsi', convertCsvIpsi);
app.post('/api/total-logistic/convert-aes-csv', convertAesCsv);

app.use(express.static(path.join(__dirname, '..', 'frontend')));

const PORT = process.env.PORT || 3000;
app.listen(PORT, () => {
  console.log(`Backend escuchando en http://localhost:${PORT}`);
});
