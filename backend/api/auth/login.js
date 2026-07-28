const { validateCredentials, issueToken } = require('../../lib/auth');

module.exports = async function handler(req, res) {
  if (req.method !== 'POST') {
    res.status(405).json({ error: 'Metodo no permitido' });
    return;
  }

  const { username, password } = req.body || {};

  if (!username || !password || !validateCredentials(username, password)) {
    res.status(401).json({ error: 'Usuario o contraseña incorrectos' });
    return;
  }

  const token = issueToken(username);
  res.status(200).json({ token });
};
