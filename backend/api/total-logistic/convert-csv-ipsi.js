const { parseMultipartFile } = require('../../lib/multipart');
const { requireAuth } = require('../../lib/auth');
const { parseTotalLogisticCsv, groupForConvertCsvIpsi } = require('../../lib/totalLogisticInput');
const { formatEsNumber, decodeCsvBuffer } = require('../../lib/csvUtils');
const { findIpsiPercentage, calculateIpsiAmount } = require('../../lib/ipsiLookup');

module.exports = async function handler(req, res) {
  if (req.method !== 'POST') {
    res.status(405).json({ error: 'Metodo no permitido' });
    return;
  }

  if (!requireAuth(req, res)) return;

  try {
    const { buffer } = await parseMultipartFile(req, 'file');
    const csvText = decodeCsvBuffer(buffer);

    const inputs = parseTotalLogisticCsv(csvText);
    const grouped = groupForConvertCsvIpsi(inputs);

    const lines = ['Codigo;Descripcion;Porcentaje;Importe;IPSI'];

    for (const input of grouped) {
      if (input.price > 0) {
        const percentage = findIpsiPercentage(input.taricNumber);
        const amount = calculateIpsiAmount(input.price, percentage);
        lines.push(
          `${input.taricNumber};${input.description};${formatEsNumber(percentage)};${formatEsNumber(input.price)};${formatEsNumber(amount)}`
        );
      }
    }

    const csvOutput = lines.join('\n') + '\n';

    res.setHeader('Content-Type', 'text/csv; charset=utf-8');
    res.setHeader('Content-Disposition', 'attachment; filename="expedientes.csv"');
    res.status(200).send(csvOutput);
  } catch (err) {
    console.error(err);
    res.status(500).json({ error: 'Error al procesar el fichero csv' });
  }
};
