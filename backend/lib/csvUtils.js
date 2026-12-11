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

/** Decodifica un buffer CSV en UTF-8 y, si tiene bytes inválidos (p. ej. ANSI/Excel), como Windows-1252 / Latin-1. */
function decodeCsvBuffer(buffer) {
  if (!buffer) return '';
  try {
    return new TextDecoder('utf-8', { fatal: true }).decode(buffer);
  } catch {
    try {
      return new TextDecoder('windows-1252').decode(buffer);
    } catch {
      return buffer.toString('latin1');
    }
  }
}

/**
 * Basado en `CsvUtils.RemoveSpecialCharacters` (`legacy/backend/CsvUtils.cs`),
 * eliminando además tildes y diacríticos (normalizando a su letra base) para
 * conservar únicamente 0-9, A-Z, a-z, '.', '_' y ' '.
 */
function removeSpecialCharacters(text) {
  if (text === null || text === undefined) return '';
  return String(text)
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .replace(/[^0-9A-Za-z._ ]/g, '');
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

/** Equivalente a Decimal.ToInt32 en .NET (trunca hacia cero descartando decimales). */
function toInt32Truncated(value) {
  if (!Number.isFinite(value)) return 0;
  const normalized = parseFloat(Number(value).toFixed(10));
  return Math.trunc(normalized) || 0;
}

module.exports = {
  taricNumberValidation,
  decodeCsvBuffer,
  removeSpecialCharacters,
  parseDecimalDot,
  parseDecimalComma,
  formatEsNumber,
  toInt32Truncated,
};
