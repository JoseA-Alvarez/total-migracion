const jwt = require('jsonwebtoken');

const AUTH_USER = 'pepe';
const AUTH_PASSWORD = 'pipi';
const JWT_SECRET = 'total-logistic-dev-secret-change-me';
const TOKEN_EXPIRATION = '4h';

function validateCredentials(username, password) {
  return username === AUTH_USER && password === AUTH_PASSWORD;
}

function issueToken(username) {
  return jwt.sign({ sub: username }, JWT_SECRET, { expiresIn: TOKEN_EXPIRATION });
}

function verifyToken(token) {
  try {
    return jwt.verify(token, JWT_SECRET);
  } catch (err) {
    return null;
  }
}

/**
 * Comprueba el token Bearer de la peticion. Si no es valido, responde 401
 * y devuelve null; en ese caso el handler que la invoca debe retornar.
 */
function requireAuth(req, res) {
  const header = req.headers['authorization'] || '';
  const [scheme, token] = header.split(' ');

  if (scheme !== 'Bearer' || !token) {
    res.status(401).json({ error: 'No autorizado' });
    return null;
  }

  const payload = verifyToken(token);
  if (!payload) {
    res.status(401).json({ error: 'Token invalido o caducado' });
    return null;
  }

  return payload;
}

module.exports = { validateCredentials, issueToken, verifyToken, requireAuth };
