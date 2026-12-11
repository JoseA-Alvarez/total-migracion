const crypto = require('crypto');
const jwt = require('jsonwebtoken');

const TOKEN_EXPIRATION = '4h';

function getAuthConfig() {
  return {
    user: process.env.AUTH_USER || '',
    password: process.env.AUTH_PASSWORD || '',
    passwordHash: process.env.AUTH_PASSWORD_HASH || '',
    jwtSecret: process.env.JWT_SECRET || '',
  };
}

function isAuthConfigured() {
  const { user, password, passwordHash, jwtSecret } = getAuthConfig();
  return Boolean(user && jwtSecret && (passwordHash || password));
}

function sha256Digest(value) {
  return crypto.createHash('sha256').update(String(value)).digest();
}

function timingSafeEqualStr(a, b) {
  return crypto.timingSafeEqual(sha256Digest(a), sha256Digest(b));
}

function verifyScryptHash(password, storedHash) {
  const parts = String(storedHash).split(':');
  if (parts.length !== 2) return false;
  const [salt, hashHex] = parts;
  if (!salt || !hashHex || !/^[0-9a-f]+$/i.test(hashHex)) return false;

  const expectedBuf = Buffer.from(hashHex, 'hex');
  if (expectedBuf.length === 0) return false;

  const derivedBuf = crypto.scryptSync(String(password), salt, expectedBuf.length);
  return crypto.timingSafeEqual(derivedBuf, expectedBuf);
}

function validateCredentials(username, password) {
  if (!isAuthConfigured() || !username || !password) return false;
  const { user, password: expectedPassword, passwordHash } = getAuthConfig();

  const userMatches = timingSafeEqualStr(username, user);
  const passwordMatches = passwordHash
    ? verifyScryptHash(password, passwordHash)
    : timingSafeEqualStr(password, expectedPassword);

  return userMatches && passwordMatches;
}

function issueToken(username) {
  const { jwtSecret } = getAuthConfig();
  if (!jwtSecret) {
    throw new Error('JWT_SECRET no configurado');
  }
  return jwt.sign({ sub: username }, jwtSecret, { expiresIn: TOKEN_EXPIRATION });
}

function verifyToken(token) {
  const { jwtSecret } = getAuthConfig();
  if (!jwtSecret) return null;

  try {
    return jwt.verify(token, jwtSecret);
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

module.exports = {
  isAuthConfigured,
  validateCredentials,
  issueToken,
  verifyToken,
  requireAuth,
};
