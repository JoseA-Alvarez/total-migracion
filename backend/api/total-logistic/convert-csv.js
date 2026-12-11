const { parseMultipartFile } = require('../../lib/multipart');
const { requireAuth } = require('../../lib/auth');
const { parseTotalLogisticCsv, groupForConvertCsv } = require('../../lib/totalLogisticInput');
const { formatEsNumber, decodeCsvBuffer } = require('../../lib/csvUtils');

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
    const grouped = groupForConvertCsv(inputs);

    if (grouped.length === 0) {
      res.status(400).json({ error: 'No se han encontrado partidas validas en el fichero' });
      return;
    }

    const totalGrossWeight = grouped.reduce((sum, i) => sum + i.grossWeight, 0);
    const totalNetWeight = grouped.reduce((sum, i) => sum + i.netWeight, 0);
    const totalPrice = grouped.reduce((sum, i) => sum + i.price, 0);

    const today = new Date();
    const todayDateFormatted = `${today.getDate()}/${today.getMonth() + 1}/${today.getFullYear()}`;
    const matricula = grouped[0].traid;

    const lines = [];
    lines.push(
      `1;E;EX;A Normal;;2911;ALDI DOS HERMANAS SUPERMERCADOS, S.L;B91405142;POLIGONO INDUSTRIAL DE LA ISLA, C/ TORRE DE LOS HERBEROS, S/N;41703;DOS HERMANAS;ES;ALDI DOS HERMANAS SUPERMERCADOS, S.L.;B91405142;AVENIDA GENERAL POLAVIEJA, 5$;52006;MELILLA;ES;ES;MELILLA;;0;EXW;SEVILLA;RUSADIR;CY;EUROS;99;1 Maritimo;ES002911;ES002911;503300;;${totalGrossWeight};${totalNetWeight};${matricula};B91405142;${formatEsNumber(totalPrice)};;;;;;;;;;;;;;;;;;;;;;;;;;ES;;;11`
    );

    for (const input of grouped) {
      if (input.price > 0) {
        lines.push(
          `0;0;${input.netWeight}; ${input.description};;;${input.taricMayorValor};${formatEsNumber(input.price)};;ES;29;;;10.00;;;;1003;;${todayDateFormatted};1833;;${todayDateFormatted};;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;`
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
