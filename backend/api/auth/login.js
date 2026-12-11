const { isAuthConfigured, validateCredentials, issueToken } = require('../../lib/auth');

const MAX_ATTEMPTS = 10;
const WINDOW_MS = 15 * 60 * 1000;
const FAILURE_DELAY_MS = 400;
const failedAttempts = new Map();

function getClientIp(req) {
  const forwarded = req.headers['x-forwarded-for'];
  if (typeof forwarded === 'string' && forwarded.trim()) {
    return forwarded.split(',')[0].trim();
  }
  return (req.socket && req.socket.remoteAddress) || 'unknown';
}

function isRateLimited(ip, now) {
  const entry = failedAttempts.get(ip);
  if (!entry) return false;
  if (now - entry.firstAttempt > WINDOW_MS) {
    failedAttempts.delete(ip);
    return false;
  }
  return entry.count >= MAX_ATTEMPTS;
}

function recordFailedAttempt(ip, now) {
  const entry = failedAttempts.get(ip);
  if (!entry || now - entry.firstAttempt > WINDOW_MS) {
    if (failedAttempts.size > 1000) {
      failedAttempts.clear();
    }
    failedAttempts.set(ip, { count: 1, firstAttempt: now });
    return;
  }
  entry.count += 1;
}

module.exports = async function handler(req, res) {
  if (req.method !== 'POST') {
    res.status(405).json({ error: 'Metodo no permitido' });
    return;
  }

  if (!isAuthConfigured()) {
    res.status(500).json({ error: 'Autenticacion no configurada en el servidor' });
    return;
  }

  const ip = getClientIp(req);
  const now = Date.now();

  if (isRateLimited(ip, now)) {
    res.status(429).json({ error: 'Demasiados intentos fallidos. Espera unos minutos.' });
    return;
  }

  const { username, password } = req.body || {};

  if (!username || !password || !validateCredentials(username, password)) {
    recordFailedAttempt(ip, now);
    await new Promise((resolve) => setTimeout(resolve, FAILURE_DELAY_MS));
    res.status(401).json({ error: 'Usuario o contraseña incorrectos' });
    return;
  }

  failedAttempts.delete(ip);
  const token = issueToken(username);
  res.status(200).json({ token });
};
