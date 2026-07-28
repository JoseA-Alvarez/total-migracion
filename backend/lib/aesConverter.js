const JSZip = require('jszip');
const { parseDecimalComma } = require('./csvUtils');

function formatDateDDMMYYYY(dateStr) {
  if (!dateStr) return '';
  const parts = String(dateStr).split('-');
  if (parts.length !== 3) return '';
  const [year, month, day] = parts;
  return `${day}-${month}-${year}`;
}

/** Puerto literal de la construccion de fila/cabecera de ConvertAesCsv. */
function buildExportacionCsv(exportacion, cliente, remitente) {
  const expedidorNombre = (cliente && cliente.nombre) || '';
  const expedidorNif = (cliente && cliente.nif) || '';
  const expedidorDireccion = (cliente && cliente.direccion) || '';
  const expedidorCodigoPostalEspana = (cliente && cliente.codigo_postal_espana) || '';
  const expedidorLocalidad = (cliente && cliente.localidad) || '';
  const expedidorPais = (cliente && cliente.pais) || '';

  const destinatarioNombre = (remitente && remitente.nombre) || '';
  const destinatarioEori = (remitente && remitente.eori) || '';
  const destinatarioDireccion = (remitente && remitente.direccion) || '';
  const destinatarioCodigoPostal = (remitente && remitente.codigo_postal) || '';
  const destinatarioLocalidad = (remitente && remitente.localidad) || '';
  const destinatarioPais = (remitente && remitente.pais) || '';

  const partidas = exportacion.partidas || [];

  const bultos = partidas.reduce(
    (sum, p) => sum + (p.embalajes || []).reduce((s, e) => s + parseInt(e.cantidad, 10) || 0, 0),
    0
  );
  const totalGrossWeight = partidas.reduce((sum, p) => sum + parseDecimalComma(p.masa_bruta), 0);
  const totalNetWeight = partidas.reduce((sum, p) => sum + parseDecimalComma(p.masa_neta), 0);
  const referencia = exportacion.numero_referencia_c7 || '';
  const totalPrice = partidas.reduce((sum, p) => sum + parseDecimalComma(p.cantidad_divisas), 0);

  const lines = [];

  const cabecera =
    `1;E;EX;A Normal;;2911;${expedidorNombre};${expedidorNif};${expedidorDireccion};${expedidorCodigoPostalEspana};${expedidorLocalidad};${expedidorPais};${destinatarioNombre};` +
    `${destinatarioEori};${destinatarioDireccion};${destinatarioCodigoPostal};${destinatarioLocalidad};${destinatarioPais};ES;XL;;0;CIF;MELILLA;` +
    `M/N RUSADIR;CY;EUROS;11;1 Maritimo;ES002911;ES002941;AGPTLS;${bultos};${totalGrossWeight};${totalNetWeight};${referencia};ESA11364015;` +
    `${totalPrice};;ESA11364015;;;;;;;;;;;;;;;;;;;;;;;;ES;;;11`;

  lines.push(cabecera);

  for (const partida of partidas) {
    const cantidadBultos = (partida.embalajes || []).reduce((s, e) => s + (parseInt(e.cantidad, 10) || 0), 0);

    const row =
      `${cantidadBultos};${partida.masa_bruta};${partida.masa_neta};${partida.descripcion_mercancia};${partida.tipo_unidades_adicionales};` +
      `${partida.cantidad_unidades_adicionales};${partida.codigo_nc};${partida.cantidad_divisas};;ES;${partida.provincia_origen};;;10.00;;;;`;

    let documentosRow = '';
    for (const documento of partida.documentos || []) {
      const fecha = formatDateDDMMYYYY(documento.fecha);
      documentosRow += `${documento.codigo_documento};${documento.numero};${fecha};`;
    }

    lines.push(row + documentosRow);
  }

  return lines.join('\n');
}

/** Construye un zip con un CSV por cada exportacion, igual que ConvertAesCsv. */
async function buildAesZip(root) {
  const zip = new JSZip();
  const exportaciones = (root && root.duas && root.duas.exportaciones) || [];

  exportaciones.forEach((exportacion, index) => {
    const cliente = ((root && root.clientes) || []).find((c) => c.id === exportacion.cliente_id);
    const remitente = ((root && root.remitentes) || []).find((c) => c.id === exportacion.remitente_id);
    const csvContent = buildExportacionCsv(exportacion, cliente, remitente);
    zip.file(`expediente_${index}.csv`, csvContent);
  });

  return zip.generateAsync({ type: 'nodebuffer' });
}

module.exports = { buildAesZip };
