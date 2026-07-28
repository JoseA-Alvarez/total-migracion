const { partidasIpsi, importesIpsi } = require('./ipsiData');

/**
 * Puerto literal del algoritmo de busqueda de porcentaje IPSI de
 * ConvertCsvIpsi: intenta con el codigo TARIC completo (8) y, si no lo
 * encuentra, va probando con menos digitos significativos rellenando con ceros.
 */
function findIpsiPercentage(taricNumber) {
  let index = partidasIpsi.indexOf(taricNumber);
  if (index !== -1) return importesIpsi[index];

  index = partidasIpsi.indexOf(taricNumber.substring(0, 6) + '00');
  if (index !== -1) return importesIpsi[index];

  index = partidasIpsi.indexOf(taricNumber.substring(0, 4) + '0000');
  if (index !== -1) return importesIpsi[index];

  index = partidasIpsi.indexOf(taricNumber.substring(0, 2) + '000000');
  if (index !== -1) return importesIpsi[index];

  return 0;
}

function calculateIpsiAmount(price, percentage) {
  return (price * percentage) / 100;
}

module.exports = { findIpsiPercentage, calculateIpsiAmount };
