/**
 * Puerto literal de `TaricNumberValidation` del backend legacy (.NET).
 * Nota: si la longitud es distinta de 10, el bucle original añade
 * (11 - longitud) ceros en vez de rellenar hasta 10 caracteres; se
 * mantiene ese comportamiento para preservar la funcionalidad exacta.
 */
function taricNumberValidation(taricNumber) {
  let value = taricNumber || '';
  if (value.length !== 10) {
    for (let i = 10 - value.length; i >= 0; i--) {
      value = '0' + value;
    }
  }
  return value;
}

/**
 * El helper original `CsvUtils.RemoveSpecialCharacters` no estaba disponible
 * en el codigo fuente legacy proporcionado. Esta implementacion evita que la
 * descripcion rompa el CSV de salida (separador ';' y saltos de linea).
 */
function removeSpecialCharacters(text) {
  if (!text) return text;
  return text.replace(/[;\r\n]/g, ' ').trim();
}

/** Parsea un numero con '.' como separador decimal (equivalente al parseo directo de .NET). */
function parseDecimalDot(value) {
  if (value === undefined || value === null || value === '') return 0;
  const parsed = parseFloat(String(value).trim());
  return Number.isNaN(parsed) ? 0 : parsed;
}

/** Parsea un numero con ',' como separador decimal (cultura es-ES). */
function parseDecimalComma(value) {
  if (value === undefined || value === null || value === '') return 0;
  const normalized = String(value).trim().replace(',', '.');
  const parsed = parseFloat(normalized);
  return Number.isNaN(parsed) ? 0 : parsed;
}

/** Formatea un numero con ',' como separador decimal, sin forzar precision fija. */
function formatEsNumber(value) {
  if (value === null || value === undefined || Number.isNaN(value)) return '0';
  const rounded = parseFloat(Number(value).toFixed(10));
  return rounded.toString().replace('.', ',');
}

/** Equivalente aproximado a Decimal.ToInt32 (redondeo, mitad al par mas cercano). */
function toInt32Rounded(value) {
  const floor = Math.floor(value);
  const diff = value - floor;
  if (diff < 0.5) return floor;
  if (diff > 0.5) return floor + 1;
  return floor % 2 === 0 ? floor : floor + 1;
}

module.exports = {
  taricNumberValidation,
  removeSpecialCharacters,
  parseDecimalDot,
  parseDecimalComma,
  formatEsNumber,
  toInt32Rounded,
};
