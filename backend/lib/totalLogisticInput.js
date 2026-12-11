const {
  taricNumberValidation,
  removeSpecialCharacters,
  parseDecimalDot,
  parseDecimalComma,
  toInt32Truncated,
} = require('./csvUtils');

/**
 * Puerto literal del constructor de `TotalLogisticInput` (.NET).
 * Los campos siguen el mismo orden que las columnas del CSV de entrada.
 */
function createTotalLogisticInput(fields) {
  const [
    taricNumberRaw,
    countryOrigin,
    currency,
    priceRaw,
    grossWeightRaw,
    netWeightRaw,
    boxes,
    type,
    traid,
    regimen,
    descriptionRaw,
  ] = fields;

  const taricNumber = taricNumberRaw;
  const price = parseDecimalDot(priceRaw);
  const grossWeight = toInt32Truncated(parseDecimalComma(grossWeightRaw));
  const netWeight = parseDecimalDot(netWeightRaw);

  return {
    taricNumber,
    description: removeSpecialCharacters(descriptionRaw),
    countryOrigin,
    currency,
    price,
    grossWeight,
    netWeight,
    boxes,
    type,
    traid,
    regimen,
    // capitulo TARIC: 4 primeros digitos del codigo TARIC ORIGINAL (sin validar/rellenar)
    capituloTaric: (taricNumber || '').substring(0, 4),
    taricMayorValor: taricNumber,
    priceMayorValor: price,
  };
}

/** Puerto de la lectura de fichero: primera linea = cabecera (se descarta), resto = datos separados por ';'. */
function parseTotalLogisticCsv(csvText) {
  const lines = (csvText || '').split(/\r?\n/).filter((line) => line.length > 0);
  const dataLines = lines.slice(1);

  return dataLines.map((line) => createTotalLogisticInput(line.split(';')));
}

/**
 * Puerto literal del agrupado de ConvertCsv: agrupa por capituloTaric, se queda
 * con el TARIC de mayor precio (taricMayorValor/priceMayorValor) y suma pesos/precio.
 */
function groupForConvertCsv(inputs) {
  const grouped = [];

  for (const input of inputs) {
    input.taricNumber = taricNumberValidation(input.taricNumber);

    if (input.price > 0) {
      let found = false;
      for (const agrupado of grouped) {
        if (input.capituloTaric === agrupado.capituloTaric) {
          if (input.price > agrupado.priceMayorValor) {
            agrupado.priceMayorValor = input.price;
            agrupado.taricMayorValor = input.taricNumber;
          }
          agrupado.netWeight += input.netWeight;
          agrupado.grossWeight += input.grossWeight;
          agrupado.price += input.price;
          found = true;
          break;
        }
      }
      if (!found) {
        grouped.push(input);
      }
    }
  }

  for (const input of grouped) {
    input.netWeight = toInt32Truncated(input.netWeight);
    if (input.netWeight > input.grossWeight) {
      input.grossWeight = toInt32Truncated(input.netWeight);
    } else if (input.netWeight === 0) {
      input.netWeight = input.grossWeight;
    }
  }

  grouped.sort((a, b) => (a.taricNumber < b.taricNumber ? -1 : a.taricNumber > b.taricNumber ? 1 : 0));
  return grouped;
}

/** Puerto literal del agrupado de ConvertCsvIpsi: agrupa por capituloTaric sumando pesos/precio. */
function groupForConvertCsvIpsi(inputs) {
  const grouped = [];

  for (const input of inputs) {
    input.taricNumber = taricNumberValidation(input.taricNumber);

    if (input.price > 0) {
      let found = false;
      for (const agrupado of grouped) {
        if (input.capituloTaric === agrupado.capituloTaric) {
          agrupado.netWeight += input.netWeight;
          agrupado.grossWeight += input.grossWeight;
          agrupado.price += input.price;
          found = true;
          break;
        }
      }
      if (!found) {
        grouped.push(input);
      }
    }
  }

  grouped.sort((a, b) => (a.taricNumber < b.taricNumber ? -1 : a.taricNumber > b.taricNumber ? 1 : 0));
  return grouped;
}

module.exports = { parseTotalLogisticCsv, groupForConvertCsv, groupForConvertCsvIpsi };
