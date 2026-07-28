const express = require('express');
const path = require('path');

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
