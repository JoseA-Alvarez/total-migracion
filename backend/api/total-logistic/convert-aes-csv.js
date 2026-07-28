const { parseMultipartFile } = require('../../lib/multipart');
const { requireAuth } = require('../../lib/auth');
const { buildAesZip } = require('../../lib/aesConverter');

module.exports = async function handler(req, res) {
  if (req.method !== 'POST') {
    res.status(405).json({ error: 'Metodo no permitido' });
    return;
  }

  if (!requireAuth(req, res)) return;

  try {
    const { buffer } = await parseMultipartFile(req, 'file');
    const base64 = buffer.toString('utf-8').trim();
    const jsonBuffer = Buffer.from(base64, 'base64');
    const root = JSON.parse(jsonBuffer.toString('utf-8'));

    const zipBuffer = await buildAesZip(root);

    const today = new Date().toISOString().slice(0, 10);

    res.setHeader('Content-Type', 'application/zip');
    res.setHeader('Content-Disposition', `attachment; filename="Dateien Exportieren_${today}.zip"`);
    res.status(200).send(zipBuffer);
  } catch (err) {
    console.error(err);
    res.status(500).json({ error: 'Error al procesar el fichero aes' });
  }
};
