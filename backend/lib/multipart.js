const Busboy = require('busboy');

/**
 * Extrae un unico fichero (campo `fieldName`) de una peticion multipart/form-data.
 * Compatible tanto con Vercel Functions como con Express (no consume el body
 * mediante ningun middleware previo).
 */
function parseMultipartFile(req, fieldName = 'file') {
  return new Promise((resolve, reject) => {
    let busboy;
    try {
      busboy = Busboy({ headers: req.headers });
    } catch (err) {
      reject(err);
      return;
    }

    let fileBuffer = null;
    let fileName = null;
    let found = false;

    busboy.on('file', (name, stream, info) => {
      if (name !== fieldName) {
        stream.resume();
        return;
      }
      found = true;
      fileName = info && info.filename;
      const chunks = [];
      stream.on('data', (chunk) => chunks.push(chunk));
      stream.on('end', () => {
        fileBuffer = Buffer.concat(chunks);
      });
    });

    busboy.on('error', reject);
    busboy.on('finish', () => {
      if (!found || !fileBuffer) {
        reject(new Error('No se ha encontrado el fichero en la peticion'));
        return;
      }
      resolve({ buffer: fileBuffer, filename: fileName });
    });

    req.pipe(busboy);
  });
}

module.exports = { parseMultipartFile };
